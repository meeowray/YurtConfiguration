using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YurtConfiguration.Models;
using YurtConfiguration.Services;

namespace YurtConfiguration.ViewModels;

public partial class ConstructorViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ConstructorViewModel(DatabaseService db)
    {
        _db = db;
    }

    //choosinf list from catalog
    public List<YurtSize> Sizes => YurtCatalog.Sizes;
    public List<PackageOption> Packages => YurtCatalog.Packages;
    public List<ColorOption> ZhabykBashColors => YurtCatalog.ZhabykBashColors;
    public List<ColorOption> PatternColors => YurtCatalog.PatternColors;
    public List<ColorOption> FrameColors => YurtCatalog.FrameColors;

    //what did user choose 
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Price))]
    private YurtSize selectedSize = YurtCatalog.Sizes[4];          // 75 bash

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Price))]
    private PackageOption selectedPackage = YurtCatalog.Packages[2]; // Complete

    [ObservableProperty]
    private ColorOption selectedZhabykBashColor = YurtCatalog.ZhabykBashColors[0];

    [ObservableProperty]
    private ColorOption selectedPatternColor = YurtCatalog.PatternColors[0];

    [ObservableProperty]
    private ColorOption selectedFrameColor = YurtCatalog.FrameColors[0];

    //prices calculates automatically
    public decimal Price => SelectedSize.BasePrice * SelectedPackage.PriceMultiplier;

    // Add to cart
    [RelayCommand]
    private async Task AddToCartAsync()
    {
        try
        {
            var order = new YurtOrder
            {
                SizeBash = SelectedSize.Bash,
                PackageName = SelectedPackage.Name,
                ZhabykBashColorName = SelectedZhabykBashColor.Name,
                ZhabykBashColorHex = SelectedZhabykBashColor.Hex,
                PatternColorName = SelectedPatternColor.Name,
                PatternColorHex = SelectedPatternColor.Hex,
                FrameColorName = SelectedFrameColor.Name,
                FrameColorHex = SelectedFrameColor.Hex,
                YurtPrice = Price,
                CreatedAt = DateTime.Now
            };

            await _db.SaveOrderAsync(order);   // CREATE
            await Shell.Current.DisplayAlert("Added to cart",
                $"{SelectedSize.DisplayName} — ${Price:N0}", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
