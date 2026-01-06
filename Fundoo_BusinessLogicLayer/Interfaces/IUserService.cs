using Fundoo_ModelLayer.Models;

namespace Fundoo_BusinessLogicLayer.Interfaces
{
    public interface IUserService
    {
        bool Register(User user);
        User Login(string email, string password);

        bool ForgotPassword(string email);
    }
}
