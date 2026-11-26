using FootballFull.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballFull.Services.Interfaces
{
    public interface INameService
    {
        public string GetRandomFirstName(Guid CountryId);
        public string GetRandomLastName(Guid CountryId);
        public void CreateListOfNames(IList<Name> names);
    }
}
