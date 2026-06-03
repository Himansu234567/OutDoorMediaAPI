using OutDoorMedia.Model.Entities.NewsPaperModel;

namespace OutDoorMedia.API.Service
{
    public class JobRunner
    {
        private readonly NotificationService _notificationService;

        public JobRunner(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task ProcessRo(List<string> npCdList, string title, string body)
        {
            try
            {
                Console.WriteLine("🔥 ProcessRo STARTED");

                var request = new BulkRoNotificationRequest
                {
                    //roId = roId,
                    npCdList = npCdList,
                    title = title,
                    body = body
                    //type = type
                };

                //Console.WriteLine($"RO ID: {request.roId}");
                Console.WriteLine($"Title: {request.title}");

                await _notificationService.Process(request);

                Console.WriteLine("✅ ProcessRo COMPLETED");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR in ProcessRo: " + ex.ToString());
            }
        }
    }
}
