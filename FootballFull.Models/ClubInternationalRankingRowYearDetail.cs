namespace FootballFull.Models
{
    public class ClubInternationalRankingRowYearDetail
    {
        public Guid ClubId { get; set; }
        public Guid CountryId { get; set; }
        public int Points { get; set; }
        public int Year { get; set; }
    }
}
