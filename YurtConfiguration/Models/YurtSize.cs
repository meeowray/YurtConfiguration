

namespace YurtConfiguration.Models;

    public class YurtSize
    {
        public int Bash { get; set; }            // 75 → also quantity of uuk
        public double DiameterM { get; set; }    // diameter in meters
        public double HeightM { get; set; }      // height in meters
        public decimal BasePrice { get; set; }   // price for total complect 

        // what the user sees in the list
        public string DisplayName => $"{Bash} bash boz ui";
        public string Description =>
            $"{Bash} roof poles (uuk) · Ø {DiameterM} m · height {HeightM} m";

    public override string ToString() => DisplayName;
}

