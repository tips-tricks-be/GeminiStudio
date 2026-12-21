bl_info = {
    "name": "Gemini Studio Bridge",
    "author": "Gemini Studio",
    "version": (2, 1, 0),
    "blender": (3, 0, 0),
    "location": "View3D > Sidebar > Gemini",
    "description": "Stuur renders naar Gemini Studio en voer 3D-opdrachten uit",
    "category": "Render",
}

import json
import os
import queue
import tempfile
import threading
import traceback
import urllib.error
import urllib.request

import bpy

DEFAULT_URL = "http://127.0.0.1:8765/"
POLL_SECONDS = 1.0
TICK_SECONDS = 0.2

# Lokale bridge: nooit via een systeemproxy gaan. Een proxy kan anders
# de Blender-hoofdthread laten wachten en de UI laten "hangen".
_OPENER = urllib.request.build_opener(urllib.request.ProxyHandler({}))

_busy = False
_auto_run = False
_bridge_url = DEFAULT_URL
_jobs = queue.Queue()
_stop = None
_worker = None


def _base_url(scene) -> str:
    return (scene.gemini_bridge_url or DEFAULT_URL).rstrip("/")


def _open(request, timeout: float):
    return _OPENER.open(request, timeout=timeout)


def _get_job(url: str):
    request = urllib.request.Request(url + "/blender/job", method="GET")
    with _open(request, timeout=2) as response:
        if response.status == 204:
            return None
        payload = response.read().decode("utf-8")
    if not payload:
        return None
    job = json.loads(payload)
    return job if isinstance(job, dict) and job.get("script") else None


def _post_json(url: str, payload: dict):
    data = json.dumps(payload).encode("utf-8")
    request = urllib.request.Request(
        url,
        data=data,
        headers={"Content-Type": "application/json"},
        method="POST",
    )
    with _open(request, timeout=10) as response:
        return response.status


def _post_image(path: str, url: str) -> None:
    with open(path, "rb") as handle:
        data = handle.read()
    request = urllib.request.Request(
        url,
        data=data,
        headers={"Content-Type": "image/png"},
        method="POST",
    )
    with _open(request, timeout=30) as response:
        if response.status != 200:
            raise RuntimeError("Gemini Studio antwoordde met status %s" % response.status)


def _set_status(text: str) -> None:
    try:
        bpy.context.scene.gemini_last_status = text
    except Exception:
        pass


def _run_script(job: dict) -> None:
    job_id = job.get("id", "")
    script = job.get("script", "")
    ok = True
    message = "Mesh gemaakt"

    script_path = os.path.join(tempfile.gettempdir(), "gemini_studio_job.py")
    try:
        with open(script_path, "w", encoding="utf-8") as handle:
            handle.write(script)

        if bpy.context.mode != "OBJECT":
            try:
                bpy.ops.object.mode_set(mode="OBJECT")
            except Exception:
                pass

        _set_status("Bezig met 3D-opdracht...")
        namespace = {"__name__": "__main__", "bpy": bpy}
        exec(compile(script, "<gemini-studio>", "exec"), namespace)
        print("Gemini Studio: script uitgevoerd")
    except Exception as error:
        ok = False
        message = "%s: %s" % (type(error).__name__, error)
        traceback.print_exc()

    try:
        _post_json(
            _base_url(bpy.context.scene) + "/blender/result",
            {"id": job_id, "ok": ok, "message": message},
        )
    except Exception:
        pass

    _set_status(("OK: " if ok else "FOUT: ") + message)


def _drain_jobs() -> None:
    while True:
        try:
            _jobs.get_nowait()
        except queue.Empty:
            return


def _worker_loop(stop: threading.Event) -> None:
    global _auto_run, _bridge_url

    while not stop.is_set():
        if not _auto_run:
            stop.wait(0.5)
            continue

        try:
            job = _get_job(_bridge_url)
            if job:
                _jobs.put(job)
        except (urllib.error.URLError, OSError):
            pass
        except Exception:
            traceback.print_exc()

        stop.wait(POLL_SECONDS)


def _tick():
    global _busy, _auto_run, _bridge_url

    try:
        scene = bpy.context.scene
        _auto_run = bool(getattr(scene, "gemini_auto_run", False))
        _bridge_url = _base_url(scene)
    except Exception:
        _auto_run = False
        return TICK_SECONDS

    if not _auto_run:
        _drain_jobs()
        return TICK_SECONDS

    if _busy:
        return TICK_SECONDS

    try:
        job = _jobs.get_nowait()
    except queue.Empty:
        return TICK_SECONDS

    _busy = True
    try:
        _run_script(job)
    finally:
        _busy = False

    return TICK_SECONDS


class GEMINI_OT_send_render(bpy.types.Operator):
    bl_idname = "gemini.send_render"
    bl_label = "Stuur render"
    bl_description = "Render het huidige frame en stuur het naar Gemini Studio"
    bl_options = {"REGISTER"}

    def execute(self, context):
        scene = context.scene
        previous_path = scene.render.filepath
        output = os.path.join(tempfile.gettempdir(), "gemini_studio_bridge_render.png")
        scene.render.filepath = output
        scene.render.image_settings.file_format = "PNG"
        try:
            bpy.ops.render.render(write_still=True)
            _post_image(output, scene.gemini_bridge_url)
        except (urllib.error.URLError, RuntimeError) as error:
            self.report({"ERROR"}, "Verzenden mislukt: %s" % error)
            return {"CANCELLED"}
        finally:
            scene.render.filepath = previous_path
        self.report({"INFO"}, "Render verzonden naar Gemini Studio")
        return {"FINISHED"}


class GEMINI_OT_send_viewport(bpy.types.Operator):
    bl_idname = "gemini.send_viewport"
    bl_label = "Stuur viewport"
    bl_description = "Maak een schermafbeelding van de viewport en stuur die naar Gemini Studio"
    bl_options = {"REGISTER"}

    def execute(self, context):
        scene = context.scene
        previous_path = scene.render.filepath
        output = os.path.join(tempfile.gettempdir(), "gemini_studio_bridge_viewport.png")
        scene.render.filepath = output
        scene.render.image_settings.file_format = "PNG"
        try:
            bpy.ops.render.opengl(write_still=True)
            _post_image(output, scene.gemini_bridge_url)
        except (urllib.error.URLError, RuntimeError) as error:
            self.report({"ERROR"}, "Verzenden mislukt: %s" % error)
            return {"CANCELLED"}
        finally:
            scene.render.filepath = previous_path
        self.report({"INFO"}, "Viewport verzonden naar Gemini Studio")
        return {"FINISHED"}


class GEMINI_PT_panel(bpy.types.Panel):
    bl_label = "Gemini Studio"
    bl_idname = "GEMINI_PT_panel"
    bl_space_type = "VIEW_3D"
    bl_region_type = "UI"
    bl_category = "Gemini"

    def draw(self, context):
        layout = self.layout
        scene = context.scene
        layout.prop(scene, "gemini_bridge_url", text="Adres")
        layout.prop(scene, "gemini_auto_run", text="Automatisch uitvoeren")
        layout.label(text=scene.gemini_last_status or "Wachten op 3D-opdrachten...", icon="INFO")
        column = layout.column(align=True)
        column.operator("gemini.send_render", icon="RENDER_STILL")
        column.operator("gemini.send_viewport", icon="RESTRICT_VIEW_OFF")
        layout.label(text="Start eerst Gemini Studio.", icon="INFO")


CLASSES = (
    GEMINI_OT_send_render,
    GEMINI_OT_send_viewport,
    GEMINI_PT_panel,
)


def _start_worker() -> None:
    global _stop, _worker

    if _worker is not None and _worker.is_alive():
        return

    _stop = threading.Event()
    _worker = threading.Thread(
        target=_worker_loop,
        args=(_stop,),
        name="GeminiBridgePoller",
        daemon=True,
    )
    _worker.start()


def register():
    for cls in CLASSES:
        bpy.utils.register_class(cls)

    bpy.types.Scene.gemini_bridge_url = bpy.props.StringProperty(
        name="Bridge adres",
        default=DEFAULT_URL,
    )
    bpy.types.Scene.gemini_auto_run = bpy.props.BoolProperty(
        name="Automatisch uitvoeren",
        default=True,
    )
    bpy.types.Scene.gemini_last_status = bpy.props.StringProperty(
        name="Status",
        default="Wachten op 3D-opdrachten...",
    )

    if not bpy.app.timers.is_registered(_tick):
        bpy.app.timers.register(_tick, first_interval=TICK_SECONDS, persistent=True)

    _start_worker()


def unregister():
    global _stop, _worker, _busy

    if _stop is not None:
        _stop.set()
    if _worker is not None:
        _worker.join(timeout=0.1)
    _stop = None
    _worker = None
    _busy = False
    _drain_jobs()

    if bpy.app.timers.is_registered(_tick):
        bpy.app.timers.unregister(_tick)

    for cls in reversed(CLASSES):
        bpy.utils.unregister_class(cls)

    del bpy.types.Scene.gemini_bridge_url
    del bpy.types.Scene.gemini_auto_run
    del bpy.types.Scene.gemini_last_status


if __name__ == "__main__":
    register()
