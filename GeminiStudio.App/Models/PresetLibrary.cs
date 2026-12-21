using System.Windows.Media;

namespace GeminiStudio.App.Models;

public static class PresetLibrary
{
    public static IReadOnlyList<PromptPreset> BuiltIn { get; } = Create();

    private const string DronePath =
        "M4 6 A2 2 0 1 0 8 6 A2 2 0 1 0 4 6 Z M16 6 A2 2 0 1 0 20 6 A2 2 0 1 0 16 6 Z " +
        "M4 18 A2 2 0 1 0 8 18 A2 2 0 1 0 4 18 Z M16 18 A2 2 0 1 0 20 18 A2 2 0 1 0 16 18 Z " +
        "M7.4 7.4 L16.6 16.6 M16.6 7.4 L7.4 16.6 M10.4 10.4 H13.6 V13.6 H10.4 Z";

    private const string SectionPath =
        "M4 6 H20 V18 H4 Z M12 6 V18 M6.5 18 L10 6 M9 18 L12.5 6 M11.5 18 L15 6 " +
        "M14 18 L17.5 6 M16.5 18 L20 6";

    private const string MassingPath =
        "M2 13 L6.5 10.5 L11 13 L6.5 15.5 Z M2 13 V16.5 L6.5 19 V15.5 M11 13 V16.5 L6.5 19 " +
        "M11 9 L15.5 6.5 L20 9 L15.5 11.5 Z M11 9 V16.5 L15.5 19 V11.5 M20 9 V16.5 L15.5 19";

    private const string BirdPath =
        "M3 13 C6 8.5 9 8.5 12 12.5 C15 8.5 18 8.5 21 13";

    private const string BirdsPath =
        "M2 14 C5 9.5 8 9.5 11 13.5 C14 9.5 17 9.5 20 14 " +
        "M14.5 5.5 C16 3.5 17.5 3.5 19 5.2";

    private const string SnowfallPath =
        "M12 4 V14 M7.7 6.5 L16.3 11.5 M16.3 6.5 L7.7 11.5 " +
        "M5.2 16.4 A1.2 1.2 0 1 0 7.6 16.4 A1.2 1.2 0 1 0 5.2 16.4 Z " +
        "M11.4 18.4 A1.2 1.2 0 1 0 13.8 18.4 A1.2 1.2 0 1 0 11.4 18.4 Z " +
        "M16.6 15.4 A1 1 0 1 0 18.6 15.4 A1 1 0 1 0 16.6 15.4 Z";

    private const string DollyZoomPath =
        "M9 9 H15 V15 H9 Z " +
        "M8.4 8.4 L4.5 4.5 M4.5 4.5 H7.2 M4.5 4.5 V7.2 " +
        "M15.6 8.4 L19.5 4.5 M19.5 4.5 H16.8 M19.5 4.5 V7.2 " +
        "M8.4 15.6 L4.5 19.5 M4.5 19.5 H7.2 M4.5 19.5 V16.8 " +
        "M15.6 15.6 L19.5 19.5 M19.5 19.5 H16.8 M19.5 19.5 V16.8";

    private const string PawPath =
        "M4.7 8.2 A1.8 1.8 0 1 0 8.3 8.2 A1.8 1.8 0 1 0 4.7 8.2 Z " +
        "M8.7 4.7 A1.8 1.8 0 1 0 12.3 4.7 A1.8 1.8 0 1 0 8.7 4.7 Z " +
        "M13.2 4.7 A1.8 1.8 0 1 0 16.8 4.7 A1.8 1.8 0 1 0 13.2 4.7 Z " +
        "M16.7 8.2 A1.8 1.8 0 1 0 20.3 8.2 A1.8 1.8 0 1 0 16.7 8.2 Z " +
        "M7 17.4 A5.5 3.8 0 1 0 18 17.4 A5.5 3.8 0 1 0 7 17.4 Z";

    private const string NightPath =
        "M20 14.5 A8.5 8.5 0 1 1 11.5 4 A6.8 6.8 0 0 0 20 14.5 Z " +
        "M5.5 7.5 L6.2 10 L8.7 10.7 L6.2 11.4 L5.5 13.9 L4.8 11.4 L2.3 10.7 L4.8 10 Z " +
        "M9 17.5 L9.4 19.2 L11.1 19.6 L9.4 20 L9 21.7 L8.6 20 L6.9 19.6 L8.6 19.2 Z";

    private const string LowCameraPath =
        "M3 21 H21 M4 12 H12 V17 H4 Z " +
        "M8 13.2 A1.4 1.4 0 1 0 8 16 A1.4 1.4 0 1 0 8 13.2 Z " +
        "M17 19 V5 M17 5 L14 8 M17 5 L20 8";

    private static List<PromptPreset> Create()
    {
        var list = new List<PromptPreset>();

        Add(list, "Weergave naar render", "\uEBD2",
            "convert this viewport screenshot into a photorealistic architectural render with realistic materials, " +
            "correct lighting, soft shadows and clean details");

        Add(list, "Realisme toevoegen", "\uE734",
            "add photorealistic detail, accurate materials, natural light and subtle imperfections so it looks like a real photograph");

        Add(list, "CCTV-beeld", "\uE722",
            "security camera perspective, wide angle, slight lens distortion, grainy low-light footage, timestamp overlay");

        Add(list, "Laag standpunt", "\uED60",
            "low camera angle looking up, dramatic perspective, strong vertical lines, generous sky");

        Add(list, "Sfeer", "\uE790",
            "cinematic mood, balanced warm color grading, soft contrast, atmospheric depth");

        Add(list, "Moodboard", "\uE80A",
            "clean moodboard layout with several reference images, material swatches and subtle annotations");

        Add(list, "Interactie", "\uE8BD",
            "people interacting naturally with the space, candid gestures, believable scale and clothing");

        Add(list, "Macro-opname", "\uE71E",
            "extreme macro close-up, shallow depth of field, razor sharp surface detail");

        Add(list, "Actie-opname", "\uE726",
            "dynamic action shot with slight motion blur and an energetic composition");

        Add(list, "Objectopname", "\uE8B3",
            "tight product-style close-up of the object, clean background, soft studio lighting, sharp edges");

        Add(list, "Textuurclose-up", "\uE9D5",
            "detailed surface texture close-up, tactile material detail, raking light revealing relief");

        Add(list, "Opruimen", "\uE74D",
            "remove all clutter, people and distracting objects; keep only the architecture and clean surfaces");

        Add(list, "Verlaten", "\uE80F",
            "abandoned and overgrown, weathered surfaces, broken details, overcast diffused light");

        Add(list, "Onvoltooid", "\uE9F3",
            "unfinished construction, exposed structure, scaffolding, raw concrete and building materials");

        Add(list, "Kunstlicht", "\uE82F",
            "warm artificial lighting at dusk, glowing windows, visible interior lamps and light spill");

        Add(list, "Nacht naar dag", "\uE706",
            "convert the night scene into bright daylight, clear sky, natural shadows and neutral colors");

        Add(list, "Gouden uur", "\uED39",
            "golden hour sunlight, long soft shadows, warm rim light and hazy atmosphere");

        Add(list, "Mensen toevoegen", "\uE8FA",
            "add a few realistic people walking and standing, natural poses, correct scale and shadows");

        Add(list, "Mensen blurren", "\uE716",
            "blur all people with motion blur so they become anonymous silhouettes");

        Add(list, "Auto's toevoegen", "\uE804",
            "add realistic parked cars along the street, correct reflections, scale and shadows");

        Add(list, "Auto's blurren", "\uE7EC",
            "blur all cars and traffic with long-exposure motion blur");

        AddPath(list, "Dronebeeld", DronePath,
            "aerial drone view from above, bird's-eye perspective, wide establishing composition");

        Leaf(list);
        Snow(list);
        Fog(list);
        Volumetric(list);
        Bird(list);
        Flower(list);
        Grass(list);
        Tree(list);

        Add(list, "Logo", "\uEC87",
            "place a subtle logo on the facade, clean signage, properly aligned and realistically lit");

        Add(list, "Variatie", "\uE7AD",
            "keep the same scene but shift details, composition and lighting for a fresh variation");

        AddVideo(list);
        Add3D(list);
        return list;
    }

    private static void Leaf(List<PromptPreset> list) =>
        AddPath(list, "Herfst",
            "M5 19 C5 10 11 4 19 5 C20 13 14 19 5 19 Z M5 19 C8 14 11 11 16 8",
            "autumn season, golden and red foliage, fallen leaves on the ground, soft haze");

    private static void Snow(List<PromptPreset> list) =>
        AddPath(list, "Winter",
            "M12 3 V21 M4.5 7.5 L19.5 16.5 M19.5 7.5 L4.5 16.5 M9 4.5 L12 7 L15 4.5 " +
            "M9 19.5 L12 17 L15 19.5 M4.5 10.5 L8 12 L4.5 13.5 M19.5 10.5 L16 12 L19.5 13.5",
            "winter scene, fresh snow on surfaces, frost, cold blue light, crisp air");

    private static void Fog(List<PromptPreset> list) =>
        Add(list, "Mist", "\uE753",
            "morning fog, low visibility, soft diffused light, layered atmospheric depth");

    private static void Volumetric(List<PromptPreset> list) =>
        AddPath(list, "Volumetrisch licht",
            "M8 4 H16 L20 20 H4 Z M11 4 L10 20 M13 4 L14 20",
            "volumetric light rays through the space, visible god rays, floating dust particles");

    private static void Bird(List<PromptPreset> list) =>
        AddPath(list, "Vogels", BirdPath,
            "a few birds flying across the sky, natural motion and spacing");

    private static void Flower(List<PromptPreset> list) =>
        AddPath(list, "Bloemen",
            "M9.8 6 A2.2 2.2 0 1 0 14.2 6 A2.2 2.2 0 1 0 9.8 6 Z " +
            "M5.3 10.5 A2.2 2.2 0 1 0 9.7 10.5 A2.2 2.2 0 1 0 5.3 10.5 Z " +
            "M14.3 10.5 A2.2 2.2 0 1 0 18.7 10.5 A2.2 2.2 0 1 0 14.3 10.5 Z " +
            "M9.8 15 A2.2 2.2 0 1 0 14.2 15 A2.2 2.2 0 1 0 9.8 15 Z " +
            "M12 17 V21 M12 19 C10 18.4 9 17.4 9 17.4",
            "add flowering plants and colourful flower beds with natural variation and detail");

    private static void Grass(List<PromptPreset> list) =>
        AddPath(list, "Gras",
            "M5 21 C5 17 6.5 13 6.5 10 M9.5 21 C9.5 16 9 12 9 8 " +
            "M14.5 21 C14.5 16 15 12 15 8 M19 21 C19 17 17.5 13 17.5 10",
            "add lush grass and low vegetation with natural variation in height and color");

    private static void Tree(List<PromptPreset> list) =>
        AddPath(list, "Bomen",
            "M6.5 9 A5.5 5.5 0 1 0 17.5 9 A5.5 5.5 0 1 0 6.5 9 Z M12 14.5 V21 M9 21 H15",
            "add mature trees with accurate scale, natural canopies and soft leaf shadows");

    private static void AddVideo(List<PromptPreset> list)
    {
        Add(list, "Camerabeweging", "\uE7C2",
            "smooth cinematic camera movement through the scene, steady and purposeful", "Video");

        AddPath(list, "Drone-shot", DronePath,
            "aerial drone shot, slow forward flight, wide establishing view", "Video");

        Add(list, "Pan", "\uE8AB",
            "slow horizontal camera pan, steady motion, constant framing", "Video");

        Add(list, "Zoom", "\uE71E",
            "slow push-in zoom, gradually focusing attention on the subject", "Video");

        Add(list, "Rondje om object", "\uE777",
            "camera orbits around the subject at a constant distance and height", "Video");

        Add(list, "Slow motion", "\uE916",
            "slow motion, high frame rate look, smooth fluid motion", "Video");

        Add(list, "Time-lapse", "\uE823",
            "time-lapse effect, fast moving clouds and rapidly changing light", "Video");

        Add(list, "Sfeer", "\uE790",
            "cinematic color grading, soft contrast and a consistent atmospheric mood", "Video");

        AddPath(list, "Nachtscene", NightPath,
            "night scene, moonlight and stars, deep shadows, glowing artificial lights, realistic light glow",
            "Video");

        AddPath(list, "Sneeuw", SnowfallPath,
            "falling snow, drifting flakes, snow settling on surfaces, cold overcast light", "Video");

        Add(list, "Regen", "\uE753",
            "rain, wet reflective surfaces, overcast sky, drops visible in the light", "Video");

        Add(list, "Mensen", "\uE716",
            "people moving naturally through the scene, believable pace and motion blur", "Video");

        Add(list, "Overgang", "\uE714",
            "smooth cinematic transition between two shots, matched lighting and movement", "Video");

        AddPath(list, "Dolly zoom", DollyZoomPath,
            "dolly zoom effect, background perspective stretching while the subject keeps the same size",
            "Video");

        AddPath(list, "Vliegende vogels", BirdsPath,
            "birds flying across the sky in motion, flapping wings, natural flock movement", "Video");

        AddPath(list, "Dier in video", PawPath,
            "an animal moving naturally through the scene, believable motion, correct scale and shadow",
            "Video");

        AddPath(list, "Lage camera", LowCameraPath,
            "low camera position close to the ground, slow moving shot, strong foreground perspective " +
            "and expansive sky", "Video");
    }

    private static void Add3D(List<PromptPreset> list)
    {
        Add(list, "Weergave naar render", "\uEBD2",
            "convert this viewport into a photorealistic render with realistic materials, lighting and shadows", "3D");

        Add(list, "Axonometrie", "\uED62",
            "axonometric projection, orthographic view, clean neutral background, precise edges", "3D");

        Add(list, "Blauwdruk", "\uE8A1",
            "technical blueprint style, white linework on deep blue, precise and clean", "3D");

        Add(list, "Ontwerpplank", "\uE8B9",
            "architectural design board with the render, plans and annotations in a clean layout", "3D");

        Add(list, "Interieur", "\uE80F",
            "interior visualization, natural daylight through large windows, warm materials", "3D");

        Add(list, "Exterieur", "\uEC06",
            "exterior visualization, realistic context, soft late afternoon light", "3D");

        Add(list, "Bovenaanzicht", "\uE80A",
            "top-down orthographic view, floor plan clarity, even lighting", "3D");

        AddPath(list, "Doorsnede", SectionPath,
            "cross-section cut, hatched cut surfaces, visible interior structure", "3D");

        Add(list, "Materialen", "\uE790",
            "material study showing concrete, wood, glass and metal with realistic textures", "3D");

        AddPath(list, "Massastudie", MassingPath,
            "massing study, simple white volumes, soft ambient occlusion, no textures", "3D");

        Add(list, "Stedenbouw", "\uEC07",
            "urban context, surrounding buildings and street layout at correct scale", "3D");

        Add(list, "Klassiek", "\uEC08",
            "classical architecture style, columns and stone detailing, symmetrical facade", "3D");
    }

    private static void Add(List<PromptPreset> list, string name, string glyph, string prompt,
        string category = "Beeld") =>
        list.Add(new PromptPreset
        {
            Name = name,
            Glyph = glyph,
            Prompt = prompt,
            Category = category
        });

    private static void AddPath(List<PromptPreset> list, string name, string path, string prompt,
        string category = "Beeld")
    {
        var geometry = Geometry.Parse(path);
        geometry.Freeze();
        list.Add(new PromptPreset
        {
            Name = name,
            Icon = geometry,
            Prompt = prompt,
            Category = category
        });
    }
}
