using SQLite;

namespace YurtConfiguration.Models;
public class YurtOrder
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // configuration of yurt
    public int SizeBash { get; set; }
    public string PackageName { get; set; } = "";
    public string ZhabykBashColorName { get; set; } = "";
    public string ZhabykBashColorHex { get; set; } = "";
    public string PatternColorName { get; set; } = "";
    public string PatternColorHex { get; set; } = "";
    public string FrameColorName { get; set; } = "";
    public string FrameColorHex { get; set; } = "";

    // client
    public string CustomerName { get; set; } = "";
    public string CustomerContact { get; set; } = "";
    public string Comment { get; set; } = "";

    // delivery
    public double? DeliveryLatitude { get; set; }
    public double? DeliveryLongitude { get; set; }
    public double DeliveryDistanceKm { get; set; }
    public int DeliveryDays { get; set; }
    public decimal DeliveryPrice { get; set; }

    // price and date
    public decimal YurtPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Ignore] 
    public decimal TotalPrice => YurtPrice + DeliveryPrice;
    [Ignore]
    public string Title => $"{SizeBash} bash boz ui";
}

