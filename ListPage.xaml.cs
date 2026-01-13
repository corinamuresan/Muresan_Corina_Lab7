using MuresanCorinaLab7.Models;

namespace MuresanCorinaLab7;

[QueryProperty(nameof(ItemId), "id")]
public partial class ListPage : ContentPage
{
    // aici vine id-ul din navigare: ?id=3
    public int ItemId { get; set; }

    ShopList _item;

    public ListPage()
    {
        InitializeComponent();

        // implicit: item nou (Add)
        _item = new ShopList();
        BindingContext = _item;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // dacă avem id (edit), încărcăm item-ul din DB
        if (ItemId != 0)
        {
            var dbItem = await App.Database.GetShopListAsync(ItemId);
            if (dbItem != null)
            {
                _item = dbItem;
                BindingContext = _item;

                // ca să vezi textul sigur în editor
                descriptionEditor.Text = _item.Description;
            }
        }
        else
        {
            // Add (item nou)
            descriptionEditor.Text = _item.Description;
        }
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        _item.Description = descriptionEditor.Text;

        await App.Database.SaveShopListAsync(_item);

        // întoarce-te la tab-ul Liste (vezi PASUL 4 pentru Route="liste")
        await Shell.Current.GoToAsync("//liste");
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        // dacă e item existent, îl ștergem
        if (_item.ID != 0)
        {
            await App.Database.DeleteShopListAsync(_item);
        }

        await Shell.Current.GoToAsync("//liste");
    }
}
