namespace MonsterBattleGame.Domain.Interfaces
{
    // Generic repository som kan användas av alla entiteter
    public interface IGenericRepository<T> where T : class
    {
        // Hämtar alla objekt
        Task<IEnumerable<T>> GetAllAsync();

        // Hämtar ett objekt via ID
        Task<T?> GetByIdAsync(int id);

        // Skapar ett nytt objekt
        Task AddAsync(T entity);

        // Uppdaterar ett objekt
        Task UpdateAsync(T entity);

        // Tar bort ett objekt
        Task DeleteAsync(int id);
    }
}