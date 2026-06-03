using Google.Apis.Auth.OAuth2;

namespace OutDoorMedia.API.Services
{
    public class FirebaseAccessTokenService
    {
        private readonly GoogleCredential _googleCredential;
        private readonly string _logFolder;
        private readonly string _logFile;

        public FirebaseAccessTokenService(IConfiguration configuration, IWebHostEnvironment env)
        {
            try
            {
                _logFolder = Path.Combine(env.WebRootPath, "Logs");
                if (!Directory.Exists(_logFolder))
                    Directory.CreateDirectory(_logFolder);
                _logFile = Path.Combine(_logFolder, "firebase_error_log.txt");

                LogError("=== Starting Firebase Initialization ===");

                // CORRECTED: Read from the right paths
                var projectId = configuration["Firebase:ServiceAccount:project_id"];
                var clientEmail = configuration["Firebase:ServiceAccount:client_email"];
                var privateKey = configuration["Firebase:ServiceAccount:private_key"];

                // 🔥 ADD THIS LINE (IMPORTANT)
                if (string.IsNullOrEmpty(privateKey))
                    throw new Exception("Firebase private_key is missing");

                privateKey = privateKey.Replace("\\n", "\n");

                // Log for debugging
                LogError($"ProjectId: {projectId ?? "NULL"}");
                LogError($"ClientEmail: {clientEmail ?? "NULL"}");
                LogError($"PrivateKey length: {privateKey?.Length ?? 0}");

                // Validate
                if (string.IsNullOrEmpty(projectId))
                    throw new Exception("Firebase project_id is missing");
                if (string.IsNullOrEmpty(clientEmail))
                    throw new Exception("Firebase client_email is missing");
                if (string.IsNullOrEmpty(privateKey))
                    throw new Exception("Firebase private_key is missing");

                // Create the JSON for GoogleCredential
                var json = $@"{{
  ""type"": ""service_account"",
  ""project_id"": ""{projectId}"",
  ""private_key"": ""{privateKey}"",
  ""client_email"": ""{clientEmail}"",
  ""token_uri"": ""https://oauth2.googleapis.com/token""
}}";

                LogError("Creating GoogleCredential...");

                _googleCredential = GoogleCredential
                    .FromJson(json)
                    .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

                if (_googleCredential == null)
                {
                    throw new Exception("GoogleCredential is null after initialization");
                }

                LogError("✓ Firebase credentials initialized successfully!");
            }
            catch (Exception ex)
            {
                LogError("✗ Constructor Error: " + ex.ToString());
                throw;
            }
        }

        public async Task<string> GetTokenAsync()
        {
            try
            {
                if (_googleCredential == null)
                {
                    LogError("ERROR: _googleCredential is null");
                    throw new InvalidOperationException("Firebase credentials not initialized");
                }

                var accessToken = await _googleCredential.UnderlyingCredential
                    .GetAccessTokenForRequestAsync();

                LogError("✓ Access token retrieved successfully");
                return accessToken;
            }
            catch (Exception ex)
            {
                LogError("✗ GetTokenAsync Error: " + ex.ToString());
                throw;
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