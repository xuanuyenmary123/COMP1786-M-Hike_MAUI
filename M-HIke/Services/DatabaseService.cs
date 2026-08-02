using M_HIke.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace M_HIke.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private string _dbPath = string.Empty;

        // Constructor
        public DatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "mhike.db");

            _dbPath = dbPath;

            _database = new SQLiteAsyncConnection(_dbPath);

            // Ensure table exists - Task is started without blocking the UI thread
            _ = _database.CreateTableAsync<Hike>();
        }

        // Add
        public async Task<int> AddHikeAsync(Hike hike)
        {
            return await _database.InsertAsync(hike);
        }

        // Get all
        public async Task<List<Hike>> GetAllHikesAsync()
        {
            return await _database.Table<Hike>()
                     .OrderByDescending(x => x.Id)
                     .ToListAsync();
        }

        // Get by Id
        public async Task<Hike> GetHikeByIdAsync(int id)
        {
            return await _database.Table<Hike>()
                                  .Where(h => h.Id == id)
                                  .FirstOrDefaultAsync();
        }

        // Update
        public async Task<int> UpdateHikeAsync(Hike hike)
        {
            return await _database.UpdateAsync(hike);
        }

        // Delete
        public async Task<int> DeleteHikeAsync(Hike hike)
        {
            return await _database.DeleteAsync(hike);
        }

        // Reset the database by deleting all records
        public async Task ResetDatabaseAsync()
        {
            try
            {
                await _database.DeleteAllAsync<Hike>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error resetting database: {ex.Message}");
            }
        }
    }
}
