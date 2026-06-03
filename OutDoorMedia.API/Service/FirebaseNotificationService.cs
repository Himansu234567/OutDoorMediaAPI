using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace OutDoorMedia.API.Services
{
    public class FirebaseNotificationService
    {
        private readonly FirebaseAccessTokenService _tokenService;
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        private readonly string _logFolder;
        private readonly string _logFile;

        public FirebaseNotificationService(
            FirebaseAccessTokenService tokenService,
            IConfiguration config,
            HttpClient httpClient,
            IWebHostEnvironment env)
        {
            _tokenService = tokenService;
            _config = config;
            _httpClient = httpClient;

            var basePath = _config["UploadImagePathUrl"];

            if (string.IsNullOrWhiteSpace(basePath))
            {
                throw new Exception("UploadImagePathUrl is missing in appsettings.json");
            }

            _logFolder = Path.Combine(basePath, "FirebaseErrorLogs");

            //_logFolder = Path.Combine(_config["UploadImagePathUrl"], "FirebaseErrorLogs");
            if (!Directory.Exists(_logFolder))
                Directory.CreateDirectory(_logFolder);
            _logFile = Path.Combine(_logFolder, "firebase_notify_error_log.txt");
        }

        // FIXED: Changed parameter order - body first, title second
        public async Task<string> SendPushAsync(string deviceToken, string body, string title,string userid,string type)
        {
            try
            {
                LogError("=== Starting SendPushAsync ===");
                LogError($"Device Token: {deviceToken?.Substring(0, Math.Min(20, deviceToken?.Length ?? 0))}...");

                var accessToken = await _tokenService.GetTokenAsync();

                //var accessToken = await _tokenService.GetTokenAsync();

                // ADD THESE LINES

                var projectId = _config["Firebase:ServiceAccount:project_id"];
                LogError($"Project ID: {projectId}");

                var url = $"https://fcm.googleapis.com/v1/projects/{projectId}/messages:send";
                LogError($"FINAL URL: {url}");
                Console.WriteLine($"🔑 Access token (first 50 chars): {accessToken?.Substring(0, 50)}");
                Console.WriteLine($"🌐 URL: {url}");
                Console.WriteLine($"📱 Device token length: {deviceToken?.Length}");
                Console.WriteLine($"📱 Device token: {deviceToken}");
                LogError("✓ Got access token");

                // CORRECTED: Read from ServiceAccount section
               

              

                // FIXED: body appears as title, title appears as body
                var payload = new
                {
                    message = new
                    {
                        token = deviceToken,
                        notification = new
                        {
                            title = title,   // Body text shows as notification title
                            body =body     // Title text shows as notification body
                        },
                        data = new
                        {
                            //clip_id = clipId,
                            type=type,
                            user_id=userid
                           
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(payload);
                LogError($"Payload: {json}");
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                var respString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    LogError($"✗ FCM Error {response.StatusCode}: {respString}");
                }
                else
                {
                    LogError($"✓ Push sent successfully: {respString}");
                }

                return respString;
            }
            catch (Exception ex)
            {
                LogError("✗ Exception in SendPushAsync: " + ex.ToString());
                return "ERROR: " + ex.Message;
            }
        }

        private void LogError(string message)
        {
            try
            {
                File.AppendAllText(_logFile, $"{DateTime.Now}: {message}\n");
            }
            catch { }
        }
    }
}