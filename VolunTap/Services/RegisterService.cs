using System.Text.RegularExpressions;
using Firebase.Database;
using Firebase.Database.Query;
using VolunTap.Resources.ReusableClasses;

namespace VolunTap.Services
{
    public class RegisterService
    {
        private readonly FirebaseClient _firebase = new("https://voluntap-b5076-default-rtdb.europe-west1.firebasedatabase.app/");

        public bool ValidateUsername(string? username) => !string.IsNullOrWhiteSpace(username) && username.Length >= 5;

        public bool ValidatePassword(string? password) =>
            !string.IsNullOrWhiteSpace(password) &&
            password.Length >= 8 &&
            Regex.IsMatch(password, @"[A-Z]") &&
            Regex.IsMatch(password, @"[a-z]") &&
            Regex.IsMatch(password, @"\d") &&
            Regex.IsMatch(password, @"[\W_]");

        public bool ValidateEmail(string? email) =>
            !string.IsNullOrWhiteSpace(email) &&
            Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public async Task<bool> IsUsernameOrEmailTaken(string username, string email)
        {
            var users = await _firebase.Child("users").OnceAsync<UserModel>();

            return users.Any(u =>
                u.Object.Username.Equals(username, StringComparison.OrdinalIgnoreCase) ||
                u.Object.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public async Task RegisterUser(string username, string password, string email, string verificationCode)
        {
            string hashedPassword = HashHelper.HashPasswordMD5(password);

            var random = new Random();
            int userId;
            bool exists;

            do
            {
                userId = random.Next(100000, 999999);
                var allUsers = await _firebase.Child("users").OnceAsync<UserModel>();
                exists = allUsers.Any(u => u.Object.UserId == userId);
            }
            while (exists); // continua pana se genereaza un cod unic

            // Creem userul
            var newUser = new UserModel
            {
                UserId = userId,
                Username = username,
                Email = email,
                PasswordHash = hashedPassword,
                IsActive = false,
                Role = "user",
                CreatedAt = DateTime.Now.ToString("dd-MMM-yy hh.mm.ss.fff tt")
            };

            await _firebase
                .Child("users")
                .Child(userId.ToString())
                .PutAsync(newUser);

            // OTP
            var otpEntry = new OtpEntry
            {
                Email = email,
                Code = verificationCode,
                GeneratedAt = DateTime.UtcNow.ToString("o")
            };

            await _firebase.Child("usersOtp")
                .Child(email.Replace(".", "_"))
                .PutAsync(otpEntry);
        }



    }

    public class OtpEntry
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string GeneratedAt { get; set; } = string.Empty;
    }
}
