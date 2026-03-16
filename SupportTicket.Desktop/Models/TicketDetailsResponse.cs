using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicket.Desktop.Models
{
    public class TicketDetailsResponse
    {
        public Ticket Ticket { get; set; }

        public List<TicketComment> Comments { get; set; }

        public List<TicketStatusHistory> StatusHistory { get; set; }
    }
}
