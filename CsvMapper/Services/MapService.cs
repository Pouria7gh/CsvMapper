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
    public class MapService
    {
        private readonly AppDbContext _db;
        public MapService(AppDbContext db)
        {
            _db = db;
        }

        public List<Map> GetAll()
        {
            _db.Database.EnsureCreated();
            return _db.Maps.OrderByDescending(x => x.Id).ToList();
        }

        public string GetMapNameById(int id)
        {
            _db.Database.EnsureCreated();
            return _db.Maps.Where(x => x.Id == id)
                            .Select(x => x.Name)
                            .FirstOrDefault();
        }

        public void DeleteMap(int id)
        {
            _db.Database.EnsureCreated();
            var map = _db.Maps.FirstOrDefault(m => m.Id == id);
            
            if (map == null)
                return;
            
            _db.Maps.Remove(map);
            _db.SaveChanges();
            
        }

        public void InsertMap(Map map)
        {
            if (map == null)
                return;
            _db.Database.EnsureCreated();

            _db.Maps.Add(map);
            _db.SaveChanges();
        }

        public void UpdateMap(Map updatedMap)
        {
            if (updatedMap == null)
                return;
            _db.Database.EnsureCreated();

            var currentMap = _db.Maps.Include(x => x.Fields)
                            .FirstOrDefault(m => m.Id == updatedMap.Id);

            // update name
            currentMap.Name = updatedMap.Name;

            // update fields
            foreach (var field in currentMap.Fields)
            {
                var updatedField = updatedMap.Fields.FirstOrDefault(x => x.Id == field.Id);
                if (updatedField != null)
                {
                    field.SourceName = updatedField.SourceName;
                    field.DestinationName = updatedField.DestinationName;
                }
            }
            
            // add new fields
            var newFields = updatedMap.Fields.Where(x => x.Id == 0);

            foreach (var field in newFields)
            {
                currentMap.Fields.Add(field);
            }

            // remove deleted fields
            var updatedIds = updatedMap.Fields.Select(f => f.Id).ToList();
            var toRemove = currentMap.Fields.Where(f => !updatedIds.Contains(f.Id)).ToList();
            foreach (var field in toRemove)
            {
                _db.Remove(field);
            }

            _db.SaveChanges();
        }

        public List<Field> GetAllFieldValues(int mapId)
        {
            var map = _db.Maps
                        .Include(m => m.Fields)
                        .FirstOrDefault(m => m.Id == mapId);

            if (map == null)
                return new List<Field>();

            return map.Fields.ToList();
        }

        public void DeleteFieldById(int fieldId)
        {
            _db.Database.EnsureCreated();

            var field = _db.Fields.FirstOrDefault(x => x.Id == fieldId);
            if (field == null)
                return;

            _db.Fields.Remove(field);
            _db.SaveChanges();
        }

        public List<(string Name, int Id)> GetAllMapNamesAndIds()
        {
            _db.Database.EnsureCreated();
            return _db.Maps.Select(m => new ValueTuple<string, int>(m.Name, m.Id)).ToList();
        }

        public Map GetMapById(int mapId)
        {
            if (mapId == 0)
                return null;
            _db.Database.EnsureCreated();

            return _db.Maps.Include(x => x.Fields).FirstOrDefault(x => x.Id == mapId);
        }
    }
}
