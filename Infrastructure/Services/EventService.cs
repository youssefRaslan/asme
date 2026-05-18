using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using asme.Application.DTOs;
using asme.Application.Interfaces;
using asme.Domain.Entities;
using asme.Domain.Interfaces;

namespace asme.Infrastructure.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;

        public EventService(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<IEnumerable<EventResponseDto>> GetAllEventsAsync()
        {
            var events = await _eventRepository.GetAllAsync();
            return events.Select(MapToResource);
        }

        public async Task<EventResponseDto?> GetEventByIdAsync(int id)
        {
            var ev = await _eventRepository.GetByIdAsync(id);
            if (ev == null)
                return null;
            return MapToResource(ev);
        }

        public async Task<EventResponseDto> CreateEventAsync(CreateEventDto createDto, int adminId)
        {
            var ev = new Event
            {
                EventType = createDto.EventType,
                Title = createDto.Title,
                ShortDescription = createDto.ShortDescription,
                Date = createDto.Date,
                Time = createDto.Time,
                Location = createDto.Location,
                TicketPrice = createDto.TicketPrice,
                ScheduleNotes = createDto.ScheduleNotes,
                Comment = createDto.Comment,
                ImageUrl = createDto.ImageUrl,
                Status = createDto.Status,
                CreatedByAdminId = adminId,
                CreatedAt = DateTime.UtcNow
            };

            if (createDto.Speakers != null)
            {
                ev.Speakers = createDto.Speakers.Select(s => new Speaker
                {
                    Name = s.Name,
                    Title = s.Title,
                    ShortBio = s.ShortBio
                }).ToList();
            }

            if (createDto.Partners != null)
            {
                ev.Partners = createDto.Partners.Select(p => new Partner
                {
                    Name = p.Name,
                    PartnerType = p.PartnerType,
                    IsMainPartner = p.IsMainPartner
                }).ToList();
            }

            if (createDto.Sponsors != null)
            {
                ev.Sponsors = createDto.Sponsors.Select(s => new Sponsor
                {
                    Name = s.Name,
                    SponsorshipTier = s.SponsorshipTier
                }).ToList();
            }

            await _eventRepository.AddAsync(ev);
            return MapToResource(ev);
        }

        public async Task<EventResponseDto?> UpdateEventAsync(int id, CreateEventDto updateDto, int adminId)
        {
            var ev = await _eventRepository.GetByIdAsync(id);
            if (ev == null)
                return null;

            ev.EventType = updateDto.EventType;
            ev.Title = updateDto.Title;
            ev.ShortDescription = updateDto.ShortDescription;
            ev.Date = updateDto.Date;
            ev.Time = updateDto.Time;
            ev.Location = updateDto.Location;
            ev.TicketPrice = updateDto.TicketPrice;
            ev.ScheduleNotes = updateDto.ScheduleNotes;
            ev.Comment = updateDto.Comment;
            ev.ImageUrl = updateDto.ImageUrl;

            // Simple replace of collections for demonstration
            ev.Speakers.Clear();
            if (updateDto.Speakers != null)
                foreach(var s in updateDto.Speakers) ev.Speakers.Add(new Speaker { Name=s.Name, Title=s.Title, ShortBio=s.ShortBio});

            ev.Partners.Clear();
            if (updateDto.Partners != null)
                foreach(var p in updateDto.Partners) ev.Partners.Add(new Partner { Name=p.Name, PartnerType=p.PartnerType, IsMainPartner=p.IsMainPartner});

            ev.Sponsors.Clear();
            if (updateDto.Sponsors != null)
                foreach(var s in updateDto.Sponsors) ev.Sponsors.Add(new Sponsor { Name=s.Name, SponsorshipTier=s.SponsorshipTier});

            await _eventRepository.UpdateAsync(ev);
            return MapToResource(ev);
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var ev = await _eventRepository.GetByIdAsync(id);
            if (ev == null)
                return false;

            await _eventRepository.DeleteAsync(ev);
            return true;
        }

        public async Task<bool> PerformActionAsync(int id, string action)
        {
            var ev = await _eventRepository.GetByIdAsync(id);
            if (ev == null) return false;

            if (action.Equals("publish", StringComparison.OrdinalIgnoreCase))
                ev.Status = EventStatus.Published;
            else if (action.Equals("close", StringComparison.OrdinalIgnoreCase))
                ev.Status = EventStatus.Closed;
            else
                return false;

            await _eventRepository.UpdateAsync(ev);
            return true;
        }

        private EventResponseDto MapToResource(Event ev)
        {
            var dto = new EventResponseDto
            {
                Id = ev.Id,
                EventType = ev.EventType,
                Title = ev.Title,
                ShortDescription = ev.ShortDescription,
                Date = ev.Date,
                Time = ev.Time,
                Location = ev.Location,
                TicketPrice = ev.TicketPrice,
                ScheduleNotes = ev.ScheduleNotes,
                Comment = ev.Comment,
                ImageUrl = ev.ImageUrl,
                Status = ev.Status,
                CreatedAt = ev.CreatedAt,
                CreatedByAdminId = ev.CreatedByAdminId
            };

            if (ev.Speakers != null)
                dto.Speakers = ev.Speakers.Select(s => new CreateSpeakerDto { Name=s.Name, Title=s.Title, ShortBio=s.ShortBio }).ToList();
            if (ev.Partners != null)
                dto.Partners = ev.Partners.Select(p => new CreatePartnerDto { Name=p.Name, PartnerType=p.PartnerType, IsMainPartner=p.IsMainPartner }).ToList();
            if (ev.Sponsors != null)
                dto.Sponsors = ev.Sponsors.Select(s => new CreateSponsorDto { Name=s.Name, SponsorshipTier=s.SponsorshipTier }).ToList();

            return dto;
        }
    }
}