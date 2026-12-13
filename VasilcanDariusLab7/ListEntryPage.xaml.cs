using VasilcanDariusLab7.Data;
using VasilcanDariusLab7.Models;

namespace VasilcanDariusLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;
    int requestId;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync(searchBar.Text ?? "");
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        => await RefreshAsync(e.NewTextValue ?? "");

    async Task RefreshAsync(string text)
    {
        int current = ++requestId;
        var lists = await database.SearchShopListsAsync(text);
        // Ignorăm rezultatele întârziate ale căutărilor anterioare.
        if (current != requestId) return;
        emptyLabel.Text = text.Length == 0 ? "No shopping lists yet." : "No matching lists.";
        collectionView.ItemsSource = lists;
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
        => await OpenAsync(new ShopList());

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList list) return;
        collectionView.SelectedItem = null;
        await OpenAsync(list);
    }

    static Task OpenAsync(ShopList list) => Shell.Current.GoToAsync(nameof(ListPage),
        new Dictionary<string, object> { ["ShopList"] = list });
}
