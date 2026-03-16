namespace SupportTicket.API.DTOs
{
    public class UpdateTicketStatusDto
    {
        public int TicketId { get; set; }

        public string Status { get; set; }

        public int UpdatedBy { get; set; }
    }
}
