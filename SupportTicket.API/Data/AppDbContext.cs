using Microsoft.EntityFrameworkCore;
using SupportTicket.API.Models;

namespace SupportTicket.API.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

        public DbSet<User>Users { get; set; }
        public DbSet<Ticket>Tickets  { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<TicketStatusHistory> TicketStatusHistory { get; set; }

    }
}
