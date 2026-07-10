namespace WheelGame.Core
{
    /// <summary>Persistence boundary; keeps PlayerPrefs (or any backend) out of game logic.</summary>
    public interface ISaveService
    {
        long LoadGold(long fallback);
        void SaveGold(long amount);
    }
}
