using Dapper;
using OutDoorMedia.Model.Entities.LoginModel;
//using OutDoorMedia.Model.Responses;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Factory;
using OutDoorMedia.Repository.Repositories.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using OutDoorMedia.Model.Entities.LoginModel;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Repositories.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Repository
{
    public class LoginRepository : OutDoorMediaRepositoryBase, ILoginRepository
    {
        public LoginRepository(IOutDoorMediaDBConnectionFactory OutDoorMediaDBConnectionFactory) : base(OutDoorMediaDBConnectionFactory)
        {

        }




        //public async Task<(SamvadLoginResponse User, string MenuHtml)> samvadUsrLogin(SamvadUsrLoginRequest user)
        //{
        //    try
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@puserid", user.userid);
        //        parameters.Add("@pusrpwd", user.usrpassword);
        //        parameters.Add("@loginusertypeid", user.usertypeid);
        //        parameters.Add("@loginusertypecode", user.usertypecode);

        //        using var db = Connection;

        //        using var multi = await db.QueryMultipleAsync(
        //            "CgSamvadlogin",
        //            parameters,
        //            commandType: CommandType.StoredProcedure
        //        );

        //        // Read first result set: user info
        //        var userInfo = await multi.ReadFirstOrDefaultAsync<SamvadLoginResponse>();

        //        // Read second result set: menu HTML
        //        var menuResult = await multi.ReadFirstOrDefaultAsync<dynamic>();
        //        string menuHtml = menuResult?.MenuHtml
        //            ?? "<ul class=\"menu\"><li>No menu available</li></ul>";

        //        return (userInfo, menuHtml);
        //    }
        //    catch (Exception ex)
        //    {
        //        //WriteConnectionStringError(ex, nameof(samvadUsrLogin), "Repository/LoginRepository", _connectionString);
        //        throw;
        //    }
        //}
        public async Task<SamvadLoginResponse> samvadUsrLogin(SamvadUsrLoginRequest user)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@puserid", user.userid);
                parameters.Add("@pusrpwd", user.usrpassword);
                parameters.Add("@loginusertypeid", user.usertypeid);
                parameters.Add("@loginusertypecode", user.usertypecode);



                using var db = Connection;

                return await db.QueryFirstOrDefaultAsync<SamvadLoginResponse>(
                    "CgSamvadlogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                //WriteConnectionStringError(
                //    ex,
                //    nameof(usrLogin),
                //    "Repository/LoginRepository",
                //    _connectionString
                //);

                throw; // rethrow for controller to handle
            }
        }

        public async Task<SamvadLoginResponse> NPUsrLogin(NPUsrLoginRequest user)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@puserid", user.userid);
                parameters.Add("@pusrpwd", user.usrpassword);
                parameters.Add("@device_token", user.device_token);
                



                using var db = Connection;

                return await db.QueryFirstOrDefaultAsync<SamvadLoginResponse>(
                    "NPlogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                //WriteConnectionStringError(
                //    ex,
                //    nameof(usrLogin),
                //    "Repository/LoginRepository",
                //    _connectionString
                //);

                throw; // rethrow for controller to handle
            }
        }

        public async Task<string> GetUserMenuHtmlAsync(string userId, string userTypeCd)
        {
            try
            {
                //using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                //var menuParams = new
                //{
                //    user_id = userId,
                //    user_type_cd = userTypeCd
                //};
                //using var db = Connection;
                //var menuResult = await db.QueryFirstOrDefaultAsync<dynamic>(
                //    "sp_GetUserMenuLinksNew",
                //    menuParams,
                //    commandType: CommandType.StoredProcedure);

                //return menuResult?.MenuHtml
                //    ?? "<ul class=\"menu\"><li>No menu available</li></ul>";

                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@user_type_cd", userTypeCd);



                using var db = Connection;

                return await db.QueryFirstOrDefaultAsync<dynamic>(
                    "CgSamvadlogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            }
            catch (Exception ex)
            {
                // Log error silently - don't fail login if menu fails
                // _logger.LogError(ex, "Failed to fetch menu for user {UserId}", userId);
                return "<ul class=\"menu\"><li>Menu unavailable</li></ul>";
            }
        }


        public async Task<AgencyLoginResponseOnlyLogin> agencyLogin(AgencyLoginRequestonlyLogin user)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@puserid", user.userid);
                parameters.Add("@pusrpwd", user.usrpassword);
                parameters.Add("@loginusertypeid", user.usertypeid);
                parameters.Add("@loginusertypecode", user.usertypecode);



                using var db = Connection;

                return await db.QueryFirstOrDefaultAsync<AgencyLoginResponseOnlyLogin>(
                    "Agencylogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                //WriteConnectionStringError(
                //    ex,
                //    nameof(usrLogin),
                //    "Repository/LoginRepository",
                //    _connectionString
                //);

                throw; // rethrow for controller to handle
            }
        }

        // ================= CONNECTION STRING ERROR LOGGER =================
        //private void WriteConnectionStringError(
        //    Exception ex,
        //    string methodName,
        //    string location,
        //    string connectionString)
        //{
        //    try
        //    {
        //        string logFolder = Path.Combine(_env.ContentRootPath, "Logs");
        //        Directory.CreateDirectory(logFolder);

        //        string filePath = Path.Combine(
        //            logFolder,
        //            $"{DateTime.Now:yyyy-MM-dd}_Connection_ErrorLog.txt"
        //        );

        //        SqlConnectionStringBuilder builder = null;
        //        string parseError = string.Empty;

        //        try
        //        {
        //            builder = new SqlConnectionStringBuilder(connectionString);
        //        }
        //        catch (Exception parseEx)
        //        {
        //            parseError = parseEx.Message;
        //        }

        //        using StreamWriter sw = new StreamWriter(filePath, true);

        //        sw.WriteLine("=========== CONNECTION STRING ERROR ===========");
        //        sw.WriteLine($"Date & Time     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        //        sw.WriteLine($"Location        : {location}");
        //        sw.WriteLine($"Method          : {methodName}");
        //        sw.WriteLine();

        //        if (builder != null)
        //        {
        //            sw.WriteLine($"Server          : {builder.DataSource}");
        //            sw.WriteLine($"Database        : {builder.InitialCatalog}");
        //            sw.WriteLine($"User Id         : {builder.UserID}");
        //            sw.WriteLine($"Auth Type       : {(builder.IntegratedSecurity ? "Windows Auth" : "SQL Auth")}");
        //            sw.WriteLine($"Encrypt         : {builder.Encrypt}");
        //            sw.WriteLine($"Trust Cert      : {builder.TrustServerCertificate}");
        //            sw.WriteLine($"Timeout (sec)   : {builder.ConnectTimeout}");
        //        }
        //        else
        //        {
        //            sw.WriteLine("❌ Connection string could not be parsed");
        //            sw.WriteLine($"Parse Error     : {parseError}");
        //            sw.WriteLine($"Raw String     : {connectionString}");
        //        }

        //        sw.WriteLine();
        //        sw.WriteLine($"Error Message   : {ex.Message}");

        //        if (ex is SqlException sqlEx)
        //        {
        //            sw.WriteLine($"SQL Error No    : {sqlEx.Number}");
        //            sw.WriteLine($"SQL State       : {sqlEx.State}");
        //            sw.WriteLine($"SQL Class       : {sqlEx.Class}");
        //        }

        //        sw.WriteLine("Stack Trace:");
        //        sw.WriteLine(ex.StackTrace);
        //        sw.WriteLine("================================================");
        //        sw.WriteLine();
        //    }
        //    catch
        //    {
        //        // Logger must NEVER crash app
        //    }
        //}


        public async Task<AgencyLoginResponse> SaveAgencyLogin(AgencyLoginRequest request)
        {
            try
            {
                DynamicParameters param = new DynamicParameters();

                //param.Add("@p_action", request.PAction);

                if (!request.Id.HasValue || request.Id.Value == 0)
                {
                    param.Add("@p_action", "INS");
                }
                else
                {
                    param.Add("@p_action", "UPD");
                }
                param.Add("@id", request.Id);

                param.Add("@agency_id", request.AgencyId);
                param.Add("@user_name", request.UserName);
                param.Add("@login_user_type_cd", request.LoginUserTypeCd);
                param.Add("@login_user_type_name", request.LoginUserTypeName);
                param.Add("@agency_name", request.AgencyName);
                param.Add("@contact_no", request.ContactNo);
                param.Add("@email_id", request.EmailId);
                param.Add("@fax_no", request.FaxNo);
                param.Add("@address", request.Address);
                param.Add("@district_code", request.DistrictCode);
                param.Add("@std_code", request.StdCode);
                param.Add("@landline_no", request.LandlineNo);
                param.Add("@fcm_token", request.FcmToken);

                param.Add("@entry_by_user_id", request.EntryByUserId);
                param.Add("@entry_by_user_name", request.EntryByUserName);
                param.Add("@ip_address", request.IpAddress);

                var result = await Connection.QueryFirstOrDefaultAsync<AgencyLoginResponse>(
                    "sp_SaveAgencyLogin",
                    param,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                return new AgencyLoginResponse
                {
                    Status = 0,
                    Message = ex.Message
                };
            }
        }

        public async Task<IEnumerable<ALResponse>> GetAgencyLogin(int? id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_action", "GET");
            param.Add("@id", id);

            var result = await Connection.QueryAsync<ALResponse>(
                "sp_SaveAgencyLogin",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<MenuResponse> GetUserMenuAsync(string userId, string userTypeCd)
        {
            
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId, DbType.String);
                parameters.Add("@user_type_cd", userTypeCd, DbType.String);

                var result = await Connection.QueryFirstOrDefaultAsync<MenuResponse>(
                    "sp_GetUserMenuLinksNew",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }


        public async Task<IEnumerable<LoginTypeDto>> GetAllLoginTypeAsync()
        {
            try
            {

                var result = await Connection.QueryAsync<LoginTypeDto>(
                    "GetAllLoginType",
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
