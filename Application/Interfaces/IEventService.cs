using System.Collections.Generic;
using System.Threading.Tasks;
using asme.Application.DTOs;

namespace asme.Application.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<EventResponseDto>> GetAllEventsAsync();
        Task<EventResponseDto?> GetEventByIdAsync(int id);
        Task<EventResponseDto> CreateEventAsync(CreateEventDto createDto, int adminId);
        Task<EventResponseDto?> UpdateEventAsync(int id, CreateEventDto updateDto, int adminId);
        Task<bool> DeleteEventAsync(int id);
        Task<bool> PerformActionAsync(int id, string action); // Publish/Close
    }
}