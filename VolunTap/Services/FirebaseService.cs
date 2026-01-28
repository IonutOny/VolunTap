using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using VolunTap.Resources.ReusableClasses;

namespace VolunTap.Services
{
    public class FirebaseService
    {
        private readonly FirebaseClient _firebaseClient;

        public FirebaseService()
        {
            _firebaseClient = new FirebaseClient("https://voluntap-b5076-default-rtdb.europe-west1.firebasedatabase.app/");
        }

        public async Task<UserModel?> GetUserByUsernameAndPassword(string username, string plainPassword)
        {
            string hashedPassword = HashHelper.HashPasswordMD5(plainPassword);

            var users = await _firebaseClient
                .Child("users")
                .OnceAsync<UserModel>();

            return users
                .Select(u => u.Object)
                .FirstOrDefault(u =>
                    u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    u.PasswordHash == hashedPassword);
        }
        public async Task<bool> IsEmailRegistered(string email)
        {
            var users = await _firebaseClient.Child("users").OnceAsync<UserModel>();
            return users.Any(u => u.Object.Email == email);
        }

        public async Task SaveRecoveryCodeAsync(string email, string code)
        {
            var otp = new OtpEntry
            {
                Email = email,
                Code = code,
                GeneratedAt = DateTime.UtcNow.ToString("o")
            };

            await _firebaseClient
                .Child("usersOtp")
                .Child(email.Replace(".", "_"))
                .PutAsync(otp);
        }

        public async Task<bool> IsValidRecoveryCode(string email, string code)
        {
            var otp = await _firebaseClient
                .Child("usersOtp")
                .Child(email.Replace(".", "_"))
                .OnceSingleAsync<OtpEntry>();

            if (otp == null || otp.Code != code) return false;

            var genTime = DateTime.Parse(otp.GeneratedAt);
            return DateTime.UtcNow - genTime < TimeSpan.FromMinutes(15);
        }

        public async Task<bool> ResetPasswordAsync(string email, string newPassword)
        {
            string hashed = HashHelper.HashPasswordMD5(newPassword);
            var users = await _firebaseClient.Child("users").OnceAsync<UserModel>();

            var userToUpdate = users.FirstOrDefault(u => u.Object.Email == email);
            if (userToUpdate == null) return false;

            userToUpdate.Object.PasswordHash = hashed;

            await _firebaseClient
                .Child("users")
                .Child(userToUpdate.Key)
                .PutAsync(userToUpdate.Object);

            // Cleanup cod
            await _firebaseClient.Child("usersOtp").Child(email.Replace(".", "_")).DeleteAsync();

            return true;
        }
        public async Task SaveUserProfileToFirebase(int userId, string firstName, string lastName, DateTime birthDate, string gender, string bio, byte[] profileImageBytes)
        {
            string base64Image = Convert.ToBase64String(profileImageBytes);

            var profile = new UserProfileModel
            {
                FirstName = firstName,
                LastName = lastName,
                BirthDate = birthDate,
                Gender = gender,
                Bio = bio,
                ProfileImage = base64Image
            };

            await _firebaseClient
                .Child("userProfiles")
                .Child(userId.ToString())
                .PutAsync(profile);
        }

        public async Task<List<OrganizerRequest>> GetOrganizerRequests()
        {
            var requests = await _firebaseClient
                .Child("organizerRequests")
                .OnceAsync<OrganizerRequest>();

            return requests.Select(r => r.Object).ToList();
        }

        public async Task UpdateOrganizerRequestStatus(OrganizerRequest request, bool isAccepted)
        {
            var requestRef = _firebaseClient.Child("organizerRequests").Child(request.UserId.ToString()); 

            var currentRequest = await requestRef.OnceSingleAsync<OrganizerRequest>();

            if (currentRequest != null)
            {
                // cerere acceptata
                if (isAccepted)
                {
                    currentRequest.Status = "accepted";

                    var userRef = _firebaseClient.Child("users").Child(request.UserId.ToString()); 
                    var user = await userRef.OnceSingleAsync<UserModel>();
                    if (user != null)
                    {
                        if (user.Role == "user")
                        {
                            user.Role = "organizer"; // schimbam rolul utilizatorului
                        }
                        else if (user.Role == "organizer")
                        {
                            user.Role = "user"; // schimbam rolul utilizatorului
                        }

                        await userRef.PutAsync(user); 
                    }
                }
                else
                {
                    currentRequest.Status = "rejected";
                }

                // Salvam cererea cu statusul actualizat
                await requestRef.PutAsync(currentRequest);

                await _firebaseClient.Child("organizerRequests").Child(request.UserId.ToString()).DeleteAsync();
            }
        }


        public async Task ApplyForOrganizer(int userId)
        {
            var user = await _firebaseClient
                .Child("users")
                .Child(userId.ToString())
                .OnceSingleAsync<UserModel>();

            if (user != null)
            {
                var request = new OrganizerRequest
                {
                    UserId = userId,  
                    Username = user.Username,
                    Role = "organizer",
                    Status = "pending",
                    AppliedAt = DateTime.UtcNow.ToString("o")
                };

                await _firebaseClient
                    .Child("organizerRequests")
                    .Child(userId.ToString()) 
                    .PutAsync(request);
            }
        }


        public async Task CancelOrganizerStatus(int userId)
        {
            var user = await _firebaseClient
                .Child("users")
                .Child(userId.ToString())
                .OnceSingleAsync<UserModel>();

            if (user != null)
            {
                var request = new OrganizerRequest
                {
                    UserId = userId,
                    Username = user.Username,
                    Role = "user",
                    Status = "pending",
                    AppliedAt = DateTime.UtcNow.ToString("o")
                };

                await _firebaseClient
                    .Child("organizerRequests")
                    .Child(userId.ToString())
                    .PutAsync(request);
            }
        }

        public async Task<bool> CreateEvent(string title, string description, string location, DateTime date, TimeSpan time, int memberLimit, byte[] eventImageBytes, int eventId, string creatorUsername)
        {
            var newEvent = new EventModel
            {
                Title = title,
                Description = description,
                Location = location,
                Date = date,
                Time = time,
                MemberLimit = memberLimit,
                EventImage = eventImageBytes, // Salvam imaginea în format base64
                Status = "Active", // Setam statusul evenimentului
                EventId = eventId.ToString(), // Salvam ID-ul generat aleatoriu
                CreatorUsername = creatorUsername
            };

            try
            {
                await _firebaseClient
                    .Child("events")  
                    .Child(eventId.ToString())  
                    .PutAsync(newEvent);  

                await _firebaseClient
                        .Child("eventPreviews")
                        .Child(eventId.ToString())
                        .PutAsync(new EventPreviewModel
                        {
                            Title = title,
                            Location = location,
                            Date = date,
                            Time = time,
                            Status = "Active",
                            EventId = eventId.ToString(),
                            CreatorUsername = creatorUsername
                        });

                return true;  // Evenimentul a fost salvat cu succes
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Eroare la salvarea evenimentului: " + ex.Message);
                return false;
            }
        }

        public async Task UpdateEventAsync(EventModel updatedEvent)
        {
            var dataToSave = new
            {
                updatedEvent.EventId,
                updatedEvent.Title,
                updatedEvent.Description,
                updatedEvent.Location,
                updatedEvent.Date,
                updatedEvent.Time,
                updatedEvent.MemberLimit,
                updatedEvent.Status,
                updatedEvent.CreatorUsername,
                EventImage = Convert.ToBase64String(updatedEvent.EventImage)
            };

            await _firebaseClient
                .Child("events")
                .Child(updatedEvent.EventId)
                .PutAsync(dataToSave);

            var preview = new EventPreviewModel
            {
                EventId = updatedEvent.EventId,
                Title = updatedEvent.Title,
                Location = updatedEvent.Location,
                Date = updatedEvent.Date,
                Time = updatedEvent.Time,
                Status = updatedEvent.Status,
                CreatorUsername = updatedEvent.CreatorUsername
            };

            await _firebaseClient
                .Child("eventPreviews")
                .Child(updatedEvent.EventId)
                .PutAsync(preview);
        }



        public async Task SetEventAsInactive(string eventId)
        {
            var patchStatus = new { Status = "Inactive" };

            var task1 = _firebaseClient
                .Child("events")
                .Child(eventId)
                .PatchAsync(patchStatus);

            var task2 = _firebaseClient
                .Child("eventPreviews")
                .Child(eventId)
                .PatchAsync(patchStatus);

            await Task.WhenAll(task1, task2);
        }



        public async Task<List<EventModel>> GetEvents()
        {
            try
            {
                var events = await _firebaseClient
                    .Child("events")
                    .OnceAsync<EventModel>();
                foreach (var ev in events)
                {
                    ev.Object.EventImage = Array.Empty<byte>();
                }
                return events.Select(e => e.Object).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Eroare la obținerea evenimentelor: " + ex.Message);
                return new List<EventModel>();
            }
        }

        public async Task<List<EventPreviewModel>> GetEventsPreview()
        {
            var sw = Stopwatch.StartNew();
            var previews = await _firebaseClient
                .Child("eventPreviews")
                .OnceAsync<EventPreviewModel>();
            sw.Stop();
            Console.WriteLine($"[DEBUG] Firebase Preview Load: {sw.ElapsedMilliseconds} ms");

            return previews.Select(p => p.Object).ToList();
        }



        public async Task AddUserToEvent(string eventId, int userId, string username)
        {
            var participant = new
            {
                UserId = userId,
                Username = username
            };

            await _firebaseClient
                .Child("eventParticipants")
                .Child(eventId) // foloseste eventId ca un identificator
                .Child(userId.ToString()) // salveaza userId-ul
                .PutAsync(participant);
        }

        public async Task RemoveUserFromEvent(string eventId, int userId)
        {
            await _firebaseClient
                .Child("eventParticipants")
                .Child(eventId)
                .Child(userId.ToString())
                .DeleteAsync();
        }

        public async Task<bool> IsUserParticipating(string eventId, int userId)
        {
            var participant = await _firebaseClient
                .Child("eventParticipants")
                .Child(eventId)
                .Child(userId.ToString())
                .OnceSingleAsync<object>();

            return participant != null;
        }

        public async Task<int> GetParticipantCountAsync(string eventId)
        {
            var participants = await _firebaseClient
                .Child("eventParticipants")
                .Child(eventId)
                .OnceAsync<object>();

            return participants.Count;
        }


        public async Task<EventModel?> GetEventById(string eventId)
        {
            try
            {
                var result = await _firebaseClient
                    .Child("events")
                    .Child(eventId)
                    .OnceSingleAsync<EventModel>();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetEventById: {ex.Message}");
                return null;
            }
        }

        public static Dictionary<string, List<string>> ParticipationCache = new();

        public async Task LoadParticipationData(int userId)
        {
            var snapshot = await _firebaseClient
                .Child("eventParticipants")
                .OnceAsync<Dictionary<string, object>>();

            ParticipationCache.Clear();

            foreach (var ev in snapshot)
            {
                var participantsDict = ev.Object;
                if (participantsDict != null)
                {
                    var userIds = participantsDict.Keys.ToList();
                    ParticipationCache[ev.Key] = userIds;
                }
            }

            Console.WriteLine($"[DEBUG] ParticipationCache fast-load: {ParticipationCache.Count} eventuri.");
        }







    }

    public class UserModel
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "user";
        public bool IsActive { get; set; }
        public string CreatedAt { get; set; } = "";
        public int UserId { get; set; } 
    }
    public class OrganizerRequest
    {
        public int UserId { get; set; } 
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
        public string Status { get; set; } = ""; // "pending", "accepted", "rejected"
        public string AppliedAt { get; set; } = "";
    }

    public class EventModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public int MemberLimit { get; set; } = 0; // 0 inseamna nelimitat
        public byte[] EventImage { get; set; } = Array.Empty<byte>();
        public string? EventId { get; set; }
        public string Status { get; set; } = "Active"; // Statusul evenimentului (Active/Inactiv)
        public string CreatorUsername { get; set; } = string.Empty;

    }

    public class EventPreviewModel
    {
        public string? EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Status { get; set; } = "Active";
        public string CreatorUsername { get; set; }

    }





}
