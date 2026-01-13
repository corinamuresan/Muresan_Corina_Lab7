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

        var items = await App.Database.GetShopListsAsync();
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

        var selected = (ShopList)e.SelectedItem;

        // mergem la pagina de edit cu id-ul item-ului selectat
        await Shell.Current.GoToAsync($"listpage?id={selected.ID}");

        // ca să nu rămână portocaliu și să poți selecta iar după
        listView.SelectedItem = null;
    }
}
