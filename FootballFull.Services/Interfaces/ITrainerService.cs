using FootballFull.Models;

namespace FootballFull.Services.Interfaces
{
    public interface ITrainerService
    {
        IList<Trainer> Load();
        Trainer? GetByClubId(Guid clubId);
        bool CreateTrainers(IList<Trainer> trainers);
        Trainer CreateRandomTrainer(Guid clubId, Guid CountryId);
        void SaveAll(IList<Trainer> trainers);
        Trainer NewTrainer(Guid clubId, IList<Club> clubs, IList<ClubLeagueCompetition> clubLeagueCompetitions, DateTime date, Guid CountryId);
        void ClubsFireTrainer(Guid userClubId, DateTime date, IList<Club> clubs, IList<ClubLeagueCompetition> clubLeagueCompetitions);
        IList<NewsMessage> NewsMessages { get; }
    }
}
