using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace asme.Domain.Entities
{
    public class Admin
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsSuperAdmin { get; set; }
    }

    public enum EventStatus
    {
        Draft,
        Published,
        Closed
    }

    public enum EventType
    {
        Workshop,
        FieldTrip,
        Competition,
        Pantry
    }

    public class Event
    {
        public int Id { get; set; }
        public EventType EventType { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string ShortDescription { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal TicketPrice { get; set; }
        public string? ScheduleNotes { get; set; }
        public string? Comment { get; set; }
        public string? ImageUrl { get; set; }
        public EventStatus Status { get; set; } = EventStatus.Draft;

        public int CreatedByAdminId { get; set; }
        public Admin? CreatedByAdmin { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Speaker> Speakers { get; set; } = new List<Speaker>();
        public ICollection<Partner> Partners { get; set; } = new List<Partner>();
        public ICollection<Sponsor> Sponsors { get; set; } = new List<Sponsor>();
    }

    public class Speaker
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string ShortBio { get; set; } = string.Empty;
    }

    public class Partner
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? PartnerType { get; set; }
        public bool IsMainPartner { get; set; }
    }

    public class Sponsor
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? SponsorshipTier { get; set; }
    }
}