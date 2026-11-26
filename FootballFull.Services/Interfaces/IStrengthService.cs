namespace FootballFull.Services.Interfaces
{
    public interface IStrengthService
    {
        void RecalculateClubStrengths();
        void RecalculateCompetitionStrengths(int year);
    }
}
