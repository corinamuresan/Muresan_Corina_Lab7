using MuresanCorinaLab7.Models;

namespace MuresanCorinaLab7;

public partial class ProductPage : ContentPage
{
    ShopList sl;

    public ProductPage(ShopList slist)
    {
        InitializeComponent();
        sl = slist;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        await App.Database.SaveProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;
        if (product == null) return;

        await App.Database.DeleteProductAsync(product);
        listView.ItemsSource = await App.Database.GetProductsAsync();
        listView.SelectedItem = null;
    }

    async void OnAddButtonClicked(object sender, EventArgs e)
    {
        var p = listView.SelectedItem as Product;
        if (p == null) return;

        var lp = new ListProduct()
        {
            ShopListID = sl.ID,
            ProductID = p.ID
        };

        await App.Database.SaveListProductAsync(lp);
        await Navigation.PopAsync();
    }
}
