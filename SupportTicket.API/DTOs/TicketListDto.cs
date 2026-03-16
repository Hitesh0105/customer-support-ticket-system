namespace SupportTicket.API.DTOs
{
    public class TicketListDto
    {
        public int Id { get; set; }

        public string TicketNumber { get; set; }

        public string Subject { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? AssignedTo { get; set; }
    }
}
