namespace SupportTicket.API.Models
{
    public class TicketComment
    {
        public int Id { get; set; }

        public int TicketId { get; set; }

        public string Comment { get; set; }

        public int CommentedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
