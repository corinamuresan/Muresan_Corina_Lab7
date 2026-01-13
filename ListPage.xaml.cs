using MuresanCorinaLab7.Models;
using System.Linq;

namespace MuresanCorinaLab7;

[QueryProperty(nameof(ItemId), "id")]
public partial class ListPage : ContentPage
{
    public int ItemId { get; set; }

    ShopList _item;
    Product selectedProduct;

    public ListPage()
    {
        InitializeComponent();

        _item = new ShopList();
        BindingContext = _item;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shops = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = shops;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        if (ItemId != 0)
        {
            var dbItem = await App.Database.GetShopListAsync(ItemId);
            if (dbItem != null)
            {
                _item = dbItem;
                BindingContext = _item;

                descriptionEditor.Text = _item.Description;

                listView.ItemsSource = await App.Database.GetListProductsAsync(_item.ID);

                if (_item.ShopID != 0)
                {
                    ShopPicker.SelectedItem = shops.FirstOrDefault(s => s.ID == _item.ShopID);
                }
            }
        }
        else
        {
            descriptionEditor.Text = _item.Description;

            listView.ItemsSource = null;
        }
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        _item.Description = descriptionEditor.Text;

        _item.Date = DateTime.UtcNow;

        var selectedShop = ShopPicker.SelectedItem as Shop;
        if (selectedShop != null)
        {
            _item.ShopID = selectedShop.ID;
        }
        else
        {
            await DisplayAlert("Info", "Alege un magazin din listă (Picker) înainte de Save.", "OK");
            return;
        }

        await App.Database.SaveShopListAsync(_item);

        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        if (_item.ID != 0)
        {
            await App.Database.DeleteShopListAsync(_item);
        }

        await Shell.Current.GoToAsync("//liste");
    }
    // când selectezi un produs din listă
    void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        selectedProduct = e.SelectedItem as Product;
    }

    // buton: Add/Choose Item to buy
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        // dacă lista nu e salvată încă, nu are ID și nu putem lega produse
        if (_item.ID == 0)
        {
            await DisplayAlert("Info", "Salvează mai întâi lista (Save), apoi poți adăuga produse.", "OK");
            return;
        }

        // deschide ProductPage și trimite lista curentă
        var page = new ProductPage(_item)
        {
            BindingContext = new Product()
        };

        await Navigation.PushAsync(page);
    }

    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        if (_item.ID == 0)
        {
            await DisplayAlert("Info", "Lista nu este salvată încă.", "OK");
            return;
        }

        if (selectedProduct == null)
        {
            await DisplayAlert("Info", "Selectează un produs din listă, apoi apasă Delete Item.", "OK");
            return;
        }

        await App.Database.DeleteListProductAsync(_item.ID, selectedProduct.ID);

        listView.ItemsSource = await App.Database.GetListProductsAsync(_item.ID);

        listView.SelectedItem = null;
        selectedProduct = null;
    }
}
