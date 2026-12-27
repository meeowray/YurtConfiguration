using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YurtConfiguration.Models;
using YurtConfiguration.Services;

namespace YurtConfiguration.ViewModels;

public partial class OrderDetailsViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _db;
    private YurtOrder? _order;

    public OrderDetailsViewModel(DatabaseService db)
    {
        _db = db;
    }

    
    public List<YurtSize> Sizes => YurtCatalog.Sizes;
    public List<PackageOption> Packages => YurtCatalog.Packages;
    public List<ColorOption> ZhabykBashColors => YurtCatalog.ZhabykBashColors;
    public List<ColorOption> PatternColors => YurtCatalog.PatternColors;
    public List<ColorOption> FrameColors => YurtCatalog.FrameColors;

    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Price))]
    private YurtSize? selectedSize;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Price))]
    private PackageOption? selectedPackage;

    [ObservableProperty] private ColorOption? selectedZhabykBashColor;
    [ObservableProperty] private ColorOption? selectedPatternColor;
    [ObservableProperty] private ColorOption? selectedFrameColor;

    [ObservableProperty] private string customerName = "";
    [ObservableProperty] private string customerContact = "";
    [ObservableProperty] private string comment = "";
    [ObservableProperty] private string deliveryInfo = "Delivery location not set yet.";

    public decimal Price =>
        (SelectedSize?.BasePrice ?? 0) * (SelectedPackage?.PriceMultiplier ?? 0);

    
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out int id))
            await LoadAsync(id);
    }

    /
    private async Task LoadAsync(int id)
    {
        try
        {
            _order = await _db.GetOrderAsync(id);
            if (_order == null)
                return;

            SelectedSize = Sizes.FirstOrDefault(s => s.Bash == _order.SizeBash);
            SelectedPackage = Packages.FirstOrDefault(p => p.Name == _order.PackageName);
            SelectedZhabykBashColor = ZhabykBashColors.FirstOrDefault(c => c.Hex == _order.ZhabykBashColorHex);
            SelectedPatternColor = PatternColors.FirstOrDefault(c => c.Hex == _order.PatternColorHex);
            SelectedFrameColor = FrameColors.FirstOrDefault(c => c.Hex == _order.FrameColorHex);
            CustomerName = _order.CustomerName;
            CustomerContact = _order.CustomerContact;
            Comment = _order.Comment;
            UpdateDeliveryInfo();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    
    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_order == null || SelectedSize == null || SelectedPackage == null ||
            SelectedZhabykBashColor == null || SelectedPatternColor == null || SelectedFrameColor == null)
            return;

        if (string.IsNullOrWhiteSpace(CustomerName))
        {
            await Shell.Current.DisplayAlert("Missing name", "Enter your name so we know who ordered.", "OK");
            return;
        }

        try
        {
            _order.SizeBash = SelectedSize.Bash;
            _order.PackageName = SelectedPackage.Name;
            _order.ZhabykBashColorName = SelectedZhabykBashColor.Name;
            _order.ZhabykBashColorHex = SelectedZhabykBashColor.Hex;
            _order.PatternColorName = SelectedPatternColor.Name;
            _order.PatternColorHex = SelectedPatternColor.Hex;
            _order.FrameColorName = SelectedFrameColor.Name;
            _order.FrameColorHex = SelectedFrameColor.Hex;
            _order.CustomerName = CustomerName.Trim();
            _order.CustomerContact = CustomerContact.Trim();
            _order.Comment = Comment.Trim();
            _order.YurtPrice = Price;

            await _db.SaveOrderAsync(_order);   
            await Shell.Current.DisplayAlert("Saved", "Your order was updated.", "OK");
            await Shell.Current.GoToAsync("..");  
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
    private void UpdateDeliveryInfo()
    {
        if (_order?.DeliveryLatitude == null)
        {
            DeliveryInfo = "Delivery location not set yet.";
            return;
        }
        DeliveryInfo = $"Distance: {_order.DeliveryDistanceKm:N0} km · Delivery: ${_order.DeliveryPrice:N0} · Ready in about {_order.DeliveryDays} days";
    }

    
    [RelayCommand]
    private async Task SetDeliveryLocationAsync()
    {
        if (_order == null) return;
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                await Shell.Current.DisplayAlert("No permission", "Allow location access to calculate delivery.", "OK");
                return;
            }

            var location = await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
            if (location == null)
            {
                await Shell.Current.DisplayAlert("Location", "Could not get your location. Try again.", "OK");
                return;
            }

            var (km, days, price) = DeliveryCalculator.Calculate(location);
            _order.DeliveryLatitude = location.Latitude;
            _order.DeliveryLongitude = location.Longitude;
            _order.DeliveryDistanceKm = km;
            _order.DeliveryDays = days;
            _order.DeliveryPrice = price;

            await _db.SaveOrderAsync(_order);
            UpdateDeliveryInfo();
        }
        catch (FeatureNotEnabledException)
        {
            await Shell.Current.DisplayAlert("Location is off", "Turn on location in phone settings.", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    
    [RelayCommand]
    private async Task ShowOnMapAsync()
    {
        if (_order?.DeliveryLatitude == null || _order.DeliveryLongitude == null)
        {
            await Shell.Current.DisplayAlert("Map", "Set the delivery location first.", "OK");
            return;
        }
        try
        {
            var place = new Location(_order.DeliveryLatitude.Value, _order.DeliveryLongitude.Value);
            await Map.Default.OpenAsync(place, new MapLaunchOptions { Name = "Yurt delivery place" });
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    
    [RelayCommand]
    private async Task SendOrderAsync()
    {
        if (_order == null) return;
        if (string.IsNullOrWhiteSpace(CustomerName))
        {
            await Shell.Current.DisplayAlert("Missing name", "Enter your name before sending.", "OK");
            return;
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Yurt order #{_order.Id}");
        sb.AppendLine($"Size: {SelectedSize?.DisplayName}");
        sb.AppendLine($"Package: {SelectedPackage?.Name}");
        sb.AppendLine($"Zhabyk bash + fringe: {SelectedZhabykBashColor?.Name}");
        sb.AppendLine($"Chiy pattern: {SelectedPatternColor?.Name}");
        sb.AppendLine($"Frame: {SelectedFrameColor?.Name}");
        sb.AppendLine($"Yurt price: ${Price:N0}");
        sb.AppendLine(DeliveryInfo);
        if (_order.DeliveryLatitude != null)
            sb.AppendLine(FormattableString.Invariant(
                $"Delivery place: https://maps.google.com/?q={_order.DeliveryLatitude},{_order.DeliveryLongitude}"));
        sb.AppendLine($"Customer: {CustomerName}, {CustomerContact}");
        if (!string.IsNullOrWhiteSpace(Comment))
            sb.AppendLine($"Comment: {Comment}");

        try
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = "Send yurt order",
                Text = sb.ToString()
            });
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}