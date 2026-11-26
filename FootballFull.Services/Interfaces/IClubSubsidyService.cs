using FootballFull.Models;

namespace FootballFull.Services.Interfaces
{
    public interface IClubSubsidyService
    {
        void AddSubsidy(FootballAssociation footballAssociation, decimal amountPerClub, int seasonYear);
        IList<Club> GetEligibleClubs(Guid countryId);
    }
}
