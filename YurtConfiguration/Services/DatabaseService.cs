using SQLite;
using YurtConfiguration.Models;

namespace YurtConfiguration.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    // open database only once and creating table if not yet
    private async Task InitAsync()
    {
        if (_db != null)
            return;

        var path = Path.Combine(FileSystem.AppDataDirectory, "yurts.db3");
        _db = new SQLiteAsyncConnection(path);
        await _db.CreateTableAsync<YurtOrder>();
    }

    
    public async Task<List<YurtOrder>> GetOrdersAsync()
    {
        await InitAsync();
        return await _db!.Table<YurtOrder>()
                         .OrderByDescending(o => o.CreatedAt)
                         .ToListAsync();
    }

    // oder by number
    public async Task<YurtOrder?> GetOrderAsync(int id)
    {
        await InitAsync();
        return await _db!.Table<YurtOrder>()
                         .Where(o => o.Id == id)
                         .FirstOrDefaultAsync();
    }

    
    public async Task<int> SaveOrderAsync(YurtOrder order)
    {
        await InitAsync();
        if (order.Id != 0)
            return await _db!.UpdateAsync(order);   // already in the base-> update 
        else
            return await _db!.InsertAsync(order);   // new -> add 
    }

    
    public async Task<int> DeleteOrderAsync(YurtOrder order)
    {
        await InitAsync();
        return await _db!.DeleteAsync(order);
    }
}

