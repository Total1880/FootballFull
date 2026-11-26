using FootballFull.Models;
using FootballFull.Repositories.Interfaces;
using System.Text.Json;

namespace FootballFull.Repositories
{
    public class NameRepository : IRepository<Name>
    {
        private readonly string _path;
        private readonly JsonSerializerOptions _options;

        public NameRepository(string path = "data/Names.json")
        {
            _path = path;
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public void Add(Name item)
        {
            var items = Load();

            items.Add(item);
            Save(items);
        }

        public IList<Name> Create(IList<Name> itemList, bool full = false)
        {
            if (full)
            {
                Save(itemList);
                return itemList;
            }

            var list = Load();

            foreach (var comp in itemList)
            {
                list.Add(comp);
            }

            Save(list);
            return itemList;
        }

        public void Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public IList<Name> Load()
        {
            if (File.Exists(_path))
            {
                var json = File.ReadAllText(_path);
                var list = JsonSerializer.Deserialize<List<Name>>(json, _options);
                if (list != null)
                    return list;
            }

            return new List<Name>();
        }

        public void Update(Name updateItem)
        {
            throw new NotImplementedException();
        }

        private void Save(IList<Name> items)
        {
            var json = JsonSerializer.Serialize(items, _options);

            var dir = Path.GetDirectoryName(_path);
            if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(_path, json);
        }
    }
}
