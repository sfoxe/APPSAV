using System;

namespace APPSAV.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string? Numero { get; set; }
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateClosed { get; set; }
        public int ClientId { get; set; }
        public string? OrderNumber { get; set; }
        public string? OrderInfo { get; set; }
        public string? Address { get; set; }
    }
}
