using OutDoorMedia.API.Services;
using OutDoorMedia.Model.Entities.NewsPaperModel;
using OutDoorMedia.Repository.Repositories.Interfaces;

public class NotificationService
{
    private readonly FirebaseNotificationService _firebaseService;
    private readonly INewsPaperRepository _repository;

    public NotificationService(
        FirebaseNotificationService firebaseService,
        INewsPaperRepository repository)
    {
        _firebaseService = firebaseService;
        _repository = repository;
    }

    public async Task Process(BulkRoNotificationRequest request)
    {
        try
        {
            Console.WriteLine("🚀 NotificationService.Process START");

            if (request == null)
            {
                Console.WriteLine("❌ Request is NULL");
                return;
            }

            Console.WriteLine($"📋 npCdList: {string.Join(", ", request.npCdList)}");

            // ✅ Real DB call — fetch all users and their device tokens
            var users = _repository.GetUsersByNpList(request.npCdList);

            Console.WriteLine($"👥 Users found: {users?.Count ?? 0}");

            if (users == null || !users.Any())
            {
                Console.WriteLine("❌ No users found for given npCdList");
                return;
            }

            foreach (var user in users)
            {
                Console.WriteLine($"👤 user_id: {user.user_id}");

                if (string.IsNullOrEmpty(user.device_token))
                {
                    Console.WriteLine($"❌ No device token for user {user.user_id}, skipping");
                    continue;
                }

                Console.WriteLine("🚀 Before SendPushAsync");

                var response = await _firebaseService.SendPushAsync(
                    user.device_token,
                    request.body,
                    request.title,
                   // request.roId.ToString(),
                    user.user_id,    // string now
                    
                    //request.type,
                    "RO Released"
                   
                );

                Console.WriteLine("🚀 After SendPushAsync");
                Console.WriteLine($"FCM Response for user {user.user_id}: {response}");
            }

            Console.WriteLine("✅ NotificationService.Process COMPLETED");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ ERROR in NotificationService: " + ex.ToString());
        }
    }
}