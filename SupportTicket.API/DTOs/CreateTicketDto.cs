using System.ComponentModel.DataAnnotations;

namespace SupportTicket.API.DTOs
{
    public class CreateTicketDto
    {
        [Required(ErrorMessage = "Subject is required")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        public string Priority { get; set; }

        public int CreatedBy { get; set; }
    }
}
