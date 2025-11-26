using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Models
{
    public class TicketData
    {
        [Key]
        public required int IssueId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Status { get; set; } = "Open";
        public required DateTime DateCreated { get; set; } = DateTime.Now;
    }
}
