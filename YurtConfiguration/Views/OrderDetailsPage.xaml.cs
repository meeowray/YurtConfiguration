using YurtConfiguration.ViewModels;

namespace YurtConfiguration.Views;

public partial class OrderDetailsPage : ContentPage
{
    public OrderDetailsPage(OrderDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}