using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace asme.Application.Interfaces
{
    public interface IPhotoService
    {
        Task<string?> UploadPhotoAsync(IFormFile file);
    }
}