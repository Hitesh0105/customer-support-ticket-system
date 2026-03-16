using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicket.Desktop.Models
{
    public class TicketStatusHistory
    {
        public int Id { get; set; }

        public int TicketId { get; set; }

        public string OldStatus { get; set; }

        public string NewStatus { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
