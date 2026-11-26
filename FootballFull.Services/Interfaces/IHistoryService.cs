using FootballFull.Models;

namespace FootballFull.Services.Interfaces
{
    public interface IHistoryService
    {
        void SaveSeasonHistory(
            IList<Fixture> cupFixtures,
            IList<Fixture>? internationalFixtures);
        IList<CompetitionSeasonHistory> GetHistoryForCompetitionId(Guid competitionId);
        IList<ClubSeasonHistory> GetHistoryForClubId(Guid clubId);
    }
}
