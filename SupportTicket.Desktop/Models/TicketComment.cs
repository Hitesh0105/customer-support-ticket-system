using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicket.Desktop.Models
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
