using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YurtConfiguration.Models;
using YurtConfiguration.Services;

namespace YurtConfiguration.ViewModels;

public partial class CartViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public CartViewModel(DatabaseService db)
    {
        _db = db;
    }

    
    public ObservableCollection<YurtOrder> Orders { get; } = new();

    [ObservableProperty]
    private decimal total;

    // READ 
    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            Orders.Clear();
            var list = await _db.GetOrdersAsync();
            foreach (var order in list)
                Orders.Add(order);

            Total = Orders.Sum(o => o.TotalPrice);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // DELETE 
    [RelayCommand]
    private async Task DeleteAsync(YurtOrder order)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Delete order", $"Remove {order.Title} from the cart?", "Delete", "Cancel");
        if (!confirm)
            return;

        try
        {
            await _db.DeleteOrderAsync(order);
            Orders.Remove(order);                     
            Total = Orders.Sum(o => o.TotalPrice);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
    [RelayCommand]
    private async Task OpenAsync(YurtOrder order)
    {
        try
        {
            await Shell.Current.GoToAsync($"OrderDetailsPage?id={order.Id}");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}