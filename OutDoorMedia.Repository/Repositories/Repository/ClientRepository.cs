using Dapper;
using Microsoft.Data.SqlClient;
using OutDoorMedia.Model.Entities.ClientModel;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace OutDoorMedia.Repository.Repositories.Repository
{
    public class ClientRepository : OutDoorMediaRepositoryBase, IClientRepository
    {
        public ClientRepository(IOutDoorMediaDBConnectionFactory OutDoorMediaDBConnectionFactory) : base(OutDoorMediaDBConnectionFactory)
        {

        }

        public async Task<List<NoticeDto>> GetClientNoticesAsync()
        {
            try
            {
                using var db = Connection; // your existing connection property

                var notices = await db.QueryAsync<NoticeDto>(
                    "sp_GetClientNotices",
                    commandType: CommandType.StoredProcedure
                );

                return notices.AsList();
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(
                //     ex,
                //     nameof(GetClientNoticesAsync),
                //     "Repository/LoginRepository",
                //     _connectionString
                // );
                throw; // rethrow → controller will handle
            }
        }
        // Repository/LoginRepository.cs (or MasterRepository.cs)
        public async Task<List<AvakCategoryDto>> GetAvakCategoriesAsync()
        {
            try
            {
                using var db = Connection; // your existing connection property/factory

                var categories = await db.QueryAsync<AvakCategoryDto>(
                    "sp_GetAvakCategories",
                    commandType: CommandType.StoredProcedure
                );

                return categories.AsList();
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(
                //     ex,
                //     nameof(GetAvakCategoriesAsync),
                //     "Repository/LoginRepository",
                //     _connectionString
                // );
                throw; // rethrow for controller to handle
            }
        }

        public async Task<ClientAdvtRequestResponse> ExecuteClientAdvtRequestAsync(
        ClientAdvtRequestDto dto,
        string action)
        {
            try
            {
                var parameters = new DynamicParameters();
               // parameters.Add("@ref_id", dto.RefId ?? "");

                parameters.Add("@financial_year", dto.FinancialYear);
                parameters.Add("@subject", dto.Subject);
                parameters.Add("@client_sno_key", dto.ClientSnoKey);
                parameters.Add("@client_cd", dto.ClientCd);
                parameters.Add("@tender_amt", dto.TenderAmt);
                parameters.Add("@base_dept_code", dto.BaseDeptCode);
                parameters.Add("@office_code", dto.OfficeCode);
                parameters.Add("@office_level_code", dto.OfficeLevelCode);
                parameters.Add("@section_code", dto.SectionCode);
                parameters.Add("@district_code", dto.DistrictCode);
                parameters.Add("@letter_no", dto.LetterNo);
                parameters.Add("@letter_date", dto.LetterDate);
                parameters.Add("@caption_cd", dto.CaptionCd);
                parameters.Add("@schedule_date", dto.ScheduleDate);
                parameters.Add("@remarks", dto.Remarks);
                parameters.Add("@fixed_date", dto.FixedDate);
                parameters.Add("@print_in_national_np", dto.PrintInNationalNp);
                parameters.Add("@print_in_local_np", dto.PrintInLocalNp);
                parameters.Add("@print_in_state_np", dto.PrintInStateNp);
                parameters.Add("@print_in_other_np", dto.PrintInOtherNp);
                parameters.Add("@print_in_other_remark", dto.PrintInOtherRemark);
                parameters.Add("@delete_status", dto.DeleteStatus ?? "N");
                parameters.Add("@forward_status", dto.ForwardStatus);
                parameters.Add("@ref_Category_text", dto.RefCategoryText);
                parameters.Add("@ref_Category_id", dto.RefCategoryId);
                parameters.Add("@ip_address", dto.ip_address);
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@entry_date", dto.EntryDate);
                parameters.Add("@entry_time", dto.EntryTime);
                parameters.Add("@action", action);

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);
                //parameters.Add("@ref_id", dbType: DbType.String, size: 12, direction: ParameterDirection.Output);
                parameters.Add("@ref_id", dto.RefId ?? "", dbType: DbType.String, size: 12, direction: ParameterDirection.InputOutput);
                parameters.Add("@ip_used", dbType: DbType.String, size: 15, direction: ParameterDirection.Output);

                using var conn = Connection;
                await conn.ExecuteAsync(
                    "Sp_Insert_Client_Advt_Request",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");
                string refId = parameters.Get<string>("@ref_id") ?? "";
                string ipUsed = parameters.Get<string>("@ip_used") ?? "";

                return new ClientAdvtRequestResponse
                {
                    Status = status,
                    Message = status == 1 ? $"{action.ToUpper()} successful" : $"{action.ToUpper()} failed",
                    RefId = refId,
                    ip_used=ipUsed
                };
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(ExecuteClientAdvtRequestAsync), "Repository/ClientAdvtRepository", _configuration.GetConnectionString("DefaultConnection"));
                throw;
            }
        }

        public async Task<ClientAdvtRequestResponse> DeleteClientAdvtRequestAsync(
       ClientAdvtRequestDto dto,
       string action)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", dto.RefId, DbType.String, ParameterDirection.InputOutput, size: 12);
                parameters.Add("@financial_year", dto.FinancialYear);
                parameters.Add("@ip_address", dto.ip_address);
                parameters.Add("@ref_Category_id", dto.RefCategoryId);
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@delete_status", dto.DeleteStatus);
                parameters.Add("@action", action);

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@ip_used", dbType: DbType.String, size: 15, direction: ParameterDirection.Output);

                using var conn = Connection;
                await conn.ExecuteAsync(
                    "Sp_Insert_Client_Advt_Request",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");
                string refId = parameters.Get<string>("@ref_id") ?? "";
                string ipUsed = parameters.Get<string>("@ip_used") ?? "";

                return new ClientAdvtRequestResponse
                {
                    Status = status,
                    Message = status == 1 ? $"{action.ToUpper()} successful" : $"{action.ToUpper()} failed",
                    RefId = refId,
                    ip_used = ipUsed
                };
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(ExecuteClientAdvtRequestAsync), "Repository/ClientAdvtRepository", _configuration.GetConnectionString("DefaultConnection"));
                throw;
            }
        }

        // GET ALL — action = 'get'
        public async Task<List<ClientAdvtRequest>> GetClientAdvtRequestsAsync(
            string userId,
            string financialYear,
            string action,
            string ref_id="",
            string category = ""
            )
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@financial_year", financialYear);
                parameters.Add("@ref_id", ref_id);
                parameters.Add("@action", action);
                parameters.Add("@ref_Category_id", category ?? "");
               
                parameters.Add("@ip_used",
                      dbType: DbType.String,
                      size: 50,
                      direction: ParameterDirection.Output);
                //parameters.Add("@ip_used", dbType: DbType.String, direction: ParameterDirection.Output);

                using var conn = Connection;
                var results = await conn.QueryAsync<ClientAdvtRequest>(
                    "Sp_Insert_Client_Advt_Request",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return results.AsList();
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(GetClientAdvtRequestsAsync), "Repository/ClientAdvtRepository", _configuration.GetConnectionString("DefaultConnection"));
                throw;
            }
        }

        // GET BY ID — action = 'get_by_id'
        public async Task<ClientAdvtRequestDto?> GetClientAdvtRequestByIdAsync(
            string refId,
            string userId,
            string financialYear)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", refId);
                parameters.Add("@user_id", userId);
                parameters.Add("@financial_year", financialYear);
                parameters.Add("@action", "get_by_id");
                parameters.Add("@ip_used",
                      dbType: DbType.String,
                      size: 50,
                      direction: ParameterDirection.Output);
                using var conn = Connection;
                return await conn.QueryFirstOrDefaultAsync<ClientAdvtRequestDto>(
                    "Sp_Insert_Client_Advt_Request",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(GetClientAdvtRequestByIdAsync), "Repository/ClientAdvtRepository", _configuration.GetConnectionString("DefaultConnection"));
                throw;
            }
        }

        //public async Task<List<NewsPaperWithRateDto>> GetNewsPaperWithRatesAsync()
        //{
        //    try
        //    {
        //        using var conn = Connection;

        //        // Step 1: Get active newspapers with total count
        //        var newspapers = (await conn.QueryAsync<dynamic>(
        //            "sp_GetActiveNewsPapersWithCount",
        //            commandType: CommandType.StoredProcedure
        //        )).ToList();

        //        if (!newspapers.Any())
        //        {
        //            return new List<NewsPaperWithRateDto>();
        //        }

        //        // Step 2: Get all active NPRate details
        //        var allRates = (await conn.QueryAsync<NPRateDetailDto>(
        //            "sp_GetActiveNPRates",
        //            commandType: CommandType.StoredProcedure
        //        )).ToList();

        //        // Step 3: Merge in memory (same as your Node.js logic)
        //        var merged = newspapers.Select((np, index) => new NewsPaperWithRateDto
        //        {
        //            SrNo = index + 1,
        //            NpCd = np.np_cd,
        //            NP = np.NP,
        //            Count = np.total_count,
        //            Rates = allRates.Where(r => r.NpCd == np.np_cd).ToList()
        //        }).ToList();

        //        return merged;
        //    }
        //    catch (Exception ex)
        //    {
        //        // WriteConnectionStringError(ex, nameof(GetNewsPaperWithRatesAsync), "Repository/NewsPaperRepository", _configuration.GetConnectionString("DefaultConnection"));
        //        throw;
        //    }
        //}

        public async Task<List<UploadCategoryDto>> GetUploadCategoriesAsync(string? refId=null, string? financialYear=null)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", refId);
                parameters.Add("@financial_year", financialYear);

                
                var categories = await Connection.QueryAsync<UploadCategoryDto>(
                    "Client_GetUploadCategory",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return categories.AsList();
            }
            catch (Exception ex)
            {
                // Log error (your existing WriteConnectionStringError or similar)
                // WriteConnectionStringError(ex, nameof(GetUploadCategoriesAsync), "Repository/ClientFileRepository", _connectionString);
                throw;
            }
        }

        // GET Files (action = 'get')
        public async Task<List<ClientFileDtoFinal>> GetFilesAsync(string refId, string financialYear, string? categoryCd)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", refId);
                parameters.Add("@financial_year", financialYear);
                parameters.Add("@categary_cd", categoryCd);
                parameters.Add("@action", "get");
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var files = await Connection.QueryAsync<ClientFileDtoFinal>(
                    "Client_FileUpload_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return files.AsList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // GET Files by Ref & Category (now using stored proc with new action)
        public async Task<List<ClientFileDto>> GetFilesByRefAndCategoryAsync(string refId, string categoryCd)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", refId);
                parameters.Add("@categary_cd", categoryCd);
                parameters.Add("@action", "get_by_ref_cat"); // ← add this action in your proc if not present
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                var files = await Connection.QueryAsync<ClientFileDto>(
                    "Client_FileUpload_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return files.AsList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // INSERT / UPDATE / DELETE File (action = 'post' / 'update' / 'delete')
        public async Task<ClientFileResponse> ExecuteFileCrudAsync(
            ClientFileDto dto,
            string action)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", dto.RefId);
                parameters.Add("@financial_year", dto.FinancialYear);
                parameters.Add("@categary_cd", dto.CategoryCd);
                parameters.Add("@sno", dto.Sno);
                parameters.Add("@link_name", dto.LinkName);
                parameters.Add("@file_path", dto.file_path);
                parameters.Add("@content_type", dto.ContentType);
                //parameters.Add("@file_data", dto.file_data);
                //if (action == "post" || action == "update")
                //{
                //    parameters.Add("@file_data",
                //                   dto.file_data,
                //                   DbType.Binary,
                //                   size: -1);
                //}
                //else
                //{
                    parameters.Add("@file_data", null, DbType.Binary);
               // }

                parameters.Add("@file_size_in_bytes", dto.FileSizeInBytes);
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@user_name", dto.UserName);
                parameters.Add("@user_ip", dto.UserIp);
                parameters.Add("@action", action);
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                await Connection.ExecuteAsync(
                    "Client_FileUpload_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");

                return new ClientFileResponse
                {
                    Status = status,
                    Message = status == 1 ? $"{action.ToUpper()} successful" : $"{action.ToUpper()} failed",
                    LinkName = dto.LinkName
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(int status, IEnumerable<dynamic> data)> GetFiles(string ref_id, string financial_year, string categary_cd)
        {
            using var db = Connection;

            var parameters = new DynamicParameters();
            parameters.Add("@ref_id", ref_id);
            parameters.Add("@financial_year", financial_year);
            parameters.Add("@categary_cd", categary_cd);
            parameters.Add("@action", "get");
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = await db.QueryAsync(
                "Client_FileUpload_CRUD",
                parameters,
                commandType: CommandType.StoredProcedure);

            int status = parameters.Get<int>("@returnval");

            return (status, result);
        }

        public async Task<IEnumerable<dynamic>> GetUploadCategories(string? ref_id = null, string? financial_year = null)
        {
            using var db = Connection;

            var parameters = new DynamicParameters();
            parameters.Add("@ref_id", ref_id);
            parameters.Add("@financial_year", financial_year);

            return await db.QueryAsync(
                "Client_GetUploadCategory",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // ================= UPLOAD =================
        public async Task<int> UploadFile(ClientFileUploadModel model)
        {
            using var db = Connection;

            var parameters = new DynamicParameters(model);
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync("Client_FileUpload_CRUD",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@returnval");
        }

        public async Task<IEnumerable<dynamic>> GetFilesRef_Catcd(
    string ref_id,
    string financial_year,
    string categary_cd)
        {
            using var db = Connection;

            var parameters = new DynamicParameters();
            parameters.Add("@ref_id", ref_id);
            parameters.Add("@financial_year", financial_year);
            parameters.Add("@categary_cd", categary_cd);
            parameters.Add("@action", "get");
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return await db.QueryAsync(
                "Client_FileUpload_CRUD",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
        // ================= UPDATE =================
        public async Task<int> UpdateFile(ClientFileUploadModel model)
        {
            using var db = Connection;

            var parameters = new DynamicParameters(model);
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync("Client_FileUpload_CRUD",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@returnval");
        }

        // ================= DELETE =================
        public async Task<int> DeleteFile(string ref_id, string financial_year, int sno, string user_id, string user_name, string user_ip)
        {
            using var db = Connection;

            var parameters = new DynamicParameters();
            parameters.Add("@ref_id", ref_id);
            parameters.Add("@financial_year", financial_year);
            parameters.Add("@sno", sno);
            parameters.Add("@user_id", user_id);
            parameters.Add("@user_name", user_name);
            parameters.Add("@user_ip", user_ip);
            parameters.Add("@action", "delete");
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await db.ExecuteAsync("Client_FileUpload_CRUD",
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>("@returnval");
        }
        public async Task<int> C_Client_Advt_Forward(C_Client_Advt_Forward_Model model)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ref_id", model.ref_id);
            parameters.Add("@fin_year", model.fin_year);
            parameters.Add("@forward_by_user_id", model.forward_by_user_id);
            parameters.Add("@forward_by_ip_address", model.forward_by_ip_address);
            parameters.Add("@forward_date", model.forward_date);
            parameters.Add("@forward_time", model.forward_time);

            parameters.Add("@returnval",
                           dbType: DbType.Int32,
                           direction: ParameterDirection.ReturnValue);

            using var conn = Connection;

            await conn.ExecuteAsync(
                "C_Client_Advt_Forward",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("@returnval");
        }

        public async Task<List<NewsPaperWithRates>> getNewsPaperWithRates()
        {
            using var conn = Connection;

            using var multi = await conn.QueryMultipleAsync(
                "GetNewsPaperWithRates",
                commandType: CommandType.StoredProcedure);

            var newspapers = (await multi.ReadAsync<NewsPaperWithRates>()).ToList();
            var allRates = (await multi.ReadAsync<NPRateDetails>()).ToList();

            if (!newspapers.Any())
                return new List<NewsPaperWithRates>();

            int index = 1;

            foreach (var np in newspapers)
            {
                np.sr_no = index++;
                np.rates = allRates
                    .Where(r => r.np_cd == np.np_cd)
                    .ToList();
            }

            return newspapers;
        }

        public async Task<IEnumerable<dynamic>> GetClientPublishedRecordAsync(
    string userId,
    string finYear,
    string? refId,
    string recordType)
        {
            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@user_id", userId);
                parameters.Add("@fin_year", finYear);
                parameters.Add("@ref_id", refId);
                parameters.Add("@record_type", recordType);

                using var conn = Connection;

                var result = await conn.QueryAsync<dynamic>(
                    "Client_Published_Record",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> AvakCrud(string finYear, string action = "get_client_request")
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@fin_year", finYear);
                parameters.Add("@action", action);

                return await Connection.QueryAsync(
                    "Avak_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch
            {
                throw; // preserve stack trace
            }
        }
        public async Task<dynamic> RejectClientRequest(A_RejectClientRequest_Remark_Model model)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ref_id", model.ref_id);
            parameters.Add("@fin_year", model.fin_year);
            parameters.Add("@requested_by_user_id", model.requested_by_user_id);
            parameters.Add("@reject_remark", model.reject_remark);
            parameters.Add("@rejected_by_user_id", model.rejected_by_user_id);
            parameters.Add("@rejected_by_user_type", model.rejected_by_user_type);
            parameters.Add("@rejected_by_ip_address", model.rejected_by_ip_address);
            parameters.Add("@reject_date", model.reject_date);
            parameters.Add("@reject_time", model.reject_time);

            // Return value (IMPORTANT)
            parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await Connection.ExecuteAsync(
                "A_RejectClientRequest_Remark",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int returnValue = parameters.Get<int>("@returnval");

            return new
            {
                returnval = returnValue,
                message = returnValue == 1 ? "Success" : "Failed"
            };
        }
        public async Task<dynamic> CreateUpdateAvak(A_CreateUpdate_Avak_Model model)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@subject", model.subject);
            parameters.Add("@Avak_category", model.Avak_category);
            parameters.Add("@received_date", model.received_date);
            parameters.Add("@fixed_date", model.fixed_date);
            parameters.Add("@tender_amt", model.tender_amt);
            parameters.Add("@letter_no", model.letter_no);
            parameters.Add("@letter_date", model.letter_date);
            parameters.Add("@caption_cd", model.caption_cd);
            parameters.Add("@total_pages", model.total_pages);
            parameters.Add("@receiving_mode_code", model.receiving_mode_code);
            parameters.Add("@letter_type_code", model.letter_type_code);
            parameters.Add("@remarks", model.remarks);
            parameters.Add("@financial_year", model.financial_year);

            parameters.Add("@client_cd", model.client_cd);
            parameters.Add("@base_dept_code", model.base_dept_code);
            parameters.Add("@office_code", model.office_code);
            parameters.Add("@office_level_code", model.office_level_code);
            parameters.Add("@district_code", model.district_code);
            parameters.Add("@section_code", model.section_code);
            parameters.Add("@client_prarup_code", model.client_prarup_code);
            parameters.Add("@client_name", model.client_name);
            parameters.Add("@client_address", model.client_address);
            parameters.Add("@client_city", model.client_city);
            parameters.Add("@schedule_date", model.schedule_date);
            parameters.Add("@is_post_ro", model.is_post_ro);
            parameters.Add("@ref_id", model.ref_id);
            parameters.Add("@avak_ref_id", model.avak_ref_id);
            parameters.Add("@create_update_flag_name", model.create_update_flag_name);

            parameters.Add("@entry_by_user_type_cd", model.entry_by_user_type_cd);
            parameters.Add("@entry_by_user_id", model.entry_by_user_id);
            parameters.Add("@entry_by_section_cd", model.entry_by_section_cd);

            parameters.Add("@client_exist", model.client_exist);
            parameters.Add("@entry_date", model.entry_date);
            parameters.Add("@entry_time", model.entry_time);
            parameters.Add("@ip_address", model.ip_address);

            parameters.Add("@return_val", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await Connection.ExecuteAsync(
                "A_CreateUpdate_Avak",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int returnValue = parameters.Get<int>("@return_val");

            return new
            {
                return_val = returnValue,
                message = returnValue == 1 ? "Success" : "Failed"
            };
        }
        public async Task<dynamic> A_Avak_getRecord(A_Avak_getRecord_Model model)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@avak_ref_id", model.avak_ref_id);
            parameters.Add("@fin_year", model.fin_year);

            var result = await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "A_Avak_getRecord",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<dynamic> Get_ClientRequest_Record(Get_ClientRequest_Record_Model model)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@client_ref_id", model.client_ref_id);
            parameters.Add("@fin_year", model.fin_year);

            var result = await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "Get_ClientRequest_Record",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<IEnumerable<dynamic>> GetAvakList(
    string? finYear,
    string? userId,
    string? sectionCd,
    string? avakRefId,
    string? dataType)
        {
            var dp = new DynamicParameters();
            dp.Add("@fin_year", finYear);
            dp.Add("@user_id", userId);
            dp.Add("@section_cd", sectionCd);
            dp.Add("@avak_ref_id", avakRefId);
            dp.Add("@data_type", dataType);

            return await Connection.QueryAsync<dynamic>(
                "Avak_List",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetForwardUsers(string? forward_by_user_id)
        {
            var dp = new DynamicParameters();

            dp.Add("@forward_by_user_id", forward_by_user_id);
            dp.Add("@fin_year", null);
            dp.Add("@section_ref_id", null);
            dp.Add("@user_id", null);
            dp.Add("@section_cd", null);
            dp.Add("@data_type", "Forward_to");

            return await Connection.QueryAsync<dynamic>(
                "ActionForward",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }

        // 2️⃣ Action List
        public async Task<IEnumerable<dynamic>> GetActionList(
            string? fin_year,
            string? section_ref_id,
            string? user_id,
            string? section_cd)
        {
            var dp = new DynamicParameters();

            dp.Add("@forward_by_user_id", null);
            dp.Add("@fin_year", fin_year);
            dp.Add("@section_ref_id", section_ref_id);
            dp.Add("@user_id", user_id);
            dp.Add("@section_cd", section_cd);
            dp.Add("@data_type", "Action");

            return await Connection.QueryAsync<dynamic>(
                "ActionForward",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<dynamic> Get_Client_Detail_BYSno(int sno)
        {
            try
            {
                var dp = new DynamicParameters();
                dp.Add("@sno", sno);   // same as procedure param

                var result = await Connection.QueryFirstOrDefaultAsync<dynamic>(
                    "Get_Client_Detail",
                    dp,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<dynamic> A_Avak_Forward(A_Avak_Forward_Model model)
        {
            try
            {
                var dp = new DynamicParameters();

                dp.Add("@avak_ref_id_list", model.avak_ref_id_list);
                dp.Add("@forward_to", model.forward_to);
                dp.Add("@forward_to_type_cd", model.forward_to_type_cd);
                dp.Add("@forward_date", model.forward_date);
                dp.Add("@forward_time", model.forward_time);
                dp.Add("@action_cd", model.action_cd);
                dp.Add("@status_reason_cd", model.status_reason_cd);
                dp.Add("@financial_year", model.financial_year);
                dp.Add("@forward_by_section_cd", model.forward_by_section_cd);
                dp.Add("@forward_to_section_cd", model.forward_to_section_cd);
                dp.Add("@action_taken_by", model.action_taken_by);
                dp.Add("@action_taken_by_type_cd", model.action_taken_by_type_cd);
                dp.Add("@remark", model.remark);

                dp.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                await Connection.ExecuteAsync(
                    "A_Avak_Forward",
                    dp,
                    commandType: CommandType.StoredProcedure
                );

                var result = dp.Get<int>("@returnval");

                return new
                {
                    return_value = result
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> A_Avak_Action(A_Avak_Action_Model model)
        {
            try
            {
                var dp = new DynamicParameters();

                dp.Add("@avak_ref_id_list", model.avak_ref_id_list);
                dp.Add("@action_date", model.action_date);
                dp.Add("@action_time", model.action_time);
                dp.Add("@action_name", model.action_name);
                dp.Add("@action_cd", model.action_cd);
                dp.Add("@action_reason_cd", model.action_reason_cd);
                dp.Add("@financial_year", model.financial_year);
                dp.Add("@action_by_section_cd", model.action_by_section_cd);
                dp.Add("@action_taken_by_user_id", model.action_taken_by_user_id);
                dp.Add("@action_taken_by_type_cd", model.action_taken_by_type_cd);
                dp.Add("@remark", model.remark);
                dp.Add("@ip_address", model.ip_address);

                dp.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await Connection.ExecuteAsync(
                    "A_Avak_Action",
                    dp,
                    commandType: CommandType.StoredProcedure
                );

                var result = dp.Get<int>("@returnval");

                return new
                {
                    return_value = result
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> ForwardFromClassified(A_ForwardAdvt_Model model)
        {
            try
            {
                var dp = new DynamicParameters();

                dp.Add("@avak_ref_id_list", model.avak_ref_id_list);
                dp.Add("@advt_no_list", model.advt_no_list);
                dp.Add("@forward_to", model.forward_to);
                dp.Add("@forward_to_type_cd", model.forward_to_type_cd);
                dp.Add("@forward_date", model.forward_date);
                dp.Add("@forward_time", model.forward_time);
                dp.Add("@action_cd", model.action_cd);
                dp.Add("@status_reason_cd", model.status_reason_cd);
                dp.Add("@financial_year", model.financial_year);
                dp.Add("@forward_by_section_cd", model.forward_by_section_cd);
                dp.Add("@forward_to_section_cd", model.forward_to_section_cd);
                dp.Add("@action_taken_by", model.action_taken_by);
                dp.Add("@action_taken_by_type_cd", model.action_taken_by_type_cd);
                dp.Add("@remark", model.remark);
                dp.Add("@ip_address", model.ip_address);

                dp.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await Connection.ExecuteAsync(
                    "A_ForwardAdvt",
                    dp,
                    commandType: CommandType.StoredProcedure
                );

                var result = dp.Get<int>("@returnval");

                return new
                {
                    return_value = result
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<dynamic> MarkClassifiedFile(MarkFileModel model)
        {
            var dp = new DynamicParameters();

            dp.Add("@financial_year", model.financial_year);
            dp.Add("@avak_ref_id", model.avak_ref_id);
            dp.Add("@advt_no", model.advt_no);
            dp.Add("@marking_date", model.marking_date);
            dp.Add("@remark", model.remark);
            dp.Add("@advt_status_cd", model.advt_status_cd);
            dp.Add("@status_reason_cd", model.status_reason_cd);
            dp.Add("@who_marked", model.who_marked);
            dp.Add("@forward_time", model.forward_time);
            dp.Add("@action_taken_by", model.action_taken_by);
            dp.Add("@action_done_fully", model.action_done_fully);
            dp.Add("@action_taken_by_type_cd", model.action_taken_by_type_cd);
            dp.Add("@action_sno", model.action_sno);

            var result = await Connection.ExecuteAsync(
                "A_mark_file",
                dp,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<IEnumerable<dynamic>> GetClientNamePrarupwise(
            string client_cd,
            string base_dept_code,
            string office_code,
            string office_level_code,
            string district_code,
            string section_code)
        {
            using var connection = Connection;

            var parameters = new DynamicParameters();
            parameters.Add("@client_cd", client_cd, DbType.String);
            parameters.Add("@base_dept_code", base_dept_code, DbType.String);
            parameters.Add("@office_code", office_code, DbType.String);
            parameters.Add("@office_level_code", office_level_code, DbType.String);
            parameters.Add("@district_code", district_code, DbType.String);
            parameters.Add("@section_code", section_code, DbType.String);

            // Executes stored procedure and returns dynamic results
            var result = await connection.QueryAsync(
                "Get_Client_name_Prarupwise",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }


       

        public async Task<IEnumerable<dynamic>> GetAvakFiles(string financial_year, string avak_ref_id)
        {


            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", financial_year);
            //parameters.Add("@categary_cd", categary_cd);
            parameters.Add("@avak_ref_id", avak_ref_id);

            var result = await Connection.QueryAsync(
                "Get_ODM_AvakDownloadPath",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }
        public async Task<dynamic> GetSingleAction(string action_cd)
        {
           

            var result = await Connection.QueryAsync(
                "Get_Single_Action",
                new { action_cd = action_cd },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
    }
}



