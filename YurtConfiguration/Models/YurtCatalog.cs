

namespace YurtConfiguration.Models;
public static class YurtCatalog
{
    public static List<YurtSize> Sizes { get; } = new()
    {
        new() { Bash = 35,  DiameterM = 3.0, HeightM = 2.3, BasePrice = 2500 },
        new() { Bash = 45,  DiameterM = 3.5, HeightM = 2.5, BasePrice = 3200 },
        new() { Bash = 55,  DiameterM = 4.0, HeightM = 2.7, BasePrice = 3900 },
        new() { Bash = 65,  DiameterM = 4.5, HeightM = 2.9, BasePrice = 4700 },
        new() { Bash = 75,  DiameterM = 5.0, HeightM = 3.1, BasePrice = 5500 },
        new() { Bash = 85,  DiameterM = 6.0, HeightM = 3.4, BasePrice = 6500 },
        new() { Bash = 100, DiameterM = 7.0, HeightM = 3.7, BasePrice = 8000 },
        new() { Bash = 125, DiameterM = 8.0, HeightM = 4.0, BasePrice = 10000 },
    };
    public static List<PackageOption> Packages { get; } = new()
    {
        new() { Name = "Frame only", PriceMultiplier = 0.5m,
                Description = "Wooden frame: kerege (walls), uuk (roof poles), tunduk (crown), door. No felt." },
        new() { Name = "Frame + felt", PriceMultiplier = 0.8m,
                Description = "Frame plus white outer felt covers and chiy (reed wall mats)." },
        new() { Name = "Complete", PriceMultiplier = 1.0m,
                Description = "Everything: frame, felt, chiy, zhabyk bash with fringe and interior decorations." },
    };
    public static List<ColorOption> ZhabykBashColors { get; } = new()
    {
        new("Red", "#B22222"), new("Green", "#2E7D32"), new("Grey-white", "#B8B5AD"),
        new("Yellow-white", "#E6D58A"), new("Blue", "#1F3A93"), new("Brown", "#5B3A29"),
    };

    public static List<ColorOption> PatternColors { get; } = new()
    {
        new("Green", "#2E7D32"), new("Red", "#B22222"), new("Blue", "#1F3A93"),
        new("Brown", "#5B3A29"), new("Grey", "#8A8A8A"),
    };

    public static List<ColorOption> FrameColors { get; } = new()
    {
        new("Classic red", "#B22222"), new("Milky", "#EFE6D2"), new("Golden honey", "#C8923A"),
    };
}

