namespace FootballFull.Services.Interfaces
{
    public interface IInternationalQualificationPlacesService
    {
        void CalculateQualificationPlaces(int year);
        public int GetQualificationPlacesForCountryAndCompetition(Guid countryId, Guid competitionId);
    }
}
