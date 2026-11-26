using FootballFull.Models;

namespace FootballFull.Services.Interfaces
{
    public interface INameService
    {
        public string GetRandomFirstName(Guid CountryId);
        public string GetRandomLastName(Guid CountryId);
        public void CreateListOfNames(IList<Name> names);
    }
}
