namespace GeminiStudio.Core.Prompts;

public static class BuiltinTemplates
{
    public static readonly IReadOnlyList<PromptTemplate> All = new[]
    {
        new PromptTemplate
        {
            Id = "freeform",
            Name = "Vrije prompt",
            Description = "Volledige controle, geen sjabloon",
            BasePrompt = "{{prompt}}",
            Parameters = new[]
            {
                new PromptParameter
                {
                    Token = "prompt",
                    Label = "Prompt",
                    Kind = PromptParameterKind.Text,
                    DefaultValue = ""
                }
            }
        },
        new PromptTemplate
        {
            Id = "archviz",
            Name = "Architectuur renders",
            Description = "Architectuurvisualisatie zoals VizMaker",
            BasePrompt =
                "Architectural visualization of {{subject}}, {{time_of_day}} lighting, {{weather}} weather, " +
                "photorealistic, 8k, detailed materials, {{camera}} camera angle, {{style}} style",
            Parameters = new[]
            {
                new PromptParameter { Token = "subject", Label = "Onderwerp", Kind = PromptParameterKind.Text, DefaultValue = "modern huis met grote glazen gevel" },
                new PromptParameter
                {
                    Token = "time_of_day", Label = "Tijd van dag", Kind = PromptParameterKind.Option,
                    DefaultValue = "golden hour",
                    Options = new[] { "zonsopkomst", "ochtend", "middag", "golden hour", "zonsondergang", "nacht met kunstlicht" }
                },
                new PromptParameter
                {
                    Token = "weather", Label = "Weer", Kind = PromptParameterKind.Option,
                    DefaultValue = "heldere lucht",
                    Options = new[] { "heldere lucht", "lichte bewolking", "bewolkt", "mist", "lichte regen", "sneeuw" }
                },
                new PromptParameter
                {
                    Token = "camera", Label = "Camera", Kind = PromptParameterKind.Option,
                    DefaultValue = "ooghoogte driekwart",
                    Options = new[] { "ooghoogte vooraanzicht", "ooghoogte driekwart", "luchtfoto drone", "interieur groothoek", "close-up detail" }
                },
                new PromptParameter
                {
                    Token = "style", Label = "Stijl", Kind = PromptParameterKind.Option,
                    DefaultValue = "fotorealistische render",
                    Options = new[] { "fotorealistische render", "architectonische schets", "aquarel concept", "kleimodel", "blauwdrukstijl" }
                }
            }
        },
        new PromptTemplate
        {
            Id = "product",
            Name = "Productfotografie",
            Description = "Studio-stijl productbeelden",
            BasePrompt =
                "Product photography of {{product}}, {{background}} background, {{lighting}} lighting, " +
                "{{detail}} detail level, commercial advertising quality, sharp focus",
            Parameters = new[]
            {
                new PromptParameter { Token = "product", Label = "Product", Kind = PromptParameterKind.Text, DefaultValue = "minimalistische draadloze hoofdtelefoon" },
                new PromptParameter
                {
                    Token = "background", Label = "Achtergrond", Kind = PromptParameterKind.Option,
                    DefaultValue = "naadloos wit",
                    Options = new[] { "naadloos wit", "grijs verloop", "marmeren oppervlak", "houten tafel", "gekleurde studiowand", "wazig buiten" }
                },
                new PromptParameter
                {
                    Token = "lighting", Label = "Belichting", Kind = PromptParameterKind.Option,
                    DefaultValue = "softbox diffuus",
                    Options = new[] { "softbox diffuus", "dramatisch randlicht", "natuurlijk vensterlicht", "high-key studio", "stemmig low-key" }
                },
                new PromptParameter
                {
                    Token = "detail", Label = "Detail", Kind = PromptParameterKind.Slider,
                    DefaultValue = "70", Min = 0, Max = 100, Step = 10,
                    SliderLabels = new Dictionary<double, string>
                    {
                        [0] = "minimaal clean",
                        [30] = "eenvoudig",
                        [50] = "gebalanceerd",
                        [70] = "zeer gedetailleerd",
                        [90] = "extreem macro detail",
                        [100] = "extreem macro detail"
                    }
                }
            }
        },
        new PromptTemplate
        {
            Id = "character",
            Name = "Personage / concept art",
            Description = "Characters en concept art",
            BasePrompt =
                "{{character}}, {{expression}} expression, {{outfit}} outfit, {{art_style}} art style, " +
                "{{detail}} detail, dramatic composition",
            Parameters = new[]
            {
                new PromptParameter { Token = "character", Label = "Personage", Kind = PromptParameterKind.Text, DefaultValue = "vrouwelijke elfenjager met zilveren haar" },
                new PromptParameter
                {
                    Token = "expression", Label = "Expressie", Kind = PromptParameterKind.Option,
                    DefaultValue = "vastberaden",
                    Options = new[] { "neutraal", "glimlachend", "vastberaden", "mysterieus", "fel", "melancholisch" }
                },
                new PromptParameter { Token = "outfit", Label = "Outfit", Kind = PromptParameterKind.Text, DefaultValue = "leren harnas met groene mantel" },
                new PromptParameter
                {
                    Token = "art_style", Label = "Kunststijl", Kind = PromptParameterKind.Option,
                    DefaultValue = "digitaal schilderij",
                    Options = new[] { "digitaal schilderij", "anime stijl", "olieverfschilderij", "striptekening inkt", "3d render", "concept art schets" }
                },
                new PromptParameter
                {
                    Token = "detail", Label = "Detail", Kind = PromptParameterKind.Slider,
                    DefaultValue = "80", Min = 0, Max = 100, Step = 10,
                    SliderLabels = new Dictionary<double, string>
                    {
                        [0] = "eenvoudige vlakke kleuren",
                        [40] = "matig detail",
                        [70] = "gedetailleerd",
                        [100] = "fijne details, getextureerd"
                    }
                }
            }
        },
        new PromptTemplate
        {
            Id = "video-scene",
            Name = "Videoscene",
            Description = "Cinematische korte videoscene",
            BasePrompt =
                "{{cinematography}} shot of {{subject}}: {{action}}. {{mood}} atmosphere, {{camera_move}} camera movement, cinematic lighting",
            Parameters = new[]
            {
                new PromptParameter
                {
                    Token = "cinematography", Label = "Cinematografie", Kind = PromptParameterKind.Option,
                    DefaultValue = "breed overzicht",
                    Options = new[] { "breed overzicht", "close-up", "middel tracking", "luchtfoto", "over-the-shoulder" }
                },
                new PromptParameter { Token = "subject", Label = "Onderwerp", Kind = PromptParameterKind.Text, DefaultValue = "een eenzame wandelaar op een bergkam bij zonsopkomst" },
                new PromptParameter { Token = "action", Label = "Actie", Kind = PromptParameterKind.Text, DefaultValue = "de wind jaagt de wolken snel door het dal" },
                new PromptParameter
                {
                    Token = "mood", Label = "Sfeer", Kind = PromptParameterKind.Option,
                    DefaultValue = "episch",
                    Options = new[] { "episch", "kalm", "gespannen", "blij", "mysterieus", "melancholisch" }
                },
                new PromptParameter
                {
                    Token = "camera_move", Label = "Camerabeweging", Kind = PromptParameterKind.Option,
                    DefaultValue = "langzame dolly vooruit",
                    Options = new[] { "statisch statief", "langzame dolly vooruit", "handheld", "rondcirkelend", "crane omhoog" }
                }
            }
        }
    };

    public static PromptTemplate? Find(string id) => All.FirstOrDefault(t => t.Id == id);
}
