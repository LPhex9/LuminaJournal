using LuminaJournal.Models;
using SQLite;

namespace LuminaJournal.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _db = null!;
    private bool _initialised;

    private async Task InitAsync()
    {
        if (_initialised) return;
        var path = Path.Combine(FileSystem.AppDataDirectory, "lumina.db3");
        _db = new SQLiteAsyncConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _db.CreateTableAsync<JournalEntry>();
        _initialised = true;
    }

    // This is the method your ViewModels are looking for
    public async Task<JournalEntry?> GetEntryByDateAsync(string date)
    {
        await InitAsync();
        return await _db.Table<JournalEntry>()
            .Where(e => e.Date == date)
            .OrderByDescending(e => e.Timestamp) // Get the most recent one if multiple exist
            .FirstOrDefaultAsync();
    }

    // Providing this as an alias in case HomeViewModel uses this specific name
    public async Task<JournalEntry?> GetLatestEntryByDateAsync(string date)
        => await GetEntryByDateAsync(date);

    public async Task<List<JournalEntry>> GetAllEntriesAsync()
    {
        await InitAsync();
        return await _db.Table<JournalEntry>()
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> GetRecentEntriesAsync(int limit = 10)
    {
        await InitAsync();
        return await _db.Table<JournalEntry>()
            .OrderByDescending(e => e.Timestamp)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> GetEntriesFromDateAsync(string fromDate)
    {
        await InitAsync();
        var all = await _db.Table<JournalEntry>()
            .OrderBy(e => e.Date)
            .ToListAsync();
        return all.Where(e => string.Compare(e.Date, fromDate, StringComparison.Ordinal) >= 0).ToList();
    }

    public async Task<int> GetTotalCountAsync()
    {
        await InitAsync();
        return await _db.Table<JournalEntry>().CountAsync();
    }

    public async Task<int> SaveEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        if (entry.Id != 0)
            return await _db.UpdateAsync(entry);
        return await _db.InsertAsync(entry);
    }

    public async Task DeleteEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        await _db.DeleteAsync(entry);
    }
}