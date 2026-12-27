

namespace YurtConfiguration.Models;

    public class PackageOption
    {
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal PriceMultiplier { get; set; } // 1.0 = 100% price
    public override string ToString() => Name;
}

