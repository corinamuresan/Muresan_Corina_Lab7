using MuresanCorinaLab7.Models;

namespace MuresanCorinaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (string.IsNullOrWhiteSpace(shop.ShopName) || string.IsNullOrWhiteSpace(shop.Adress))
        {
            await DisplayAlert("Error", "Please enter Shop Name and Address.", "OK");
            return;
        }

        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (shop.ID != 0)
            await App.Database.DeleteShopAsync(shop);

        await Navigation.PopAsync();
    }
}
