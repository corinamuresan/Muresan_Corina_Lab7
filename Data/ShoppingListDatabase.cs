using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using MuresanCorinaLab7.Models;

namespace MuresanCorinaLab7.Data
{
    public class ShoppingListDatabase
    {
        readonly SQLiteAsyncConnection _database;
        bool _initialized;

        public ShoppingListDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
        }

        // ✅ Inițializare DB (se execută o singură dată)
        async Task Init()
        {
            if (_initialized)
                return;

            await _database.CreateTableAsync<ShopList>();
            await _database.CreateTableAsync<Product>();
            await _database.CreateTableAsync<ListProduct>();
            await _database.CreateTableAsync<Shop>();

            _initialized = true;
        }

        // -------------------------
        // SHOPLIST
        // -------------------------

        public async Task<List<ShopList>> GetShopListsAsync()
        {
            await Init();
            return await _database.Table<ShopList>().ToListAsync();
        }

        public async Task<ShopList> GetShopListAsync(int id)
        {
            await Init();
            return await _database.Table<ShopList>()
                .Where(i => i.ID == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveShopListAsync(ShopList slist)
        {
            await Init();

            if (slist.ID != 0)
                return await _database.UpdateAsync(slist);
            else
                return await _database.InsertAsync(slist);
        }

        public async Task<int> DeleteShopListAsync(ShopList slist)
        {
            await Init();
            return await _database.DeleteAsync(slist);
        }

        // -------------------------
        // PRODUCT
        // -------------------------

        public async Task<List<Product>> GetProductsAsync()
        {
            await Init();
            return await _database.Table<Product>().ToListAsync();
        }

        public async Task<int> SaveProductAsync(Product product)
        {
            await Init();

            if (product.ID != 0)
                return await _database.UpdateAsync(product);
            else
                return await _database.InsertAsync(product);
        }

        public async Task<int> DeleteProductAsync(Product product)
        {
            await Init();
            return await _database.DeleteAsync(product);
        }

        // -------------------------
        // LISTPRODUCT (legătura între listă și produse)
        // -------------------------

        public async Task<int> SaveListProductAsync(ListProduct listp)
        {
            await Init();

            if (listp.ID != 0)
                return await _database.UpdateAsync(listp);
            else
                return await _database.InsertAsync(listp);
        }

        public async Task<List<Product>> GetListProductsAsync(int shoplistid)
        {
            await Init();
            return await _database.QueryAsync<Product>(
                "select P.ID, P.Description from Product P " +
                "inner join ListProduct LP on P.ID = LP.ProductID " +
                "where LP.ShopListID = ?",
                shoplistid);
        }

        public async Task<int> DeleteListProductAsync(int shopListId, int productId)
        {
            await Init();
            return await _database.ExecuteAsync(
                "delete from ListProduct where ShopListID = ? and ProductID = ?",
                shopListId, productId);
        }

        // -------------------------
        // SHOP
        // -------------------------

        public async Task<List<Shop>> GetShopsAsync()
        {
            await Init();
            return await _database.Table<Shop>().ToListAsync();
        }

        public async Task<int> SaveShopAsync(Shop shop)
        {
            await Init();

            if (shop.ID != 0)
                return await _database.UpdateAsync(shop);
            else
                return await _database.InsertAsync(shop);
        }

        public async Task<int> DeleteShopAsync(Shop shop)
        {
            await Init();
            return await _database.DeleteAsync(shop);
        }

        // -------------------------
        // SHOPLIST + SHOP NAME (pentru afișare în pagina cu liste)
        // -------------------------

        public async Task<List<ShopListDisplay>> GetShopListsWithShopAsync()
        {
            await Init();
            return await _database.QueryAsync<ShopListDisplay>(
                "SELECT SL.ID, SL.Description, S.ShopName as ShopName " +
                "FROM ShopList SL " +
                "LEFT JOIN Shop S ON SL.ShopID = S.ID"
            );
        }
    }
}
