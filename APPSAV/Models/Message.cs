using System;

namespace APPSAV.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int AuthorId { get; set; }
        public string? Content { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
