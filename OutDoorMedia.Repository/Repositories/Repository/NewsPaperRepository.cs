using Dapper;
using OutDoorMedia.Model.Entities.NewsPaperModel;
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
    public class NewsPaperRepository : OutDoorMediaRepositoryBase, INewsPaperRepository
    {
        public NewsPaperRepository(IOutDoorMediaDBConnectionFactory OutDoorMediaDBConnectionFactory) : base(OutDoorMediaDBConnectionFactory)
        {

        }


        public async Task<List<NewspaperDto>> GetNewspapersAsync()
        {
            try
            {
                
                var newspapers = await Connection.QueryAsync<NewspaperDto>(
                    "sp_GetNewspapers",
                    commandType: CommandType.StoredProcedure
                );

                return newspapers.AsList();
            }
            catch (Exception ex)
            {
                // Log error (your existing method)
                // WriteConnectionStringError(ex, nameof(GetNewspapersAsync), "Repository/NewsPaperRepository", _connectionString);
                throw;
            }
        }

        // GET NP USER WITH NEWSPAPER
        public async Task<NpUserWithNewspaperDto?> GetNpUserWithNewspaperAsync(string userId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);

                
                return await Connection.QueryFirstOrDefaultAsync<NpUserWithNewspaperDto>(
                    "sp_GetNpUserWithNewspaper",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // NP PROFILE CRUD (insert/update based on action)
        public async Task<NpProfileResponse> NpProfileHandlerAsync(
            NpProfileRequestDto dto,
            string action)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@user_name", dto.UserName);
                parameters.Add("@email_id", dto.EmailId);
                parameters.Add("@landline_no", dto.LandlineNo);
                parameters.Add("@std_code", dto.StdCode);
                parameters.Add("@fax_no", dto.FaxNo);
                parameters.Add("@address", dto.Address);
                parameters.Add("@contact_no", dto.ContactNo);
                parameters.Add("@NPADDR1", dto.NpAddr1);
                parameters.Add("@NPADDR2", dto.NpAddr2);
                parameters.Add("@State_Text", dto.StateText);
                parameters.Add("@State_Code", dto.StateCode);
                parameters.Add("@NPCITY", dto.NpCity);
                parameters.Add("@NPCITY_Text", dto.NpCityText);
                parameters.Add("@NPPOSTAL_cd", dto.NpPostalCd);
                parameters.Add("@ip_address", dto.IpAddress);
                parameters.Add("@by_user_id", dto.ByUserId);
                parameters.Add("@by_user_name", dto.ByUserName);
                parameters.Add("@action", action);
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                //using var conn = CreateConnection();
                await Connection.ExecuteAsync(
                    "NP_Profile_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");

                return new NpProfileResponse
                {
                    Status = status,
                    Message = status == 1 ? "Profile updated successfully" : "Profile operation failed"
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<List<NoticeDto>> GetActiveNoticesAsync(string userType = "NPUsers")
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_type", userType);

               
                var notices = await Connection.QueryAsync<NoticeDto>(
                    "sp_GetActiveNotices",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return notices.AsList();
            }
            catch (Exception ex)
            {
                // WriteConnectionStringError(ex, nameof(GetActiveNoticesAsync), "Repository/NoticeRepository", _connectionString);
                throw;
            }
        }

        public async Task<List<NpBankDetailDto>> GetNpBankDetailsAsync(string userId, string npCd)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@np_cd", npCd);
                parameters.Add("@bank_name", null);
                parameters.Add("@account_no", null);
                parameters.Add("@account_holder_name", null);
                parameters.Add("@ifsc_code", null);
                parameters.Add("@micr_code", null);
                parameters.Add("@status", null);
                parameters.Add("@district", null);
                parameters.Add("@state", null);
                parameters.Add("@branch_name", null);
                parameters.Add("@ip_address", null);
                parameters.Add("@by_user_id", null);
                parameters.Add("@by_user_name", null);
                parameters.Add("@action", "get");

                
                var bankDetails = await Connection.QueryAsync<NpBankDetailDto>(
                    "NP_BankDetail_Main_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return bankDetails.AsList();
            }
            catch (Exception ex)
            {
                // Log error (your existing method)
                // WriteConnectionStringError(ex, nameof(GetNpBankDetailsAsync), "Repository/NpBankRepository", _connectionString);
                throw;
            }
        }

        // INSERT / EDIT NP Bank Details (action = 'post' | 'edit' | 'is_verified')
        public async Task<NpBankDetailResponse> ExecuteNpBankDetailCrudAsync(
            NpBankDetailDto dto,
            string action)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@np_cd", dto.NpCd);
                parameters.Add("@bank_name", dto.BankName);
                parameters.Add("@account_no", dto.AccountNo);
                parameters.Add("@account_holder_name", dto.AccountHolderName);
                parameters.Add("@ifsc_code", dto.IfscCode);
                parameters.Add("@micr_code", dto.MicrCode);
                parameters.Add("@status", dto.Status);
                parameters.Add("@district", dto.District);
                parameters.Add("@state", dto.State);
                parameters.Add("@branch_name", dto.BranchName);
                parameters.Add("@ip_address", dto.UserIp);
                parameters.Add("@by_user_id", dto.ByUserId);
                parameters.Add("@by_user_name", dto.ByUserName);
                parameters.Add("@action", action);
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                await Connection.ExecuteAsync(
                    "NP_BankDetail_Main_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");

                return new NpBankDetailResponse
                {
                    Status = status,
                    Message = action switch
                    {
                        "post" => "Bank details added successfully",
                        "edit" => "Bank details updated successfully",
                        "is_verified" => "Verification status fetched",
                        _ => "Operation completed"
                    }
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<NpBankSubDetailResponse> GetNpBankSubDetailsAsync(
        string? userId,
        string? npCd,
        string? cateCd,
        string? taxNo,
        int? maxSno,
        string? ipAddress,
        string action)
        {
            try
            {
                if (string.IsNullOrEmpty(action))
                {
                    throw new ArgumentException("Action is required");
                }

                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId ?? (object)DBNull.Value);
                parameters.Add("@np_cd", npCd ?? (object)DBNull.Value);
                parameters.Add("@Cate_cd", cateCd ?? (object)DBNull.Value);
                parameters.Add("@TaxNo", taxNo ?? (object)DBNull.Value);
                parameters.Add("@max_sno", maxSno ?? (object)DBNull.Value);
                parameters.Add("@ip_address", ipAddress ?? (object)DBNull.Value);
                parameters.Add("@action", action);
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                var data = await Connection.QueryAsync<NpBankSubDetailDto>(
                    "NP_BankDetail_Sub_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int returnVal = parameters.Get<int>("@returnval");

                return new NpBankSubDetailResponse
                {
                    Success = returnVal != -1,
                    Action = action,
                    Data = data.AsList(),
                    Message = returnVal == -1
                        ? "Invalid parameters OR no data found"
                        : "Operation completed successfully"
                };
            }
            catch (Exception ex)
            {
                // Log error (your existing method)
                // WriteConnectionStringError(ex, nameof(GetNpBankSubDetailsAsync), "Repository/NpBankRepository", _connectionString);
                throw;
            }
        }



        public async Task<GstDetailDto?> GetGstDetailsAsync(string userId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@action", "get");

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                var detail = await Connection.QueryFirstOrDefaultAsync<GstDetailDto>(
                    "NP_GSTDetail_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int returnVal = parameters.Get<int>("@returnval");
                if (returnVal == -1)
                {
                    return null; // invalid or not found
                }

                return detail;
            }
            catch (Exception ex)
            {
                // Log error (your existing method)
                // WriteConnectionStringError(ex, nameof(GetGstDetailsAsync), "Repository/GstRepository", _connectionString);
                throw;
            }
        }

        // CHECK GST Exists (action = 'is_gst_exists')
        public async Task<bool> CheckGstExistsAsync(string userId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@action", "is_gst_exists");

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                var result = await Connection.QueryFirstOrDefaultAsync<dynamic>(
                    "NP_GSTDetail_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int returnVal = parameters.Get<int>("@returnval");
                if (returnVal == -1)
                {
                    return false;
                }

                return result?.is_gst_exists == "Y";
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // UPDATE GST Details (action = 'update')
        public async Task<GstDetailResponse> UpdateGstDetailsAsync(GstDetailDto dto)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", dto.UserId);
                parameters.Add("@GST_legalName", dto.GstLegalName);
                parameters.Add("@GST_number", dto.GstNumber);
                parameters.Add("@GST_StateID", dto.GstStateId);
                parameters.Add("@GST_StateText", dto.GstStateText);
                parameters.Add("@GST_DateOfRegistration", dto.GstDateOfRegistration);
                parameters.Add("@GST_TaxpayerType", dto.GstTaxpayerType);
                parameters.Add("@ip_address", dto.UserIp);
                parameters.Add("@action", "update");

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                await Connection.ExecuteAsync(
                    "NP_GSTDetail_CRUD",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");

                return new GstDetailResponse
                {
                    Success = status != -1,
                    Status = status,
                    Message = status == -1
                        ? "Validation failed — missing required fields"
                        : "GST details updated successfully"
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<RoListDto>> GetRoListAsync(string userId, string finYear, string npCd)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", userId);
                parameters.Add("@fin_year", finYear);
                parameters.Add("@np_cd", npCd);
                parameters.Add("@action", "get");

                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                var list = await Connection.QueryAsync<RoListDto>(
                    "NP_ROList",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return list.AsList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // REJECT RO (A_RejectRO)
        public async Task<RoActionResponse> RejectRoAsync(
            string advtNo,
            string avakRefId,
            string financialYear,
            string remark,
            int npNewsCd,
            string rejectByUserId,
            string ipAddress)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@advt_no", advtNo);
                parameters.Add("@avak_ref_id", avakRefId);
                parameters.Add("@financial_year", financialYear);
                parameters.Add("@remark", remark ?? "");
                parameters.Add("@reject_status_cd", "18");
                parameters.Add("@status_reason_cd", "02");
                parameters.Add("@np_news_cd", npNewsCd);
                parameters.Add("@reject_by_user_id", rejectByUserId);
                parameters.Add("@ip_address", ipAddress);
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                await Connection.ExecuteAsync(
                    "A_RejectRO",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");

                return new RoActionResponse
                {
                    Success = status == 1,
                    Message = status == 1 ? "RO rejected successfully" : "RO rejection failed"
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // GET Action Status (sp_GetActionStatus)
        public async Task<List<ActionStatusDto>> GetActionStatusAsync()
        {
            try
            {
                
                var statuses = await Connection.QueryAsync<ActionStatusDto>(
                    "sp_GetActionStatus",
                    commandType: CommandType.StoredProcedure
                );

                return statuses.AsList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // UPLOAD PUBLISH PROOF (NP_RO_Actions action = "upload_publish_proof")
        public async Task<RoActionResponse> UploadPublishProofAsync(
            string advtNo,
            string finYear,
            int roNo,
            string contentType,
            long fileSize,
            string linkName,
            string advtFilePath,
            string fileUrl,
            string enableStatus,
            string ipAddress)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@advt_no", advtNo);
                parameters.Add("@fin_year", finYear);
                parameters.Add("@ro_no", roNo);
                parameters.Add("@content_type", contentType);
                parameters.Add("@file_size_in_bytes", fileSize);
                parameters.Add("@link_name", linkName);
                parameters.Add("@advt_file_path", advtFilePath);
                parameters.Add("@file_url", fileUrl);
                parameters.Add("@enable_status", enableStatus);
                parameters.Add("@ip_address", ipAddress);
                parameters.Add("@action", "upload_publish_proof");
                parameters.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                await Connection.ExecuteAsync(
                    "NP_RO_Actions",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int status = parameters.Get<int>("@returnval");

                return new RoActionResponse
                {
                    Success = status == 1,
                    Message = status == 1 ? "Proof uploaded successfully" : "Upload failed",
                    FileUrl = fileUrl
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
