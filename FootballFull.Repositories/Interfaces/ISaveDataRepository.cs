using FootballFull.Models;

namespace FootballFull.Repositories.Interfaces
{
    public interface ISaveDataRepository
    {
        void Save(SaveData saveData);
        SaveData Load();
    }
}
