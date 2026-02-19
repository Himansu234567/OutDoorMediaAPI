using Dapper;
using OutDoorMedia.Model.Entities.ClientModel;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                parameters.Add("@ref_id", dto.RefId ?? "");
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
                parameters.Add("@ip_address", dto.UserIp);
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@entry_date", dto.EntryDate);
                parameters.Add("@entry_time", dto.EntryTime);
                parameters.Add("@action", action);

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@ref_id", dbType: DbType.String, size: 12, direction: ParameterDirection.Output);

                using var conn = Connection;
                await conn.ExecuteAsync(
                    "Sp_Insert_Client_Advt_Request",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");
                string refId = parameters.Get<string>("@ref_id") ?? "";

                return new ClientAdvtRequestResponse
                {
                    Status = status,
                    Message = status == 1 ? $"{action.ToUpper()} successful" : $"{action.ToUpper()} failed",
                    RefId = refId
                };
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(ExecuteClientAdvtRequestAsync), "Repository/ClientAdvtRepository", _configuration.GetConnectionString("DefaultConnection"));
                throw;
            }
        }

        // GET ALL — action = 'get'
        public async Task<List<ClientAdvtRequestDto>> GetClientAdvtRequestsAsync(
            string userId,
            string financialYear,
            string category = "")
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@financial_year", financialYear);
                parameters.Add("@ref_id", "");
                parameters.Add("@action", "get");
                parameters.Add("@ref_Category_id", category ?? "");

                using var conn = Connection;
                var results = await conn.QueryAsync<ClientAdvtRequestDto>(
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

        public async Task<List<NewsPaperWithRateDto>> GetNewsPaperWithRatesAsync()
        {
            try
            {
                using var conn = Connection;

                // Step 1: Get active newspapers with total count
                var newspapers = (await conn.QueryAsync<dynamic>(
                    "sp_GetActiveNewsPapersWithCount",
                    commandType: CommandType.StoredProcedure
                )).ToList();

                if (!newspapers.Any())
                {
                    return new List<NewsPaperWithRateDto>();
                }

                // Step 2: Get all active NPRate details
                var allRates = (await conn.QueryAsync<NPRateDetailDto>(
                    "sp_GetActiveNPRates",
                    commandType: CommandType.StoredProcedure
                )).ToList();

                // Step 3: Merge in memory (same as your Node.js logic)
                var merged = newspapers.Select((np, index) => new NewsPaperWithRateDto
                {
                    SrNo = index + 1,
                    NpCd = np.np_cd,
                    NP = np.NP,
                    Count = np.total_count,
                    Rates = allRates.Where(r => r.NpCd == np.np_cd).ToList()
                }).ToList();

                return merged;
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(GetNewsPaperWithRatesAsync), "Repository/NewsPaperRepository", _configuration.GetConnectionString("DefaultConnection"));
                throw;
            }
        }

        public async Task<List<UploadCategoryDto>> GetUploadCategoriesAsync(string refId, string financialYear)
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
        public async Task<List<ClientFileDto>> GetFilesAsync(string refId, string financialYear, string categoryCd)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", refId);
                parameters.Add("@financial_year", financialYear);
                parameters.Add("@categary_cd", categoryCd);
                parameters.Add("@action", "get");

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

        // GET Files by Ref & Category (now using stored proc with new action)
        public async Task<List<ClientFileDto>> GetFilesByRefAndCategoryAsync(string refId, string categoryCd)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ref_id", refId);
                parameters.Add("@categary_cd", categoryCd);
                parameters.Add("@action", "get_by_ref_cat"); // ← add this action in your proc if not present

                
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
                parameters.Add("@content_type", dto.ContentType);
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

    }
}
