using System.Threading.Tasks;
using asme.Domain.Entities;

namespace asme.Domain.Interfaces
{
    public interface IAdminRepository
    {
        Task<Admin?> GetAdminByEmailAsync(string email);
        Task<Admin?> GetByIdAsync(int id);
        Task AddAsync(Admin admin);
    }
}