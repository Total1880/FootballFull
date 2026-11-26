namespace FootballFull.Models
{
    public class ClubInternationalRankingRow
    {
        public IList<ClubInternationalRankingRowYearDetail> YearDetails { get; set; } = new List<ClubInternationalRankingRowYearDetail>();
    }
}
