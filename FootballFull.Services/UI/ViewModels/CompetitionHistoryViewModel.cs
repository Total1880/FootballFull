namespace FootballFull.Services.UI.ViewModels
{
    public class CompetitionHistoryViewModel
    {
        public IReadOnlyList<CompetitionHistoryRowViewModel> Rows { get; init; } = Array.Empty<CompetitionHistoryRowViewModel>();
    }
}
