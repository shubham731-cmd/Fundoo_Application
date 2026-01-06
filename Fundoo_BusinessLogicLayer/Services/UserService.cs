using Fundoo_BusinessLogicLayer.Helpers;
using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Models;

namespace Fundoo_BusinessLogicLayer.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IEmailService _emailService;
        private readonly JwtHelper _jwtHelper;
        public UserService(IUserRepository repo, IEmailService emailService, JwtHelper jwtHelper)
        {
            _repo = repo;
            _emailService = emailService;
            _jwtHelper = jwtHelper;
        }

        public bool Register(User user)
        {
            if (string.IsNullOrEmpty(user.Email))
                return false;

            // Hash password
            user.Password = PasswordHelper.HashPassword(user.Password);

            bool isRegistered = _repo.Register(user);

            if (!isRegistered)
                return false;

            // Send welcome email
            string subject = "Welcome to Fundoo 🎉";

            string body = $@"
        <h2>Welcome to Fundoo Notes!</h2>
        <p>Hi {user.Name},</p>
        <p>Your account has been <b>successfully registered</b>.</p>
        <p>You can now log in and start creating notes.</p>
        <br/>
        <p>Happy Note Taking ✨</p>
        <p><b>Team Fundoo</b></p>";

            _emailService.SendEmail(user.Email, subject, body);

            return true;
        }


        public User Login(string email, string password)
        {
            var user = _repo.GetUserByEmail(email);

            if (user == null)
                return null;

            //  VERIFY hashed password (THIS IS ENOUGH)
            bool isValid = PasswordHelper.VerifyPassword(password, user.Password);

            if (!isValid)
                return null;

            return user;
        }

        public bool ForgotPassword(string email)
        {
            var user = _repo.GetUserByEmail(email);
            if (user == null)
                return false;

            string token = _jwtHelper.GenerateResetToken(user.Id);

            string link = $"https://localhost:5001/reset-password?token={token}";
            string body = $@"
        <h2>Reset Your Password</h2>
        <p>Click the link below to reset your password:</p>
        <a href='{link}'>Reset Password</a>";

            _emailService.SendEmail(user.Email, "Fundoo Reset Password", body);

            return true;
        }

    }
}
