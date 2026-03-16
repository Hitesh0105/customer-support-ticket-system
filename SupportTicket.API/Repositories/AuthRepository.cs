using Microsoft.EntityFrameworkCore;
using SupportTicket.API.Data;
using SupportTicket.API.Models;

namespace SupportTicket.API.Repositories
{
    public class AuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?>Login(string userName,string password)
        {
            return await _context.Users.FirstOrDefaultAsync(x =>
            x.Username == userName && x.Password == password && x.IsActive == true);
        }
    }
}
