using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Writers;
using SupportTicket.API.Data;
using SupportTicket.API.DTOs;
using SupportTicket.API.Models;

namespace SupportTicket.API.Repositories
{
    public class TicketRepository
    {
        private readonly AppDbContext _context;
        public TicketRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Ticket> CreateTicket(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return ticket;
        }

        public string GenerateTicketNumber()
        {
            return "TCK-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        }

        public async Task<List<Ticket>>GetTickets(int userId,string role)
        {
            if (role == "Admin")
            {
                return await _context.Tickets.ToListAsync();
            }
            else
            {
                return await _context.Tickets.Where(x => x.CreatedBy == userId).ToListAsync();
            }
        }

        public async Task<TicketDetailsDto>GetTicketDetails(int ticketId)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(x => x.Id == ticketId);

            var comments = await _context.TicketComments.Where(x => x.TicketId == ticketId).ToListAsync();

            var history = await _context.TicketStatusHistory.Where(x => x.TicketId == ticketId).ToListAsync();

            return new TicketDetailsDto
            {
                Ticket = ticket,
                Comments = comments,
                StatusHistory = history
            };
        }

        public async Task<bool> AssignTicket(int ticketId,int adminId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);

            if (ticket == null)
            {
                return false;
            }

            if (ticket.Status == "Closed")
                throw new Exception("Closed tickets cannot be assigned");

            ticket.AssignedTo = adminId;
            ticket.Status = "InProgress";
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool>UpdateTicketStatus(UpdateTicketStatusDto updateTicket)
        {
            var ticket = await _context.Tickets.FindAsync(updateTicket.TicketId);

            if (ticket == null)
                return false;

            if (ticket.Status == "Closed")
                throw new Exception("Closed tickets cannot be modified");

            var oldStatus = ticket.Status;
            if (!IsValidStatusTransition(oldStatus, updateTicket.Status))
                throw new Exception("Invalid status transition");

            ticket.Status = updateTicket.Status;

            var history = new TicketStatusHistory
            {
                TicketId = updateTicket.TicketId,
                OldStatus = oldStatus,
                NewStatus = updateTicket.Status,
                UpdatedBy = updateTicket.UpdatedBy,
                UpdatedDate = DateTime.Now
            };

            _context.TicketStatusHistory.Add(history);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task AddComment(AddCommentDto addComment)
        {
            var ticket = await _context.Tickets.FindAsync(addComment.TicketId);

            if (ticket == null)
                throw new Exception("Ticket not found");

            if (ticket.Status == "Closed")
                throw new Exception("Cannot comment on closed ticket");

            var comment = new TicketComment
            {
                TicketId = addComment.TicketId,
                Comment = addComment.Comment,
                CommentedBy = addComment.CommentedBy,
                CreatedDate = DateTime.Now
            };
            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();
        }

        //Helper
        private bool IsValidStatusTransition(string oldStatus, string newStatus)
        {
            if (oldStatus == "Open" && newStatus == "InProgress")
                return true;

            if (oldStatus == "InProgress" && newStatus == "Closed")
                return true;

            if (oldStatus == newStatus)
                return true;

            return false;
        }
    }
}
