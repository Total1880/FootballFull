using FootballFull.Models;

namespace FootballFull.Services.Interfaces
{
    public interface IInternationalCompetitionSettingsService
    {
        InternationalCompetitionSettings GetSettings(Guid competitionId);
        void SaveSettings(InternationalCompetitionSettings settings);
    }
}
