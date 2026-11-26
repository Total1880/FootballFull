namespace FootballFull.Models
{
    public class InternationalCompetitionSettings
    {
        public Guid CompetitionId { get; set; }
        public int PointsForWin { get; set; }
        public int[] QualificationPlaces { get; set; }
    }
}
