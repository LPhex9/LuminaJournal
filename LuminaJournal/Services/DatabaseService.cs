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
        _db = new SQLiteAsyncConnection(
            path,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _db.CreateTableAsync<JournalEntry>();
        _initialised = true;
    }

    // ── Read ──────────────────────────────────────────────────────────────────

    public async Task<List<JournalEntry>> GetAllEntriesAsync()
    {
        await InitAsync();
        return await _db.Table<JournalEntry>()
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync();
    }

    /// <summary>All entries for a specific date (multiple per day now allowed)</summary>
    public async Task<List<JournalEntry>> GetEntriesByDateAsync(string date)
    {
        await InitAsync();
        return await _db.Table<JournalEntry>()
            .Where(e => e.Date == date)
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync();
    }

    /// <summary>Most recent entry overall (for home card preview)</summary>
    public async Task<JournalEntry?> GetLatestEntryAsync()
    {
        await InitAsync();
        return await _db.Table<JournalEntry>()
            .OrderByDescending(e => e.Timestamp)
            .FirstOrDefaultAsync();
    }

    /// <summary>Most recent entry for today specifically</summary>
    public async Task<JournalEntry?> GetLatestTodayEntryAsync()
    {
        await InitAsync();
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        return await _db.Table<JournalEntry>()
            .Where(e => e.Date == today)
            .OrderByDescending(e => e.Timestamp)
            .FirstOrDefaultAsync();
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
        return all
            .Where(e => string.Compare(e.Date, fromDate, StringComparison.Ordinal) >= 0)
            .ToList();
    }

    public async Task<int> GetTotalCountAsync()
    {
        await InitAsync();
        return await _db.Table<JournalEntry>().CountAsync();
    }

    // ── Write ─────────────────────────────────────────────────────────────────

    /// <summary>Always inserts a new entry — no more one-per-day replacement</summary>
    public async Task<int> SaveEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        if (entry.Id != 0)
            return await _db.UpdateAsync(entry);   // editing existing entry
        return await _db.InsertAsync(entry);        // always new insert
    }

    public async Task DeleteEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        await _db.DeleteAsync(entry);
    }
}
