using Firebase.Database;
using Firebase.Database.Query;
using System.Text;
using System.Text.Json;

namespace VolunTap.Resources.ReusableClasses;

public static class UserSessionProfile
{
    public static string FirstName { get; set; } = string.Empty;
    public static string LastName { get; set; } = string.Empty;
    public static DateTime BirthDate { get; set; } = DateTime.MinValue;
    public static string Gender { get; set; } = string.Empty;
    public static string Bio { get; set; } = string.Empty;
    public static byte[] ProfileImage { get; set; } = Array.Empty<byte>();

    private static readonly FirebaseClient _firebase = new("https://voluntap-b5076-default-rtdb.europe-west1.firebasedatabase.app/");

    public static void Reset()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        BirthDate = DateTime.MinValue;
        Gender = string.Empty;
        Bio = string.Empty;
        ProfileImage = Array.Empty<byte>();
    }

    public static async Task LoadProfile(int userId)
    {
        try
        {
            var profile = await _firebase
                .Child("userProfiles")
                .Child(userId.ToString())
                .OnceSingleAsync<UserProfileModel>();

            if (profile != null)
            {
                FirstName = profile.FirstName ?? string.Empty;
                LastName = profile.LastName ?? string.Empty;
                BirthDate = profile.BirthDate != default ? profile.BirthDate : DateTime.MinValue;
                Gender = profile.Gender ?? string.Empty;
                Bio = profile.Bio ?? string.Empty;
                ProfileImage = !string.IsNullOrEmpty(profile.ProfileImage)
                    ? Convert.FromBase64String(profile.ProfileImage)
                    : Array.Empty<byte>();
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Eroare la încărcarea profilului din Firebase: {ex.Message}");
        }
    }
}

public class UserProfileModel
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? Bio { get; set; }
    public string? ProfileImage { get; set; } // stocat ca string base64
}
