using System.Globalization;
using SQLite;
using VasilcanDariusLab7.Data;
using VasilcanDariusLab7.Models;

namespace VasilcanDariusLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        BindingContext = query.TryGetValue("ShopList", out var value) && value is ShopList list
            ? list : new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var list = (ShopList)BindingContext;
        if (string.IsNullOrWhiteSpace(list.Description))
        {
            await DisplayAlertAsync("Date incomplete", "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        // Validăm textul introdus înainte de a înlocui bugetul anterior.
        string? text = budgetEntry.Text?.Trim().Replace(',', '.');
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                              out decimal budget) || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid", "Introduceți un număr pozitiv pentru buget.", "OK");
            return;
        }

        list.Description = list.Description.Trim();
        list.Budget = budget;
        list.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(list);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        {
            await DisplayAlertAsync("Eroare", "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var list = (ShopList)BindingContext;
        if (list.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{list.Description}”?", "Da", "Nu");
            if (!confirm) return;
            await database.DeleteShopListAsync(list);
        }
        await Shell.Current.GoToAsync("..");
    }
}
