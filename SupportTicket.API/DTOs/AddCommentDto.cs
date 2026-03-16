using System.ComponentModel.DataAnnotations;

namespace SupportTicket.API.DTOs
{
    public class AddCommentDto
    {
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Comment is required")]
        public string Comment { get; set; }

        public int CommentedBy { get; set; }
    }
}
