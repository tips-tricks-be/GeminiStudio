namespace GeminiStudio.Core.Localization;

internal static class Strings
{
    public static readonly IReadOnlyDictionary<string, (string Nl, string En)> Ui =
        new Dictionary<string, (string Nl, string En)>(StringComparer.Ordinal)
        {
            ["App_Title"] = ("Gemini Studio — AI Beeld/Video Editor", "Gemini Studio — AI Image/Video Editor"),
            ["App_Subtitle"] = ("prompt builder · beeld · analyse · video", "prompt builder · image · analysis · video"),

            ["Common_Settings"] = ("Instellingen", "Settings"),
            ["Common_Cancel"] = ("Annuleer", "Cancel"),
            ["Common_Save"] = ("Opslaan", "Save"),
            ["Common_Close"] = ("Sluiten", "Close"),
            ["Common_Clear"] = ("Wissen", "Clear"),
            ["Common_Reset"] = ("Reset", "Reset"),
            ["Common_View"] = ("Bekijk", "View"),
            ["Common_LoadEllipsis"] = ("Laden...", "Load..."),
            ["Common_SavePng"] = ("Opslaan als PNG...", "Save as PNG..."),
            ["Common_Apply"] = ("Bewerken", "Apply"),
            ["Common_Working"] = ("Bezig...", "Working..."),
            ["Common_Cancelled"] = ("Geannuleerd.", "Cancelled."),
            ["Common_Ready"] = ("Klaar.", "Ready."),
            ["Common_NoApiKey"] = ("Geen API-key ingesteld. Open Instellingen.", "No API key set. Open Settings."),
            ["Common_EmptyPrompt"] = ("Prompt is leeg.", "Prompt is empty."),
            ["Common_ErrorFormat"] = ("Fout: {0}", "Error: {0}"),
            ["Dialog_Images"] = ("Afbeeldingen", "Images"),
            ["Dialog_AllFiles"] = ("Alle bestanden", "All files"),
            ["Dialog_PngImage"] = ("PNG-afbeelding", "PNG image"),
            ["Dialog_Mp4Video"] = ("MP4-video", "MP4 video"),
            ["Dialog_Video"] = ("Video", "Video"),

            ["Main_PromptTemplate"] = ("Prompt-sjabloon", "Prompt template"),
            ["Main_EndPrompt"] = ("Eindprompt (bewerkbaar)", "Final prompt (editable)"),
            ["Main_ResetPromptTooltip"] = ("Prompt en sjabloonvelden leegmaken", "Clear prompt and template fields"),
            ["Main_ResetPromptAutomation"] = ("Prompt resetten", "Reset prompt"),
            ["Main_ReferenceOptional"] = ("Referentiebeeld (optioneel)", "Reference image (optional)"),
            ["Main_NoReference"] = ("Geen referentiebeeld geladen.", "No reference image loaded."),
            ["Main_NoEndFrame"] = ("Geen eindbeeld geladen (optioneel).", "No end image loaded (optional)."),
            ["Main_NoPhoto"] = ("Geen foto geladen.", "No photo loaded."),

            ["Main_ImageTab"] = ("Beeld genereren", "Generate image"),
            ["Main_AspectRatio"] = ("Verhouding", "Aspect ratio"),
            ["Main_Count"] = ("Aantal", "Count"),
            ["Main_GenerateImage"] = ("Genereer beeld", "Generate image"),
            ["Main_ClickToEnlarge"] = ("Klik om te vergroten", "Click to enlarge"),
            ["Main_ResultTileTooltip"] = (
                "Klik om te selecteren · dubbelklik om te vergroten",
                "Click to select · double-click to enlarge"),
            ["Main_EditEllipsis"] = ("Bewerken...", "Edit..."),
            ["Main_Upscale"] = ("Upscalen", "Upscale"),
            ["Main_Compare"] = ("Vergelijken", "Compare"),
            ["Main_Variation"] = ("Variatie", "Variation"),
            ["Main_MixPromptsEllipsis"] = ("Mix prompts...", "Mix prompts..."),
            ["Main_UseAsReference"] = ("Gebruik als referentie", "Use as reference"),

            ["Main_AnalysisTab"] = ("Analyse", "Analysis"),
            ["Main_AnalysisInstruction"] = ("Instructie voor analyse", "Instruction for analysis"),
            ["Main_AnalysisInstructionDefault"] = (
                "Beschrijf dit beeld gedetailleerd in het Nederlands.",
                "Describe this image in detail in English."),
            ["Main_AnalyzeImage"] = ("Analyseer beeld", "Analyze image"),
            ["Main_CopyText"] = ("Kopieer tekst", "Copy text"),
            ["Main_CopyAnalysisTooltip"] = ("Zet de analysetekst op het klembord", "Copy the analysis text to the clipboard"),

            ["Main_VideoTab"] = ("Video genereren", "Generate video"),
            ["Main_Resolution"] = ("Resolutie", "Resolution"),
            ["Main_DurationSeconds"] = ("Duur (seconden)", "Duration (seconds)"),
            ["Main_GenerateVideo"] = ("Genereer video", "Generate video"),
            ["Main_StartImage"] = ("Startbeeld", "Start image"),
            ["Main_EndImageOptional"] = ("Eindbeeld (optioneel)", "End image (optional)"),
            ["Main_Cartoon"] = ("Cartoon", "Cartoon"),
            ["Main_CartoonStartTooltip"] = ("Zet dit startbeeld om naar cartoon-/animatiestijl", "Convert this start image to cartoon/animation style"),
            ["Main_CartoonEndTooltip"] = ("Zet dit eindbeeld om naar cartoon-/animatiestijl", "Convert this end image to cartoon/animation style"),
            ["Main_VideoFramesHint"] = (
                "Met een start- én eindbeeld maakt Omni één vloeiende overgang. Audio wordt automatisch gegenereerd; beschrijf muziek of geluid in de prompt.",
                "With both a start and end image Omni creates one smooth transition. Audio is generated automatically; describe music or sound in the prompt."),
            ["Main_VideoCartoonTip"] = (
                "Tip: met 'Cartoon' zet je een geladen start- of eindbeeld om naar animatiestijl; die versie wordt direct als videoframe gebruikt.",
                "Tip: use 'Cartoon' to convert a loaded start or end image to animation style; that version is used directly as the video frame."),
            ["Main_OpenPlayer"] = ("▶  Open speler", "▶  Open player"),
            ["Main_VideoTools"] = ("Videotools...", "Video tools..."),
            ["Main_SaveVideo"] = ("Video opslaan...", "Save video..."),

            ["Main_ThreeDTab"] = ("3D genereren", "Generate 3D"),
            ["Main_ThreeDRoute"] = ("3D-route", "3D route"),
            ["Main_Style"] = ("Stijl", "Style"),
            ["Main_PhotoAsTexture"] = ("Foto als textuur", "Photo as texture"),
            ["Main_Quality"] = ("Kwaliteit", "Quality"),
            ["Main_TripoPricingHint"] = (
                "Standaard ±30 credits ($0,30). HD-textuur +10, HD-geometrie +20 credits.",
                "Standard ±30 credits ($0.30). HD texture +10, HD geometry +20 credits."),
            ["Main_PhotoEllipsis"] = ("Foto...", "Photo..."),
            ["Main_TripoPhotoHint"] = ("Voor Tripo: één object, goed licht, rustige achtergrond.", "For Tripo: one object, good light, calm background."),
            ["Main_Generate3D"] = ("Genereer 3D-model", "Generate 3D model"),
            ["Main_CopyScript"] = ("Kopieer script", "Copy script"),
            ["Main_SendToBlenderAgain"] = ("Opnieuw naar Blender", "Send to Blender again"),

            ["Main_PresetsTab"] = ("Presets", "Presets"),
            ["Main_MyPresets"] = ("Mijn presets", "My presets"),
            ["Main_NoPresets"] = (
                "Nog geen eigen presets in deze categorie. Stel een prompt samen en klik op 'Huidige prompt opslaan'.",
                "No custom presets in this category yet. Build a prompt and click 'Save current prompt'."),
            ["Main_PromptPresets"] = ("Prompt Presets", "Prompt presets"),
            ["Main_SaveCurrentPrompt"] = ("＋  Huidige prompt opslaan", "＋  Save current prompt"),
            ["Main_SavePresetAutomation"] = ("Preset opslaan", "Save preset"),
            ["Main_HistoryTab"] = ("Geschiedenis", "History"),
            ["Main_ClearHistory"] = ("Wis", "Clear"),
            ["Main_DeletePreset"] = ("Preset verwijderen", "Delete preset"),
            ["Main_DefaultPresetName"] = ("Mijn preset", "My preset"),

            ["Loader_Image"] = ("Beeld wordt gegenereerd", "Generating image"),
            ["Loader_Analysis"] = ("Beeld wordt geanalyseerd", "Analyzing image"),
            ["Loader_Video"] = ("Video wordt gegenereerd", "Generating video"),
            ["Loader_3D"] = ("3D-model wordt gemaakt", "Creating 3D model"),
            ["Loader_Working"] = ("Bezig...", "Working..."),

            ["Status_Ready"] = ("Klaar.", "Ready."),
            ["Status_PromptCleared"] = ("Prompt gewist.", "Prompt cleared."),
            ["Status_PresetAdded"] = ("Preset '{0}' toegevoegd aan de prompt.", "Preset '{0}' added to the prompt."),
            ["Status_PromptEmptySave"] = ("De prompt is leeg; er valt niets op te slaan.", "The prompt is empty; there is nothing to save."),
            ["Status_PresetSaved"] = ("Preset '{0}' opgeslagen.", "Preset '{0}' saved."),
            ["Status_PresetDeleted"] = ("Preset '{0}' verwijderd.", "Preset '{0}' deleted."),
            ["Status_ImageGenerating"] = ("Beeld wordt gegenereerd...", "Generating image..."),
            ["Status_ImagesGenerated"] = ("{0} beeld(en) gegenereerd. {1}", "{0} image(s) generated. {1}"),
            ["Status_NoImages"] = ("Respons bevatte geen beelden: {0}", "Response contained no images: {0}"),
            ["Status_Empty"] = ("leeg", "empty"),
            ["Status_AnalyzeFirst"] = ("Laad eerst een beeld voor analyse.", "Load an image first for analysis."),
            ["Status_Analyzing"] = ("Beeld wordt geanalyseerd...", "Analyzing image..."),
            ["Status_AnalysisDone"] = ("Analyse afgerond. {0}", "Analysis complete. {0}"),
            ["Status_EndWithoutStart"] = (
                "Laad eerst een startbeeld; een eindbeeld werkt alleen samen met een startbeeld.",
                "Load a start image first; an end image only works together with a start image."),
            ["Status_OverBudget"] = (
                "Niet gestart: geschatte prijs {0} {1:0.00} is hoger dan je maximum van {2} {3:0.00} per video. Verlaag de duur of resolutie, of pas het maximum aan in Instellingen.",
                "Not started: estimated price {0} {1:0.00} is higher than your maximum of {2} {3:0.00} per video. Lower the duration or resolution, or change the maximum in Settings."),
            ["Status_VideoDone"] = ("Video met audio klaar na {0}.", "Video with audio ready after {0}."),
            ["Status_VideoGenerated"] = ("Video gegenereerd. {0}", "Video generated. {0}"),
            ["Status_Elapsed"] = ("{0} verstreken", "{0} elapsed"),
            ["Status_VideoGeneratingElapsed"] = ("Video wordt gegenereerd... {0}", "Generating video... {0}"),
            ["Status_3DPhotoLoaded"] = ("Foto voor 3D geladen.", "Photo for 3D loaded."),
            ["Status_PhotoLoadFailed"] = ("Kon foto niet laden: {0}", "Could not load photo: {0}"),
            ["Status_Describe3DFirst"] = ("Beschrijf eerst wat er in 3D gemaakt moet worden.", "First describe what should be made in 3D."),
            ["Status_3DScriptCreating"] = ("3D-script wordt gemaakt...", "Creating 3D script..."),
            ["Status_3DThinking"] = ("Bezig met nadenken over de mesh...", "Thinking about the mesh..."),
            ["Status_3DScriptReady"] = (
                "Script klaar en naar Blender gestuurd. Zorg dat Blender open staat met de Gemini-addon.",
                "Script ready and sent to Blender. Make sure Blender is open with the Gemini add-on."),
            ["Status_3DGenerated"] = ("3D-script gegenereerd. {0}", "3D script generated. {0}"),
            ["Status_NoTripoKey"] = ("Geen Tripo API-key ingesteld. Open Instellingen.", "No Tripo API key set. Open Settings."),
            ["Status_LoadPhotoFirst"] = ("Laad eerst een foto voor de Tripo-route.", "Load a photo first for the Tripo route."),
            ["Status_TripoPreparing"] = ("Tripo: foto voorbereiden...", "Tripo: preparing photo..."),
            ["Status_TripoDone"] = ("Tripo-model klaar ({0}, {1:0.0} MB). Naar Blender gestuurd.", "Tripo model ready ({0}, {1:0.0} MB). Sent to Blender."),
            ["Status_TripoError"] = ("Tripo-fout: {0}", "Tripo error: {0}"),
            ["Status_TripoCredits"] = ("{0:0.##} credits", "{0:0.##} credits"),
            ["Status_TripoCreditsUnknown"] = ("creditkosten onbekend", "credit cost unknown"),
            ["Status_Generate3DFirst"] = ("Genereer eerst een 3D-script.", "Generate a 3D script first."),
            ["Status_ScriptResent"] = ("Script opnieuw naar Blender gestuurd. Wachten op Blender...", "Script sent to Blender again. Waiting for Blender..."),
            ["Status_ReferenceLoaded"] = ("Referentiebeeld geladen.", "Reference image loaded."),
            ["Status_ImageLoadFailed"] = ("Kon beeld niet laden: {0}", "Could not load image: {0}"),
            ["Status_EndFrameLoaded"] = ("Eindbeeld geladen. Maximale duur nu 10 seconden.", "End image loaded. Maximum duration is now 10 seconds."),
            ["Status_EndFrameLoadFailed"] = ("Kon eindbeeld niet laden: {0}", "Could not load end image: {0}"),
            ["Status_LoadFrameFirst"] = ("Laad eerst een {0} om om te zetten naar cartoonstijl.", "Load a {0} first to convert it to cartoon style."),
            ["Status_StartImageWord"] = ("startbeeld", "start image"),
            ["Status_EndImageWord"] = ("eindbeeld", "end image"),
            ["Status_StartImageCap"] = ("Startbeeld", "Start image"),
            ["Status_EndImageCap"] = ("Eindbeeld", "End image"),
            ["Status_CartoonMaking"] = ("Cartoonversie van {0} wordt gemaakt...", "Creating cartoon version of {0}..."),
            ["Status_CartoonSize"] = ("Cartoonversie ({0})", "Cartoon version ({0})"),
            ["Status_CartoonDone"] = ("{0} omgezet naar cartoonstijl. {1}", "{0} converted to cartoon style. {1}"),
            ["Status_NoResultForReference"] = ("Nog geen resultaat om als referentie te gebruiken.", "No result yet to use as reference."),
            ["Status_LastResultAsReference"] = ("Geselecteerd resultaat als referentie.", "Selected result as reference."),
            ["Status_ResultUsedAsReference"] = ("Resultaat gebruikt als referentie.", "Result used as reference."),
            ["Status_NoImageToSave"] = ("Nog geen beeld om op te slaan.", "No image yet to save."),
            ["Status_Saved"] = ("Opgeslagen: {0}", "Saved: {0}"),
            ["Status_NoVideoToSave"] = ("Nog geen video om op te slaan.", "No video yet to save."),
            ["Status_VideoSaved"] = ("Video opgeslagen: {0}", "Video saved: {0}"),
            ["Status_EditApplied"] = ("Bewerking toegepast. {0}", "Edit applied. {0}"),
            ["Status_GenerateFirstToEdit"] = ("Genereer eerst een beeld (of open de geschiedenis) om te bewerken.", "Generate an image first (or open history) to edit."),
            ["Status_NoImageToUpscale"] = ("Nog geen beeld om te upscalen.", "No image yet to upscale."),
            ["Status_Upscaling"] = ("Beeld wordt geupscaled...", "Upscaling image..."),
            ["Status_Upscaled"] = ("Geupscaled. {0}", "Upscaled. {0}"),
            ["Status_LocalUpscaled"] = ("Lokaal geupscaled (AI-upscale niet beschikbaar).", "Upscaled locally (AI upscale unavailable)."),
            ["Status_UpscaleFirst"] = ("Upscale eerst een beeld om te vergelijken.", "Upscale an image first to compare."),
            ["Status_MixedPromptLoaded"] = ("Gemengde prompt geladen.", "Mixed prompt loaded."),
            ["Status_GenerateFirstToVary"] = ("Genereer eerst een beeld om te variëren.", "Generate an image first to vary."),
            ["Status_VariationMaking"] = ("Variatie wordt gemaakt...", "Creating variation..."),
            ["Status_VariationAdded"] = ("Variatie toegevoegd. {0}", "Variation added. {0}"),
            ["Status_PromptFromHistory"] = ("Prompt uit geschiedenis geladen.", "Prompt loaded from history."),
            ["Status_VideoFromHistory"] = ("Video uit geschiedenis wordt afgespeeld.", "Playing video from history."),
            ["Status_ImageFromHistory"] = ("Beeld uit geschiedenis getoond.", "Image from history shown."),
            ["Status_NothingToShow"] = ("Niets om te tonen voor dit item.", "Nothing to show for this item."),
            ["Status_SettingsSaved"] = ("Instellingen opgeslagen.", "Settings saved."),
            ["Status_BridgeActive"] = ("Bridge actief op poort {0}", "Bridge active on port {0}"),
            ["Status_BridgeUnavailable"] = ("Bridge niet beschikbaar", "Bridge unavailable"),
            ["Status_BridgeStarting"] = ("Bridge starten...", "Starting bridge..."),
            ["Status_BridgeImageReceived"] = ("Referentiebeeld ontvangen van 3D-app.", "Reference image received from 3D app."),
            ["Status_BridgeReceivedAt"] = ("Ontvangen van 3D-app om {0}.", "Received from 3D app at {0}."),
            ["Status_BlenderReady"] = ("Klaar in Blender: {0}", "Done in Blender: {0}"),
            ["Status_BlenderError"] = ("Blender-fout: {0}", "Blender error: {0}"),
            ["Status_NoVideoToOpen"] = ("Nog geen video om te openen.", "No video yet to open."),
            ["Status_VideoOpened"] = ("Video geopend in de standaard Windows-speler.", "Video opened in the default Windows player."),
            ["Status_VideoOpenFailed"] = ("Video kon niet worden geopend: {0}", "Could not open video: {0}"),
            ["Status_AnalysisCopied"] = ("Analyse gekopieerd naar het klembord.", "Analysis copied to the clipboard."),
            ["Status_ScriptCopied"] = ("Blender-script gekopieerd naar het klembord.", "Blender script copied to the clipboard."),
            ["Status_CopyFailed"] = ("Kopiëren mislukt: {0}", "Copy failed: {0}"),

            ["Usage_Session"] = (
                "Deze sessie: {0} call(s), {1:N0} tokens (in: {2:N0} / uit: {3:N0}) · ± {4}",
                "This session: {0} call(s), {1:N0} tokens (in: {2:N0} / out: {3:N0}) · ± {4}"),
            ["Video_CostEstimate"] = ("Geschatte prijs: {0} {1:0.00} ({2} s × {3})", "Estimated price: {0} {1:0.00} ({2} s × {3})"),
            ["Video_CostAboveMax"] = (" — boven je maximum van {0} {1:0.00}", " — above your maximum of {0} {1:0.00}"),
            ["Video_CostWithinMax"] = (" — binnen je maximum van {0} {1:0.00}", " — within your maximum of {0} {1:0.00}"),
            ["Video_DurationHintEnd"] = ("Met eindbeeld: max. 10 seconden (vloeiende overgang).", "With end image: max. 10 seconds (smooth transition)."),
            ["Video_DurationHintNoEnd"] = ("Zonder eindbeeld: tot 15 seconden.", "Without end image: up to 15 seconds."),
            ["ThreeD_PromptPaid"] = ("Beschrijving (optioneel; Tripo gebruikt de foto)", "Description (optional; Tripo uses the photo)"),
            ["ThreeD_PromptFree"] = ("Wat moet er in 3D gemaakt worden?", "What should be made in 3D?"),
            ["ThreeD_RoutePaid"] = ("Betaald: Tripo image-to-3D. Foto verplicht.", "Paid: Tripo image-to-3D. Photo required."),
            ["ThreeD_RouteFree"] = ("Gratis: Gemini schrijft een Blender-script.", "Free: Gemini writes a Blender script."),
            ["ThreeD_TripoKeyMissing"] = ("Nog geen Tripo API-key (Instellingen)", "No Tripo API key yet (Settings)"),
            ["ThreeD_TripoKeySet"] = ("Tripo API-key ingesteld", "Tripo API key set"),
            ["ThreeD_DefaultStatus"] = (
                "Blender moet open staan met de Gemini-addon (zijbalk > Gemini).",
                "Blender must be open with the Gemini add-on (sidebar > Gemini)."),

            ["Language_Label"] = ("Taal", "Language"),
            ["Language_ToggleTooltip"] = ("Schakel naar Engels", "Switch to Dutch"),

            ["Settings_Title"] = ("Instellingen", "Settings"),
            ["Settings_ApiKeyLabel"] = ("Google AI Studio API-key", "Google AI Studio API key"),
            ["Settings_ApiKeyHint"] = ("Haal je key op via https://aistudio.google.com/apikey", "Get your key at https://aistudio.google.com/apikey"),
            ["Settings_TripoKeyLabel"] = ("Tripo API-key (betaalde 3D-route)", "Tripo API key (paid 3D route)"),
            ["Settings_TripoKeyHint"] = (
                "Optioneel. Gebruik de secret key (begint met tsk_) van https://platform.tripo3d.ai. ±$0,30 per model.",
                "Optional. Use the secret key (starts with tsk_) from https://platform.tripo3d.ai. ±$0.30 per model."),
            ["Settings_ImageModel"] = ("Model: beeld", "Model: image"),
            ["Settings_AnalysisModel"] = ("Model: analyse", "Model: analysis"),
            ["Settings_ThreeDModel"] = ("Model: 3D (Blender-script)", "Model: 3D (Blender script)"),
            ["Settings_VideoModel"] = ("Model: video", "Model: video"),
            ["Settings_PricingHeader"] = ("Prijsinstellingen (voor de kosten-indicator)", "Price settings (for the cost indicator)"),
            ["Settings_PricingHint"] = (
                "Tarieven zijn schattingen; pas ze aan naar je eigen Google-tarief.",
                "Rates are estimates; adjust them to your own Google rate."),
            ["Settings_Currency"] = ("Valuta", "Currency"),
            ["Settings_InputPrice"] = ("Input per 1M tokens", "Input per 1M tokens"),
            ["Settings_OutputPrice"] = ("Output per 1M tokens", "Output per 1M tokens"),
            ["Settings_VideoPrice720"] = ("Video per seconde (720p)", "Video per second (720p)"),
            ["Settings_VideoPrice1080"] = ("Video per seconde (1080p)", "Video per second (1080p)"),
            ["Settings_MaxVideoPrice"] = ("Max. prijs per video (0 = geen limiet)", "Max price per video (0 = no limit)"),
            ["Settings_VideoPriceHint"] = (
                "De prijs per video wordt vóór het genereren getoond. Boven het maximum start de video niet.",
                "The price per video is shown before generating. Above the maximum the video will not start."),

            ["VideoTools_Title"] = ("Videotools", "Video tools"),
            ["VideoTools_PickVideo"] = ("Video kiezen...", "Choose video..."),
            ["VideoTools_NoVideo"] = ("Geen video gekozen", "No video selected"),
            ["VideoTools_FfmpegBanner"] = (
                "FFmpeg is nodig voor videobewerking en is nog niet gevonden.",
                "FFmpeg is required for video editing and was not found."),
            ["VideoTools_GetFfmpeg"] = ("FFmpeg ophalen", "Get FFmpeg"),
            ["VideoTools_TrimStart"] = ("Knippen vanaf (sec)", "Trim from (sec)"),
            ["VideoTools_TrimEnd"] = ("Knippen tot (sec)", "Trim to (sec)"),
            ["VideoTools_Resolution"] = ("Resolutie / upscalen", "Resolution / upscale"),
            ["VideoTools_Original"] = ("Origineel", "Original"),
            ["VideoTools_Upscale2x"] = ("2× upscalen", "2× upscale"),
            ["VideoTools_Run"] = ("Uitvoeren", "Run"),
            ["VideoTools_ChooseHint"] = ("Kies een video en stel opties in.", "Choose a video and set options."),
            ["VideoTools_Downloading"] = ("Bezig met downloaden...", "Downloading..."),
            ["VideoTools_FfmpegInstalled"] = ("FFmpeg geïnstalleerd.", "FFmpeg installed."),
            ["VideoTools_DownloadFailed"] = ("Download mislukt: {0}", "Download failed: {0}"),
            ["VideoTools_ChooseFirst"] = ("Kies eerst een video.", "Choose a video first."),
            ["VideoTools_FfmpegMissing"] = ("FFmpeg ontbreekt. Haal het eerst op.", "FFmpeg is missing. Get it first."),
            ["VideoTools_Working"] = ("Bezig...", "Working..."),
            ["VideoTools_Done"] = ("Klaar: {0}", "Done: {0}"),
            ["VideoTools_FfmpegError"] = ("FFmpeg gaf een fout (code {0}).", "FFmpeg returned an error (code {0})."),
            ["VideoTools_AllFiles"] = ("Alle bestanden", "All files"),

            ["Mask_Title"] = ("Beeld bewerken met masker", "Edit image with mask"),
            ["Mask_ClearMask"] = ("Masker wissen", "Clear mask"),
            ["Mask_PaintHint"] = ("Schilder met de muis het gebied dat je wilt aanpassen.", "Paint the area you want to change with the mouse."),
            ["Mask_ResultPlaceholder"] = ("Resultaat verschijnt hier", "Result appears here"),
            ["Mask_Instruction"] = ("Instructie voor het gemarkeerde gebied", "Instruction for the marked area"),
            ["Mask_DefaultInstruction"] = ("verander dit in een modern object", "change this into a modern object"),
            ["Mask_UseResult"] = ("Gebruik als resultaat", "Use as result"),
            ["Mask_Cleared"] = ("Masker gewist.", "Mask cleared."),
            ["Mask_PaintFirst"] = ("Schilder eerst een gebied.", "Paint an area first."),
            ["Mask_EnterInstruction"] = ("Vul een instructie in.", "Enter an instruction."),
            ["Mask_Applying"] = ("Bezig met bewerken...", "Applying edit..."),
            ["Mask_Ready"] = ("Klaar. Controleer het resultaat en kies 'Gebruik als resultaat'.", "Done. Check the result and choose 'Use as result'."),
            ["Mask_NoResultSave"] = ("Er is nog geen resultaat om op te slaan.", "There is no result to save yet."),
            ["Mask_NoResultUse"] = ("Er is nog geen resultaat om te gebruiken.", "There is no result to use yet."),
            ["Mask_ResultApplied"] = ("Resultaat overgenomen in het hoofdvenster.", "Result applied to the main window."),

            ["Mix_Title"] = ("Prompts mixen", "Mix prompts"),
            ["Mix_Intro"] = (
                "Combineer twee prompts tot één nieuwe prompt. De AI voegt de belangrijkste elementen samen.",
                "Combine two prompts into one new prompt. The AI merges the most important elements."),
            ["Mix_Button"] = ("Mix prompts", "Mix prompts"),
            ["Mix_FillBoth"] = ("Vul beide prompts in.", "Fill in both prompts."),
            ["Mix_NoMain"] = ("Geen verbinding met het hoofdvenster.", "No connection to the main window."),
            ["Mix_Working"] = ("Bezig met mixen...", "Mixing..."),

            ["PresetDialog_Title"] = ("Preset opslaan", "Save preset"),
            ["PresetDialog_NameCategory"] = ("Naam en categorie", "Name and category"),
            ["PresetDialog_GiveName"] = ("Geef de preset een naam.", "Give the preset a name."),

            ["Compare_Title"] = ("Voor / na vergelijken", "Before / after comparison"),
            ["Compare_Before"] = ("VOOR", "BEFORE"),
            ["Compare_After"] = ("NA", "AFTER"),
            ["Compare_Hint"] = ("Sleep de schuif om voor en na te vergelijken", "Drag the slider to compare before and after"),

            ["Viewer_Title"] = ("Afbeelding", "Image"),

            ["HistoryKind_Image"] = ("Beeld", "Image"),
            ["HistoryKind_Analysis"] = ("Analyse", "Analysis"),
            ["HistoryKind_Video"] = ("Video", "Video"),
            ["HistoryKind_3D"] = ("3D", "3D"),
            ["HistoryKind_3DTripo"] = ("3D Tripo", "3D Tripo"),
            ["HistoryKind_Cartoon"] = ("Cartoon", "Cartoon"),
            ["HistoryKind_Edited"] = ("Bewerkt", "Edited"),
            ["HistoryKind_Upscale"] = ("Upscale", "Upscale"),
            ["HistoryKind_Variation"] = ("Variatie", "Variation"),

            ["Video_EndWithoutStart"] = (
                "Een eindbeeld kan alleen gebruikt worden samen met een startbeeld.",
                "An end image can only be used together with a start image."),
            ["Video_SendingRequest"] = (
                "Video-aanvraag wordt verstuurd (kan enkele minuten duren)...",
                "Sending video request (may take a few minutes)..."),
            ["Video_Received"] = ("Video ontvangen.", "Video received."),
            ["Video_UnexpectedInteraction"] = ("Onverwachte interactie-respons:\n{0}", "Unexpected interaction response:\n{0}"),
            ["Video_PollingWithStatus"] = (
                "Video wordt gegenereerd... (controle {0}, status: {1})",
                "Generating video... (check {0}, status: {1})"),
            ["Video_Failed"] = ("Video generatie mislukt: {0}", "Video generation failed: {0}"),
            ["Video_NoVideoInInteraction"] = ("Interactie klaar maar geen video gevonden.", "Interaction complete but no video found."),
            ["Video_SendingRequestShort"] = ("Video-aanvraag wordt verstuurd...", "Sending video request..."),
            ["Video_UnexpectedResponse"] = ("Onverwachte video-respons:\n{0}", "Unexpected video response:\n{0}"),
            ["Video_Polling"] = ("Video wordt gegenereerd... (controle {0})", "Generating video... (check {0})"),
            ["Video_NoVideoInOperation"] = (
                "Operatie klaar maar geen video gevonden in de respons.",
                "Operation complete but no video found in the response."),

            ["Image_NoImage"] = ("De API gaf geen beeld terug. {0}", "The API returned no image. {0}"),
            ["Image_Quota"] = ("Mogelijk is de quota op.", "The quota may be exhausted."),
            ["Image_NoEditedImage"] = ("De API gaf geen bewerkt beeld terug. {0}", "The API returned no edited image. {0}"),
            ["Analysis_NoResponse"] = ("Geen antwoord van de analyse-modell.", "No response from the analysis model."),
            ["Analysis_DefaultInstruction"] = ("Beschrijf dit beeld in het Nederlands.", "Describe this image in English."),

            ["Tripo_NoKey"] = (
                "Geen Tripo API-key ingesteld. Open Instellingen en voer je Tripo-key in.",
                "No Tripo API key set. Open Settings and enter your Tripo key."),
            ["Tripo_InvalidKey"] = (
                "De Tripo API-key is ongeldig. Gebruik de secret key die met tsk_ begint.",
                "The Tripo API key is invalid. Use the secret key that starts with tsk_."),
            ["Tripo_NoPhoto"] = ("Er is geen foto om naar Tripo te sturen.", "There is no photo to send to Tripo."),
            ["Tripo_PhotoTooLarge"] = ("De foto is groter dan 20 MB. Kies een kleinere foto.", "The photo is larger than 20 MB. Choose a smaller photo."),
            ["Tripo_Uploading"] = ("Tripo: foto uploaden...", "Tripo: uploading photo..."),
            ["Tripo_StartingTask"] = ("Tripo: 3D-taak starten...", "Tripo: starting 3D task..."),
            ["Tripo_Generating"] = ("Tripo: model wordt gegenereerd...", "Tripo: generating model..."),
            ["Tripo_NoModelUrl"] = ("Tripo gaf geen model-URL terug.", "Tripo returned no model URL."),
            ["Tripo_Downloading"] = ("Tripo: model downloaden...", "Tripo: downloading model..."),
            ["Tripo_Downloaded"] = ("Tripo: model gedownload.", "Tripo: model downloaded."),
            ["Tripo_Timeout"] = ("Tripo reageerde niet op tijd. Probeer het opnieuw.", "Tripo did not respond in time. Try again."),
            ["Tripo_Unreachable"] = ("Kan Tripo niet bereiken: {0}", "Cannot reach Tripo: {0}"),
            ["Tripo_NoFileToken"] = ("Tripo gaf geen file_token terug.", "Tripo returned no file_token."),
            ["Tripo_NoTaskId"] = ("Tripo gaf geen task_id terug.", "Tripo returned no task_id."),
            ["Tripo_GeneratingPercent"] = ("Tripo: model wordt gegenereerd... {0}%", "Tripo: generating model... {0}%"),
            ["Tripo_TaskFailed"] = ("Tripo-taak mislukt: {0}", "Tripo task failed: {0}"),
            ["Tripo_TaskTooLong"] = ("Tripo-taak duurde langer dan 15 minuten.", "Tripo task took longer than 15 minutes."),
            ["Tripo_DownloadFailed"] = ("Model downloaden mislukt (HTTP {0}).", "Model download failed (HTTP {0})."),
            ["Tripo_EmptyModel"] = ("Het gedownloade model is leeg of ongeldig.", "The downloaded model is empty or invalid."),
            ["Tripo_Unreadable"] = ("Tripo gaf een onleesbaar antwoord terug.", "Tripo returned an unreadable response."),
            ["Tripo_ApiError"] = ("Tripo API-fout.", "Tripo API error."),
            ["Tripo_NoData"] = ("Tripo gaf geen gegevens terug.", "Tripo returned no data."),
            ["Tripo_InvalidKeyHttp"] = ("Tripo API-key is ongeldig. Controleer de key in Instellingen.", "Tripo API key is invalid. Check the key in Settings."),
            ["Tripo_NoCredits"] = (
                "Onvoldoende Tripo-credits. Koop credits via platform.tripo3d.ai.",
                "Insufficient Tripo credits. Buy credits at platform.tripo3d.ai."),
            ["Tripo_TooMany"] = ("Te veel Tripo-aanvragen. Probeer het over een minuut opnieuw.", "Too many Tripo requests. Try again in a minute."),
            ["Tripo_HttpError"] = ("Tripo API-fout (HTTP {0}).", "Tripo API error (HTTP {0})."),
            ["Tripo_BuyCreditsSuffix"] = (". Koop credits via platform.tripo3d.ai.", ". Buy credits at platform.tripo3d.ai."),

            ["Ffmpeg_Downloading"] = ("FFmpeg wordt gedownload (±90 MB)...", "Downloading FFmpeg (±90 MB)..."),
            ["Ffmpeg_DownloadPercent"] = ("FFmpeg downloaden... {0}%", "Downloading FFmpeg... {0}%"),
            ["Ffmpeg_Extracting"] = ("FFmpeg uitpakken...", "Extracting FFmpeg..."),
            ["Ffmpeg_Done"] = ("FFmpeg is klaar.", "FFmpeg is ready."),
            ["Ffmpeg_NotFound"] = ("FFmpeg niet gevonden.", "FFmpeg not found."),
            ["Ffmpeg_NoStart"] = ("FFmpeg start niet.", "FFmpeg does not start."),

            ["Blender_NoUsableScript"] = (
                "Het model gaf geen bruikbaar Blender-script terug.",
                "The model returned no usable Blender script."),
            ["Blender_Incomplete"] = (
                "Het model gaf een onvolledig script terug ({0}). Probeer het opnieuw.",
                "The model returned an incomplete script ({0}). Try again."),
            ["Blender_TooLong"] = (
                "Het gegenereerde script was te lang en werd afgekapt. Probeer een eenvoudiger omschrijving.",
                "The generated script was too long and got cut off. Try a simpler description."),

            ["Bridge_PostOnly"] = ("Alleen POST wordt ondersteund.", "Only POST is supported."),
            ["Bridge_Empty"] = ("Leeg verzoek.", "Empty request."),
            ["Bridge_Unknown"] = ("Onbekend adres.", "Unknown address."),
            ["Bridge_ProcessError"] = ("Fout bij verwerken.", "Error while processing.")
        };

    public static readonly IReadOnlyDictionary<string, string> Literals = CreateLiterals();

    public static readonly IReadOnlyDictionary<string, string> ReverseLiterals = CreateReverseLiterals();

    private static IReadOnlyDictionary<string, string> CreateReverseLiterals()
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in Literals)
        {
            map.TryAdd(pair.Value, pair.Key);
        }
        return map;
    }

    private static IReadOnlyDictionary<string, string> CreateLiterals()
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);

        void Add(string nl, string en) => map[nl] = en;

        Add("Beeld", "Image");
        Add("Gratis", "Free");
        Add("Realistisch", "Realistic");
        Add("Architectuur", "Architecture");
        Add("Standaard", "Standard");
        Add("HD-textuur", "HD texture");
        Add("HD-geometrie", "HD geometry");
        Add("HD-textuur + geometrie", "HD texture + geometry");

        Add("Vrije prompt", "Free prompt");
        Add("Architectuur renders", "Architecture renders");
        Add("Productfotografie", "Product photography");
        Add("Personage / concept art", "Character / concept art");
        Add("Videoscene", "Video scene");
        Add("Volledige controle, geen sjabloon", "Full control, no template");
        Add("Architectuurvisualisatie zoals VizMaker", "Architectural visualization like VizMaker");
        Add("Studio-stijl productbeelden", "Studio-style product images");
        Add("Characters en concept art", "Characters and concept art");
        Add("Cinematische korte videoscene", "Cinematic short video scene");

        Add("Onderwerp", "Subject");
        Add("modern huis met grote glazen gevel", "modern house with large glass facade");
        Add("Tijd van dag", "Time of day");
        Add("Weer", "Weather");
        Add("Stijl", "Style");
        Add("Achtergrond", "Background");
        Add("Belichting", "Lighting");
        Add("Personage", "Character");
        Add("Expressie", "Expression");
        Add("Kunststijl", "Art style");
        Add("Cinematografie", "Cinematography");
        Add("Actie", "Action");
        Add("Sfeer", "Mood");
        Add("Camerabeweging", "Camera movement");

        Add("zonsopkomst", "sunrise");
        Add("ochtend", "morning");
        Add("middag", "afternoon");
        Add("zonsondergang", "sunset");
        Add("nacht met kunstlicht", "night with artificial light");
        Add("heldere lucht", "clear sky");
        Add("lichte bewolking", "light clouds");
        Add("bewolkt", "cloudy");
        Add("mist", "fog");
        Add("lichte regen", "light rain");
        Add("sneeuw", "snow");
        Add("ooghoogte vooraanzicht", "eye-level front view");
        Add("ooghoogte driekwart", "eye-level three-quarter view");
        Add("luchtfoto drone", "aerial drone view");
        Add("interieur groothoek", "interior wide-angle");
        Add("fotorealistische render", "photorealistic render");
        Add("architectonische schets", "architectural sketch");
        Add("aquarel concept", "watercolor concept");
        Add("kleimodel", "clay model");
        Add("blauwdrukstijl", "blueprint style");

        Add("minimalistische draadloze hoofdtelefoon", "minimalist wireless headphones");
        Add("naadloos wit", "seamless white");
        Add("grijs verloop", "gray gradient");
        Add("marmeren oppervlak", "marble surface");
        Add("houten tafel", "wooden table");
        Add("gekleurde studiowand", "colored studio wall");
        Add("wazig buiten", "blurred outdoors");
        Add("softbox diffuus", "diffuse softbox");
        Add("dramatisch randlicht", "dramatic rim light");
        Add("natuurlijk vensterlicht", "natural window light");
        Add("stemmig low-key", "moody low-key");
        Add("minimaal clean", "minimal clean");
        Add("eenvoudig", "simple");
        Add("gebalanceerd", "balanced");
        Add("zeer gedetailleerd", "very detailed");
        Add("extreem macro detail", "extreme macro detail");

        Add("vrouwelijke elfenjager met zilveren haar", "female elf hunter with silver hair");
        Add("neutraal", "neutral");
        Add("glimlachend", "smiling");
        Add("vastberaden", "determined");
        Add("mysterieus", "mysterious");
        Add("fel", "fierce");
        Add("melancholisch", "melancholic");
        Add("leren harnas met groene mantel", "leather armor with green cloak");
        Add("digitaal schilderij", "digital painting");
        Add("anime stijl", "anime style");
        Add("olieverfschilderij", "oil painting");
        Add("striptekening inkt", "comic ink drawing");
        Add("concept art schets", "concept art sketch");
        Add("eenvoudige vlakke kleuren", "simple flat colors");
        Add("matig detail", "moderate detail");
        Add("gedetailleerd", "detailed");
        Add("fijne details, getextureerd", "fine details, textured");

        Add("breed overzicht", "wide establishing shot");
        Add("middel tracking", "medium tracking");
        Add("luchtfoto", "aerial view");
        Add("een eenzame wandelaar op een bergkam bij zonsopkomst", "a lone hiker on a ridge at sunrise");
        Add("de wind jaagt de wolken snel door het dal", "the wind drives the clouds quickly through the valley");
        Add("episch", "epic");
        Add("kalm", "calm");
        Add("gespannen", "tense");
        Add("blij", "happy");
        Add("langzame dolly vooruit", "slow dolly forward");
        Add("statisch statief", "static tripod");
        Add("rondcirkelend", "orbiting");
        Add("crane omhoog", "crane up");

        Add("Weergave naar render", "Viewport to render");
        Add("Realisme toevoegen", "Add realism");
        Add("CCTV-beeld", "CCTV footage");
        Add("Laag standpunt", "Low angle");
        Add("Interactie", "Interaction");
        Add("Macro-opname", "Macro shot");
        Add("Actie-opname", "Action shot");
        Add("Objectopname", "Object shot");
        Add("Textuurclose-up", "Texture close-up");
        Add("Opruimen", "Declutter");
        Add("Verlaten", "Abandoned");
        Add("Onvoltooid", "Unfinished");
        Add("Kunstlicht", "Artificial light");
        Add("Nacht naar dag", "Night to day");
        Add("Gouden uur", "Golden hour");
        Add("Mensen toevoegen", "Add people");
        Add("Mensen blurren", "Blur people");
        Add("Auto's toevoegen", "Add cars");
        Add("Auto's blurren", "Blur cars");
        Add("Dronebeeld", "Drone view");
        Add("Variatie", "Variation");
        Add("Herfst", "Autumn");
        Add("Winter", "Winter");
        Add("Mist", "Fog");
        Add("Volumetrisch licht", "Volumetric light");
        Add("Vogels", "Birds");
        Add("Bloemen", "Flowers");
        Add("Gras", "Grass");
        Add("Bomen", "Trees");
        Add("Drone-shot", "Drone shot");
        Add("Rondje om object", "Orbit around object");
        Add("Nachtscene", "Night scene");
        Add("Sneeuw", "Snow");
        Add("Regen", "Rain");
        Add("Mensen", "People");
        Add("Overgang", "Transition");
        Add("Vliegende vogels", "Flying birds");
        Add("Dier in video", "Animal in video");
        Add("Lage camera", "Low camera");
        Add("Axonometrie", "Axonometric");
        Add("Blauwdruk", "Blueprint");
        Add("Ontwerpplank", "Design board");
        Add("Interieur", "Interior");
        Add("Exterieur", "Exterior");
        Add("Bovenaanzicht", "Top view");
        Add("Doorsnede", "Section");
        Add("Materialen", "Materials");
        Add("Massastudie", "Massing study");
        Add("Stedenbouw", "Urban design");
        Add("Klassiek", "Classic");

        return map;
    }
}
