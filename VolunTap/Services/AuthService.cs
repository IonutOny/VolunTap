using Firebase.Database;
using Firebase.Database.Query;
using VolunTap.Resources.ReusableClasses;

namespace VolunTap.Services
{
    public class AuthService
    {
        private readonly FirebaseClient _firebase = new("https://voluntap-b5076-default-rtdb.europe-west1.firebasedatabase.app/");

        public void Logout()
        {
            UserSession.UserID = 0;
            UserSession.Username = string.Empty;
            UserSession.Email = string.Empty;
            UserSession.Password = string.Empty;
            UserSession.Role = string.Empty;

            UserSessionProfile.Reset();

        }

        public async Task<(bool Success, int UserId, string Email, bool IsActive)> LoginAsync(string username, string password)
        {
            string hashedPassword = HashHelper.HashPasswordMD5(password);

            var users = await _firebase.Child("users").OnceAsync<UserModel>();

            var userEntry = users.FirstOrDefault(u =>
                u.Object.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Object.PasswordHash == hashedPassword);

            if (userEntry != null)
            {
                var user = userEntry.Object;
                bool isActive = user.IsActive;

                if (isActive)
                {
                    UserSession.UserID = user.UserId;
                    UserSession.Username = user.Username;
                    UserSession.Email = user.Email;
                    UserSession.Password = password;
                }

                return (true, user.UserId, user.Email, isActive);
            }

            return (false, 0, string.Empty, false);
        }

        public bool IsProfileCompleted()
        {
            return !string.IsNullOrWhiteSpace(UserSessionProfile.FirstName)
                && !string.IsNullOrWhiteSpace(UserSessionProfile.LastName)
                && UserSessionProfile.BirthDate != new DateTime(1950, 1, 1)
                && !string.IsNullOrWhiteSpace(UserSessionProfile.Gender);
        }
    }
}
