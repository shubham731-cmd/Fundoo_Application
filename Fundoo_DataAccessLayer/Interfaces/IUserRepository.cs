using Fundoo_ModelLayer.Models;

namespace Fundoo_DataAccessLayer.Interfaces
{
    public interface IUserRepository
    {
        bool Register(User user);
        User GetUserByEmail(string email);
    }
}
