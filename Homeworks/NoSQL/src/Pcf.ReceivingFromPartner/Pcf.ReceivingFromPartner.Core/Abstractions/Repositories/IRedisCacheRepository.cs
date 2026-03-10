using System.Threading.Tasks;

namespace Pcf.ReceivingFromPartner.Core.Abstractions.Repositories
{
    public interface IRedisCacheRepository
    {
        Task SetAllAsync<T>(T value, int minutes = 10);
        Task<T?> GetAllAsync<T>();
        Task RemoveAsync();
    }
}
