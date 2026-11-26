using FootballFull.Models;
using FootballFull.Services.UI.ViewModels;

namespace FootballFull.Services.UI;

internal static class GameUIMapper
{
    public static List<SelectionOptionViewModel> Options(IEnumerable<Competition> items) =>
        items.Select(x => new SelectionOptionViewModel { Id = x.Id, Name = x.Name }).ToList();
    public static List<SelectionOptionViewModel> Options(IEnumerable<Country> items) =>
        items.Select(x => new SelectionOptionViewModel { Id = x.Id, Name = x.Name }).ToList();
    public static List<SelectionOptionViewModel> Options(IEnumerable<Club> items) =>
        items.Select(x => new SelectionOptionViewModel { Id = x.Id, Name = x.Name }).ToList();
    public static List<FixtureViewModel> Fixtures(IEnumerable<Fixture>? items) =>
        (items ?? Array.Empty<Fixture>()).Select(x => new FixtureViewModel
        {
            HomeTeamName = x.HomeTeam?.Name ?? "TBD",
            AwayTeamName = x.AwayTeam?.Name ?? "TBD",
            HomeScore = x.HomeScore,
            AwayScore = x.AwayScore,
            MatchDay = x.MatchDay
        }).ToList();
    public static SeasonEventViewModel Event(SeasonEvent x) => new()
    {
        Description = x.Description,
        BalanceChange = x.BalanceChange,
        ReputationChange = x.ReputationChange
    };
    public static SeasonFinancialResultViewModel Finances(SeasonFinancialResult x) => new()
    {
        AssociationName = x.FootballAssociation.Name,
        Balance = x.FootballAssociation.Balance,
        Reputation = x.FootballAssociation.Reputation,
        ReputationDescription = x.FootballAssociation.ReputationDescription,
        ClubIncome = x.ClubIncome,
        ReputationIncome = x.ReputationIncome,
        BonusIncome = x.BonusIncome,
        ClubCosts = x.ClubCosts,
        CompetitionCosts = x.CompetitionCosts,
        OrganisationCosts = x.OrganisationCosts,
        ReputationChange = x.ReputationChange,
        NetResult = x.NetResult,
        PrizeMoneyCosts = x.PrizeMoneyCosts,
        SubsidyCosts = x.SubsidyCosts
    };
    public static List<CountryRankingViewModel> Rankings(
        IEnumerable<CountryInternationalCompetitionRanking> items)
    {
        return items
            .SelectMany(ranking => ranking.Rows)
            .OrderByDescending(row => row.Points)
            .Select(row => new CountryRankingViewModel
            {
                CountryName = row.CountryName,
                FiveYearCoefficient = (double)row.Points,

                CoefficientPerYear = row.YearDetails
                    .ToDictionary(
                        detail => detail.Year,
                        detail => (double)detail.Points),

                ClubsParticipatingPerYear = row.YearDetails
                    .ToDictionary(
                        detail => detail.Year,
                        detail => detail.ParticipatingClubs),

                RawPointsPerYear = row.YearDetails
                    .ToDictionary(
                        detail => detail.Year,
                        detail => detail.TotalPoints)
            })
            .ToList();
    }
    public static List<ClubDevelopmentViewModel> ClubDevelopment(IEnumerable<Club> clubs) =>
        clubs.Where(c => c.LastSeasonFinancialResult != null).OrderBy(c => c.Name)
            .Select(c => new ClubDevelopmentViewModel
            {
                ClubName = c.Name,
                NetResult = c.LastSeasonFinancialResult!.NetResult,
                Investment = c.LastSeasonFinancialResult.DevelopmentInvestment,
                Balance = c.Balance,
                DevelopmentBudget = c.DevelopmentBudget,
                SubsidyReceived = c.LastSeasonFinancialResult.SubsidyReceived,
                PrizeMoneyReceived = c.LastSeasonFinancialResult.PrizeMoneyReceived,
                StrengthBefore = c.LastSeasonFinancialResult.StrengthBefore,
                StrengthAfter = c.LastSeasonFinancialResult.StrengthAfter,
                Reason = c.LastSeasonFinancialResult.DevelopmentReason,
                CreateFeederClubCost = c.LastSeasonFinancialResult.CreateFeederClubCost
            }).ToList();
    public static List<NewsMessageViewModel> News(IEnumerable<NewsMessage> items) =>
        items.Select(x => new NewsMessageViewModel { Message = x.Message, Date = x.Date }).ToList();

    public static CompetitionHistoryViewModel CompetitionHistory(IList<CompetitionSeasonHistory> competitionSeasonHistories)
    {
        var vm = new CompetitionHistoryViewModel
        {
            Rows = competitionSeasonHistories.Select(_ => new CompetitionHistoryRowViewModel
            {
                Year = _.Year,
                CompetitionName = _.CompetitionName,
                ChampionClubName = _.ChampionClubName,
                RunnerUpClubName = _.RunnerUpClubName
            }).ToList()
        };

        return vm;
    }

    public static ClubHistoryViewModel ClubHistory(IList<ClubSeasonHistory> clubSeasonHistories)
    {
        var vm = new ClubHistoryViewModel
        {
            ClubHistory = clubSeasonHistories.Select(x => new ClubHistoryRowViewModel
            {
                ClubName = x.ClubName,
                CompetitionName = x.CompetitionName,
                Year = x.Year,
                Position = x.Position,
                Played = x.Played,
                Points = x.Points,
                Won = x.Won,
                Drawn = x.Drawn,
                GoalsAgainst = x.GoalsAgainst,
                GoalsFor = x.GoalsFor,
                Lost = x.Lost,
            }).ToList()
        };

        return vm;
    }

    public static PlayerCompetitionSettingsViewModel PlayerCompetitionSettings(PlayerCompetitionSettings settings, IList<Competition> competitions)
    {
        var vm = new PlayerCompetitionSettingsViewModel();
        vm.AutoAddCompetitionThreshold = settings.AutoAddCompetitionThreshold;
        vm.AutoAddClub = settings.AutoAddClub;
        vm.AutoAddCompetition = settings.AutoAddCompetition;
        vm.AutoAddFeederClub = settings.AutoAddFeederClub;

        foreach (var competition in competitions)
        {
            vm.PrizeMoneyPerCompetition.Add(competition.Name, settings.PrizeMoneyPerCompetition.FirstOrDefault(_ => _.Key == competition.Id).Value);
        }

        return vm;
    }
}
