using FootballFull.Models;
using FootballFull.Repositories.Interfaces;
using FootballFull.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballFull.Services
{
    public class NameService : INameService
    {
        private readonly IRepository<Name> _nameRepository;
        private IList<Name> _names;

        public NameService(IRepository<Name> nameRepository)
        {
            _nameRepository = nameRepository;
            _names = _nameRepository.Load();
        }

        public void CreateListOfNames(IList<Name> names)
        {
            _nameRepository.Create(names);
            _names = _nameRepository.Load();
        }

        public string GetRandomFirstName(Guid CountryId)
        {
            var names = _names.Where(n => n.CountryId == CountryId && n.TypeName == TypeName.FirstName).ToList();
            return names.Count > 0 ? names[new Random().Next(names.Count)].Value : _names[new Random().Next(names.Count)].Value;
        }

        public string GetRandomLastName(Guid CountryId)
        {
            var names = _names.Where(n => n.CountryId == CountryId && n.TypeName == TypeName.LastName).ToList();
            return names.Count > 0 ? names[new Random().Next(names.Count)].Value : _names[new Random().Next(names.Count)].Value;
        }
    }
}
