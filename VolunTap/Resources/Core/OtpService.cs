using Firebase.Database;
using Firebase.Database.Query;
using System.Threading.Tasks;
using VolunTap.Services;

namespace VolunTap.Resources.ReusableClasses
{
    public class OtpService
    {
        private readonly FirebaseClient _firebase = new("https://voluntap-b5076-default-rtdb.europe-west1.firebasedatabase.app/");

        public async Task<bool> IsOtpValid(string email, string code)
        {
            var key = email.Replace(".", "_");

            var otp = await _firebase
                .Child("usersOtp")
                .Child(key)
                .OnceSingleAsync<OtpEntry>();

            if (otp == null || otp.Code != code)
                return false;

            var generatedAt = DateTime.Parse(otp.GeneratedAt);
            return (DateTime.UtcNow - generatedAt).TotalMinutes <= 15;
        }

        public async Task ActivateUser(string email)
        {
            string? userKey = await GetUserKeyByEmail(email);
            if (userKey != null)
            {
                await _firebase
                    .Child("users")
                    .Child(userKey)
                    .Child("IsActive")
                    .PutAsync(true);
            }
        }

        public async Task DeleteOtp(string email)
        {
            var key = email.Replace(".", "_");

            await _firebase
                .Child("usersOtp")
                .Child(key)
                .DeleteAsync();
        }

        private async Task<string?> GetUserKeyByEmail(string email)
        {
            var allUsers = await _firebase.Child("users").OnceAsync<UserModel>();
            return allUsers
                .FirstOrDefault(u => u.Object.Email == email)?
                .Key;
        }

        public async Task<string> ResendVerificationCode(string email)
        {
            string code = ActivationCodeGenerator.Generate();

            var otpEntry = new OtpEntry
            {
                Email = email,
                Code = code,
                GeneratedAt = DateTime.UtcNow.ToString("o")
            };

            await _firebase
                .Child("usersOtp")
                .Child(email.Replace(".", "_"))
                .PutAsync(otpEntry);

            var emailSettings = AppConfig.GetEmailSettings();
            var emailService = new EmailService(
                emailSettings.SmtpServer,
                emailSettings.SmtpPort,
                emailSettings.SenderEmail,
                emailSettings.SenderPassword
            );

            await emailService.SendVerificationEmail(email, code);
            return code;
        }


    }


    public class OtpEntry
    {
        public string Email { get; set; } = "";
        public string Code { get; set; } = "";
        public string GeneratedAt { get; set; } = "";
    }
}
