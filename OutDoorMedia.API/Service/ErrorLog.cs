using System.Data.SqlClient;

namespace OutDoorMedia.API.Helpers
{
    public class ErrorLog
    {
        private readonly IWebHostEnvironment _env;

        public ErrorLog(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void WriteError(Exception ex, string methodName, string actionName)
        {
            try
            {
                // Folder path inside wwwroot/Logs
                string logFolder = Path.Combine(_env.WebRootPath, "Logs");

                // Create folder if not found
                if (!Directory.Exists(logFolder))
                    Directory.CreateDirectory(logFolder);

                // Create daily file name: yyyy-MM-dd_ErrorLog.txt
                string fileName = $"{DateTime.Now:yyyy-MM-dd}_ErrorLog.txt";
                string logFile = Path.Combine(logFolder, fileName);

                using (StreamWriter sw = new StreamWriter(logFile, true))
                {
                    sw.WriteLine("-----------------------------------------------------");
                    sw.WriteLine("Date & Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    sw.WriteLine("Controller/Action: " + actionName);
                    sw.WriteLine("Method: " + methodName);
                    sw.WriteLine("Error Message: " + ex.Message);
                    sw.WriteLine("Stack Trace: " + ex.StackTrace);
                    sw.WriteLine("-----------------------------------------------------");
                    sw.WriteLine();
                }
            }
            catch
            {
                // Never let logging crash the app
            }
        }

    //    public void WriteConnectionStringError(
    //Exception ex,
    //string methodName,
    //string actionName,
    //string connectionString)
    //    {
    //        try
    //        {
    //            string logFolder = Path.Combine(_env.WebRootPath, "Logs");
    //            if (!Directory.Exists(logFolder))
    //                Directory.CreateDirectory(logFolder);

    //            string fileName = $"{DateTime.Now:yyyy-MM-dd}_Connection_ErrorLog.txt";
    //            string logFile = Path.Combine(logFolder, fileName);

    //            // Parse connection string safely
    //            var builder = new SqlConnectionStringBuilder(connectionString);

    //            using (StreamWriter sw = new StreamWriter(logFile, true))
    //            {
    //                sw.WriteLine("=========== CONNECTION STRING ERROR ===========");
    //                sw.WriteLine($"Date & Time     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    //                sw.WriteLine($"Location        : {actionName}");
    //                sw.WriteLine($"Method          : {methodName}");
    //                sw.WriteLine($"Server          : {builder.DataSource}");
    //                sw.WriteLine($"Database        : {builder.InitialCatalog}");
    //                sw.WriteLine($"User Id         : {builder.UserID}");
    //                sw.WriteLine($"Auth Type       : {(builder.IntegratedSecurity ? "Windows Auth" : "SQL Auth")}");
    //                sw.WriteLine($"Encrypt         : {builder.Encrypt}");
    //                sw.WriteLine($"Trust Cert      : {builder.TrustServerCertificate}");
    //                sw.WriteLine($"Timeout (sec)   : {builder.ConnectTimeout}");
    //                sw.WriteLine($"Error Message   : {ex.Message}");

    //                if (ex is SqlException sqlEx)
    //                {
    //                    sw.WriteLine($"SQL Error No    : {sqlEx.Number}");
    //                    sw.WriteLine($"SQL State       : {sqlEx.State}");
    //                    sw.WriteLine($"SQL Class       : {sqlEx.Class}");
    //                }

    //                sw.WriteLine("Stack Trace:");
    //                sw.WriteLine(ex.StackTrace);
    //                sw.WriteLine("================================================");
    //                sw.WriteLine();
    //            }
    //        }
    //        catch
    //        {
    //            // never crash logger
    //        }
    //    }

    }



}
