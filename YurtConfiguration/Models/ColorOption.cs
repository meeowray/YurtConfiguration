

namespace YurtConfiguration.Models;
public class ColorOption
{
    public string Name { get; set; } = "";  // "Red"
    public string Hex { get; set; } = "";   // "#B22222"

    public ColorOption(string name, string hex)
    {
        Name = name;
        Hex = hex;
    }
    public override string ToString() => Name;
}

