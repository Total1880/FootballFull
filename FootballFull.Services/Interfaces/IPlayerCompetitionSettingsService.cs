using FootballFull.Models;

namespace FootballFull.Services.Interfaces
{
    public interface IPlayerCompetitionSettingsService
    {
        public bool AddSetting(PlayerCompetitionSettings playerCompetitionSettings);
        public bool UpdateSetting(PlayerCompetitionSettings playerCompetitionSettings);
        public PlayerCompetitionSettings GetSettings();
    }
}
