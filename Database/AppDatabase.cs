using MobileBazar.Models;
using SQLite;

namespace MobileBazar.Database;

public class AppDatabase
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_database is not null)
            return _database;

        await _initLock.WaitAsync();
        try
        {
            if (_database is null)
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "mobilebazar.db3");
                _database = new SQLiteAsyncConnection(dbPath,
                    SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

                await _database.CreateTableAsync<User>();
                await _database.CreateTableAsync<WishlistItem>();
                await SeedDefaultUsersAsync(_database);
            }
            return _database;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private static async Task SeedDefaultUsersAsync(SQLiteAsyncConnection db)
    {
        var adminEmail = "admin@mobilebazar.com";
        if (await db.Table<User>().FirstOrDefaultAsync(u => u.Email == adminEmail) is null)
        {
            await db.InsertAsync(new User
            {
                FullName = "Store Admin",
                Email = adminEmail,
                PhoneNumber = "+1 800 555 0100",
                PasswordHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("Admin@123"))),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            });
        }

        var customerEmail = "customer@mobilebazar.com";
        if (await db.Table<User>().FirstOrDefaultAsync(u => u.Email == customerEmail) is null)
        {
            await db.InsertAsync(new User
            {
                FullName = "Demo Customer",
                Email = customerEmail,
                PhoneNumber = "+1 800 555 0199",
                PasswordHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("Demo@123"))),
                Role = "Customer",
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    // User Operations
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        var db = await GetConnectionAsync();
        var normalized = email.Trim().ToLowerInvariant();
        return await db.Table<User>().FirstOrDefaultAsync(u => u.Email == normalized);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<User>().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<int> InsertUserAsync(User user)
    {
        var db = await GetConnectionAsync();
        user.Email = user.Email.Trim().ToLowerInvariant();
        return await db.InsertAsync(user);
    }

    public async Task<int> UpdateUserAsync(User user)
    {
        var db = await GetConnectionAsync();
        return await db.UpdateAsync(user);
    }

    // Wishlist Operations
    public async Task<List<WishlistItem>> GetWishlistItemsAsync(int userId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<WishlistItem>()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync();
    }

    public async Task<bool> IsInWishlistAsync(int userId, int mobileId)
    {
        var db = await GetConnectionAsync();
        var item = await db.Table<WishlistItem>()
            .FirstOrDefaultAsync(w => w.UserId == userId && w.MobileId == mobileId);
        return item is not null;
    }

    public async Task AddToWishlistAsync(int userId, int mobileId)
    {
        var db = await GetConnectionAsync();
        var exists = await IsInWishlistAsync(userId, mobileId);
        if (!exists)
        {
            await db.InsertAsync(new WishlistItem
            {
                UserId = userId,
                MobileId = mobileId,
                AddedAt = DateTime.UtcNow
            });
        }
    }

    public async Task RemoveFromWishlistAsync(int userId, int mobileId)
    {
        var db = await GetConnectionAsync();
        await db.Table<WishlistItem>()
            .DeleteAsync(w => w.UserId == userId && w.MobileId == mobileId);
    }
}
