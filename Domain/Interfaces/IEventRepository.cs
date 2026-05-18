using System.Collections.Generic;
using System.Threading.Tasks;
using asme.Domain.Entities;

namespace asme.Domain.Interfaces
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task<Event?> GetByIdAsync(int id);
        Task<Event> AddAsync(Event eventEntity);
        Task UpdateAsync(Event eventEntity);
        Task DeleteAsync(Event eventEntity);
        Task<bool> ExistsAsync(int id);
    }
}