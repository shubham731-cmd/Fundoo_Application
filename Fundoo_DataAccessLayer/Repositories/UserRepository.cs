using Fundoo_DataAccessLayer.Fundoo_DBContext;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Models;

namespace Fundoo_DataAccessLayer.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool Register(User user)
        {
            user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;
            _context.FundooUsers.Add(user);
            _context.SaveChanges();
            return true;
        }

        public User GetUserByEmail(string email)
        {
            return _context.FundooUsers.FirstOrDefault(u => u.Email == email);
        }
    }
}
