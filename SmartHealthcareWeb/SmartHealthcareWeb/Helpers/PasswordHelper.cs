
using System;
using System.Text;

namespace SmartHealthcareWeb.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Password cannot be empty.");
            }

            if (password.Length < 12 ||
                Encoding.UTF8.GetByteCount(password) > 72)
            {
                throw new ArgumentException(
                    "Password must contain at least 12 characters " +
                    "and must not exceed 72 UTF-8 bytes.");
            }

            return BCrypt.Net.BCrypt.HashPassword(
                password,
                workFactor: 12);
        }

        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(
                    password,
                    storedHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
        }
    }
}
