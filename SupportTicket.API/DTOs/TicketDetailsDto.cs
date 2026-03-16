using SupportTicket.API.Models;

namespace SupportTicket.API.DTOs
{
    public class TicketDetailsDto
    {
        public Ticket Ticket { get; set; }

        public List<TicketComment> Comments { get; set; }

        public List<TicketStatusHistory> StatusHistory { get; set; }
    }
}
