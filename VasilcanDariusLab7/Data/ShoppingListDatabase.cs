using SQLite;
using VasilcanDariusLab7.Models;

namespace VasilcanDariusLab7.Data;

public class ShoppingListDatabase
{
    // Căutările simultane așteaptă aceeași inițializare a tabelului.
    readonly Lazy<Task<SQLiteAsyncConnection>> connection = new(GetConnectionAsync);

    static async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        var db = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await db.CreateTableAsync<ShopList>();
        return db;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await connection.Value;
        return await db.Table<ShopList>().OrderByDescending(s => s.Date).ToListAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        if (string.IsNullOrEmpty(text))
            return await GetShopListsAsync();

        var db = await connection.Value;
        return await db.Table<ShopList>()
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date).ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await connection.Value;
        return await db.Table<ShopList>().Where(s => s.ID == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList list)
    {
        var db = await connection.Value;
        return list.ID == 0 ? await db.InsertAsync(list) : await db.UpdateAsync(list);
    }

    public async Task<int> DeleteShopListAsync(ShopList list)
    {
        var db = await connection.Value;
        return await db.DeleteAsync(list);
    }
}
