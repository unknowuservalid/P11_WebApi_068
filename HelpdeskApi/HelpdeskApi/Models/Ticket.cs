using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpdeskApi.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [MaxLength(10)]
        public string TicketNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(10)]
        public string Priority { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "timestamp")]
        public DateTime IncidentDate { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "Open";

        [Column(TypeName = "timestamp")]
        public DateTime CreatedAt { get; set; }

        [MaxLength(100)]
        public string? AssignedTo { get; set; }
    }
}