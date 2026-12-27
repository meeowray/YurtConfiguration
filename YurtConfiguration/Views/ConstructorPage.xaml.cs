using YurtConfiguration.ViewModels;

namespace YurtConfiguration.Views;

public partial class ConstructorPage : ContentPage
{
    public ConstructorPage(ConstructorViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}