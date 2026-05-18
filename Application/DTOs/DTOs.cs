using System;
using System.Collections.Generic;
using asme.Domain.Entities;

namespace asme.Application.DTOs
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Requires "Admin" to be selected
    }

    public class TokenResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }

    public class CreateEventDto
    {
        public EventType EventType { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal TicketPrice { get; set; }
        public string? ScheduleNotes { get; set; }
        public string? Comment { get; set; }
        public string? ImageUrl { get; set; }
        public EventStatus Status { get; set; }

        public List<CreateSpeakerDto>? Speakers { get; set; }
        public List<CreatePartnerDto>? Partners { get; set; }
        public List<CreateSponsorDto>? Sponsors { get; set; }
    }

    public class CreateSpeakerDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string ShortBio { get; set; } = string.Empty;
    }

    public class CreatePartnerDto
    {
        public string Name { get; set; } = string.Empty;
        public string? PartnerType { get; set; }
        public bool IsMainPartner { get; set; }
    }

    public class CreateSponsorDto
    {
        public string Name { get; set; } = string.Empty;
        public string? SponsorshipTier { get; set; }
    }

    public class EventResponseDto : CreateEventDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedByAdminId { get; set; }
    }
}