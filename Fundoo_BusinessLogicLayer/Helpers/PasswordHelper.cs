using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace Fundoo_BusinessLogicLayer.Helpers
{
    public static class PasswordHelper
    {
        // Hash password
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Verify password
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            if (!storedHash.StartsWith("$2"))
                return false;

            return BCrypt.Net.BCrypt.Verify(enteredPassword, storedHash);
        }
    }
}
