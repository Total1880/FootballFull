namespace OlavFramework
{
    public static class Configuration
    {
        public static Random random = new Random();
        public static int MaxStrength = 20;
        public static int MinStrength = 1;
        public static int MaxReputation = 100;
        public static int StartReputation = 10;
        public static int ReputationBalanceThreshold = 100000;
        public static int InternationalRankingYears = 5;
        public static int DefaultQualificationPlaces = 1;
        public static decimal StartBalance = 100000;
        public static decimal BasicClubRevenue = 10000;
        public static decimal ReputationRevenueMultiplier = 1000;
        public static decimal BasicClubCost = 5000;
        public static decimal BasicCompetitionCost = 15000;
        public static decimal BasicOrganisationCost = 10000;

        public static string DataRoot { get; private set; }
        public static int ClubDevelopmentFeederBonus = 1000;

        public static decimal CostCreateFeederClub = 100000;
        public static decimal YearlyCostFeederClub = 20000;


        public static decimal StartNationalCupCost = 50_000m;
        public static int ReputationForStartNationalCup = 20;

        public static decimal BasicClubSeasonRevenue = 50_000m;
        public static decimal CompetitionRevenueMultiplier = 10_000m;
        public static decimal ClubRevenueMultiplier = 5_000m;
        public static decimal BasicClubSeasonExpenses = 40_000m;
        public static decimal ClubExpenseMultiplier = 12_000m;

        public static decimal ClubDevelopmentProfitShare = 0.50m;
        public static decimal ClubDevelopmentBaseCost = 20_000m;
        public static decimal ClubDevelopmentStrengthCost = 5_000m;
        public static decimal ClubSignificantLossRatio = 0.10m;
        public static decimal ClubCriticalDebtThreshold = 100_000m;
        public static decimal AssociationMaxDebt = 100_000m;
        public static decimal LowerDivisionCost = 100000;
        public static decimal NewClubCost = 10000;

        // Je basisfolder (de standaard data)
        //    private static readonly string BaseDataPath =
        //        @"C:\Users\olavh\source\repos\Total1880\FootballFull\data";

        private static readonly string BaseDataPath =
    @"C:\Users\olavh\source\repos\FootballFull\data";
        public static bool Initialize(string? saveName = null)
        {
            // Bepaal save-path
            if (!string.IsNullOrEmpty(saveName))
            {
                DataRoot = Path.Combine(BaseDataPath, "Saves", saveName);

                // Bestaat de save nog niet? → kopieer alles
                if (!Directory.Exists(DataRoot))
                {
                    Directory.CreateDirectory(DataRoot);
                    CopyBaseDataToSave(DataRoot);
                    return true;
                }
            }
            else
            {
                // Geen save → werk rechtstreeks op de basisdata
                DataRoot = BaseDataPath;
            }
            return false;
        }

        private static void CopyBaseDataToSave(string destRoot)
        {
            // Enkel de JSON-bestanden uit de basisfolder kopiëren
            foreach (var file in Directory.GetFiles(BaseDataPath, "*.json"))
            {
                var destFile = Path.Combine(destRoot, Path.GetFileName(file));
                File.Copy(file, destFile, overwrite: false);
            }
        }

        public static bool PeriodicSave(int year)
        {
            if (string.IsNullOrWhiteSpace(DataRoot))
                return false;

            if (string.IsNullOrWhiteSpace(DataRoot) || !Directory.Exists(DataRoot))
                return false;

            var periodicSaveName = $"{year}";
            var destinationPath = Path.Combine(
                DataRoot + "_" + periodicSaveName
            );

            // Voorkom dat de huidige save zichzelf overschrijft
            if (Path.GetFullPath(DataRoot)
                .Equals(Path.GetFullPath(destinationPath),
                    StringComparison.OrdinalIgnoreCase))
                return false;

            // Maak de folder aan indien nodig
            Directory.CreateDirectory(destinationPath);

            // Kopieer alle JSON-bestanden uit de actieve save
            foreach (var file in Directory.GetFiles(DataRoot, "*.json"))
            {
                var destinationFile = Path.Combine(
                    destinationPath,
                    Path.GetFileName(file)
                );

                File.Copy(file, destinationFile, overwrite: true);
            }

            return true;
        }
    }

}
