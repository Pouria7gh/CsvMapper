using CsvMapper.Data;
using CsvMapper.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvMapper.Services
{
    public class DestinationDbService
    {
        private readonly AppDbContext _db;
        public DestinationDbService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DestinationDb>> GetAllAsync()
        {
            _db.Database.EnsureCreated();
            
            var dbs = await _db.DestinationDbs.OrderByDescending(x => x.Id).ToListAsync();

            if (dbs == null)
                return new List<DestinationDb>();

            return dbs;
        }

        public void InsertDestDb(DestinationDb destDb)
        {
            if (destDb == null)
                return;

            _db.Database.EnsureCreated();
            _db.DestinationDbs.Add(destDb);
            _db.SaveChanges();
        }

        public DestinationDb GetDestDbById(int id)
        {
            if (id == 0)
                return new DestinationDb();

            _db.Database.EnsureCreated();
            var destDb = _db.DestinationDbs.FirstOrDefault(x => x.Id == id);

            if (destDb == null)
                return new DestinationDb();

            return destDb;
        }

        public void UpdateDestDb(DestinationDb newDestDb)
        {
            if (newDestDb == null)
                return;
            _db.Database.EnsureCreated();

            var currentDb = _db.DestinationDbs.FirstOrDefault(x => x.Id ==  newDestDb.Id);
            
            if (currentDb == null)
                return;

            currentDb.Name = newDestDb.Name;
            currentDb.ConnectionString = newDestDb.ConnectionString;

            _db.DestinationDbs.Update(currentDb);

            _db.SaveChanges();
        }

        public void DeleteDestDbById(int id)
        {
            if (id == 0)
                return;
            _db.Database.EnsureCreated();

            var destDb = _db.DestinationDbs.FirstOrDefault(x => x.Id == id);
            if (destDb == null)
                return;

            _db.DestinationDbs.Remove(destDb);

            _db.SaveChanges();
        }
    }
}
