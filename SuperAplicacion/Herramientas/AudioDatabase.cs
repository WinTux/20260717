using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SuperAplicacion.Herramientas
{
    public class AudioDatabase
    {
        private readonly SQLiteAsyncConnection _db;
        public AudioDatabase(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Models.AudioRecord>().Wait();
        }
        public Task<List<Models.AudioRecord>> GetAllAsync() =>
            _db.Table<Models.AudioRecord>().OrderByDescending(x => x.FechaCreacion).ToListAsync();
        public Task<Models.AudioRecord> GetByIdAsync(int id) =>
            _db.Table<Models.AudioRecord>().Where(x => x.Id == id).FirstOrDefaultAsync();
        public Task<int> InsertAsync(Models.AudioRecord record) =>
            _db.InsertAsync(record);
        public Task<int> UpdateAsync(Models.AudioRecord record) =>
            _db.UpdateAsync(record);
        public Task<int> DeleteAsync(Models.AudioRecord record) => 
            _db.DeleteAsync(record);
    }
}
