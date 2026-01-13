using Microsoft.Maui.Controls;
using MuresanCorinaLab7.Models;

namespace MuresanCorinaLab7;

public partial class ListEntryPage : ContentPage
{
    public ListEntryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // lăsăm UI-ul să se afișeze înainte de DB
        await Task.Delay(500);

        var items = await App.Database.GetShopListsWithShopAsync();
        listView.ItemsSource = items;
    }

    async void OnShopListAddedClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListPage
        {
            BindingContext = new ShopList()
        });
    }

    async void OnListItemSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var item = (ShopList)e.CurrentSelection[0];

        await Shell.Current.GoToAsync($"{nameof(ListPage)}?id={item.ID}");

        // ca să nu rămână selectat în UI
        ((CollectionView)sender).SelectedItem = null;
    }
    async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null)
            return;

        var item = e.SelectedItem as ShopListDisplay;
        if (item == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(ListPage)}?id={item.ID}");

        ((ListView)sender).SelectedItem = null;
    }
}
