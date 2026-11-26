// See https://aka.ms/new-console-template for more information
using FootballFull.ConsoleUI;
using FootballFull.Models;
using FootballFull.Repositories;
using FootballFull.Repositories.Interfaces;
using FootballFull.Services;
using FootballFull.Services.Interfaces;
using FootballFull.Services.UI;
using Microsoft.Extensions.DependencyInjection;
using OlavFramework;

var services = new ServiceCollection();

// 1. Kies savegame / DataRoot
Console.WriteLine("Welke save wil je laden? (bv. Default, Save1, Save2)");
var saveName = Console.ReadLine();

if (string.IsNullOrWhiteSpace(saveName))
    saveName = "Default";

var isNew = Configuration.Initialize(saveName: saveName);

Console.WriteLine($"DataRoot: {Configuration.DataRoot}");

// Services
services.AddSingleton<IStrengthService, StrengthService>();
services.AddSingleton<IClubService, ClubService>();
services.AddSingleton<ISeasonService, SeasonService>();
services.AddSingleton<IFixtureService, FixtureService>();
services.AddSingleton<IMatchdayService, MatchdayService>();
services.AddSingleton<ICompetitionService, CompetitionService>();
services.AddSingleton<IClubPerCompetitionService, ClubPerCompetitionService>();
services.AddSingleton<ICountryService, CountryService>();
services.AddSingleton<IGameService, GameService>();
services.AddSingleton<IGameInitializationService, GameInitializationService>();
services.AddSingleton<ITrainerService, TrainerService>();
services.AddSingleton<IInternationalRankingService, InternationalRankingService>();
services.AddSingleton<ISaveDataService, SaveDataService>();
services.AddSingleton<ICompetitionRulesService, CompetitionRulesService>();
services.AddSingleton<IClubLeagueCompetitionService, ClubLeagueCompetitionService>();
services.AddSingleton<ISeasonFinancialResultService, SeasonFinancialResultService>();
services.AddSingleton<ISeasonEconomyService, SeasonEconomyService>();
services.AddSingleton<IEndOfSeasonService, EndOfSeasonService>();
services.AddSingleton<IEndOfSeasonChoicesService, EndOfSeasonChoicesService>();
services.AddSingleton<ISeasonEventService, SeasonEventService>();
services.AddSingleton<IClubFinancialService, ClubFinancialService>();
services.AddSingleton<IFootballAssociationsService, FootballAssociationService>();
services.AddSingleton<IClubSubsidyService, ClubSubsidyService>();
services.AddSingleton<IHistoryService, HistoryService>();
services.AddSingleton<IPrizeMoneyService, PrizeMoneyService>();
services.AddSingleton<IFeederClubService, FeederClubService>();
services.AddSingleton<IInternationalCompetitionSettingsService, InternationalCompetitionSettingsService>();
services.AddSingleton<IInternationalQualificationPlacesService, InternationalQualificationPlacesService>();
services.AddSingleton<IPlayerCompetitionSettingsService, PlayerCompetitionSettingsService>();
services.AddSingleton<INameService, NameService>();
services.AddSingleton<IGameUI, ConsoleGameUI>();


// Repositories (V2-varianten)
services.AddSingleton<IRepository<Club>>(
    _ => new ClubRepositoryV2(Path.Combine(Configuration.DataRoot, "Clubs.json")));

services.AddSingleton<IRepository<Competition>>(
    _ => new CompetitionRepositoryV2(Path.Combine(Configuration.DataRoot, "Competitions.json")));

services.AddSingleton<IRepository<Country>>(
    _ => new CountryRepositoryV2(Path.Combine(Configuration.DataRoot, "Countries.json")));

services.AddSingleton<IClubPerCompetitionRepository>(
    _ => new ClubPerCompetitionRepositoryV2(Path.Combine(Configuration.DataRoot, "ClubPerCompetition.json")));

services.AddSingleton<IRepository<Trainer>>(
    _ => new TrainerRepository(Path.Combine(Configuration.DataRoot, "Trainers.json")));

services.AddSingleton<IRepository<ClubInternationalRanking>>(
    _ => new ClubInternationalRankingRepository(Path.Combine(Configuration.DataRoot, "ClubInternationalRanking.json")));

services.AddSingleton<ISaveDataRepository>(
    _ => new SaveDataRepository(Path.Combine(Configuration.DataRoot, "SaveData.json")));

services.AddSingleton<IRepository<CompetitionRules>>(
    _ => new CompetitionRulesRepository(Path.Combine(Configuration.DataRoot, "CompetitionRules.json")));

services.AddSingleton<IRepository<ClubLeagueCompetition>>(
    _ => new ClubLeagueCompetitionRepository(Path.Combine(Configuration.DataRoot, "ClubLeagueCompetition.json")));

services.AddSingleton<IRepository<FootballAssociation>>(
    _ => new FootballAssociationRepository(Path.Combine(Configuration.DataRoot, "FootballAssociation.json")));
services.AddSingleton<IRepository<ClubSeasonHistory>>(
    _ => new ClubSeasonHistoryRepository(Path.Combine(Configuration.DataRoot, "ClubSeasonHistory.json")));
services.AddSingleton<IRepository<CompetitionSeasonHistory>>(
    _ => new CompetitionSeasonHistoryRepository(Path.Combine(Configuration.DataRoot, "CompetitionSeasonHistory.json")));
services.AddSingleton<IRepository<InternationalCompetitionSettings>>(
    _ => new InternationalCompetitionSettingsRepository(Path.Combine(Configuration.DataRoot, "InternationalCompetitionSettings.json")));
services.AddSingleton<IRepository<PlayerCompetitionSettings>>(
    _ => new PlayerCompetitionSettingsRepository(Path.Combine(Configuration.DataRoot, "PlayerCompetitionSettings.json")));

services.AddSingleton<IRepository<Name>>(
    _ => new NameRepository());

var provider = services.BuildServiceProvider();

// Alleen nog de game starten
var gameService = provider.GetRequiredService<IGameService>();
gameService.Run(isNew);
