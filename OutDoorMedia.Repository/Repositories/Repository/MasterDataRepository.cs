using Dapper;
using OutDoorMedia.Model.Entities.Master;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Factory;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OutDoorMedia.Repository.Repositories.Repository
{
    public class MasterDataRepository : OutDoorMediaRepositoryBase, IMasterDataRepository
    {
        public MasterDataRepository(IOutDoorMediaDBConnectionFactory OutDoorMediaDBConnectionFactory) : base(OutDoorMediaDBConnectionFactory)
        {

        }
        
        public async Task<List<Districtmodel>> GetDistrictname()
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "DT");

                var districts = await Connection.QueryAsync<Districtmodel>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return districts.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ServiceTypeModel>> GetServiceType(string avak_cate_id)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "SE");
                dynamicParameters.Add("@avak_cate_id",  avak_cate_id);

                var districts = await Connection.QueryAsync<ServiceTypeModel>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return districts.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Statemodel>> GetStatename()
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "ST");

                var districts = await Connection.QueryAsync<Statemodel>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return districts.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }


        /* ===================== INSERT ===================== */
        public async Task<int> InsertAgency(AgencyCreateDTO dto)
        {
            var dp = new DynamicParameters();

            dp.Add("@p_action", "INS");
            dp.Add("@AgencyName", dto.AgencyName);
            dp.Add("@OwnerName", dto.OwnerName);
            dp.Add("@GSTIN", dto.GSTIN);
            dp.Add("@Address", dto.Address);
            dp.Add("@City", dto.City);
            dp.Add("@District", dto.District);
            dp.Add("@State", dto.State);
            dp.Add("@ContactPerson", dto.ContactPerson);
            dp.Add("@Phone", dto.Phone);
            dp.Add("@Email", dto.Email);
            dp.Add("@ValidityFrom", dto.ValidityFrom);
            dp.Add("@ValidityTo", dto.ValidityTo);
            dp.Add("@IsActive", dto.IsActive);

            /* Audit */
            dp.Add("@UserId", dto.CreatedByUserId);
            dp.Add("@UserName", dto.CreatedByUserName);
            dp.Add("@UserTypeCd", dto.CreatedByUserTypeCd);
            dp.Add("@UserTypeName", dto.CreatedByUserTypeName);
            dp.Add("@IpAddress", dto.CreatedIpAddress);

            /* 🔥 TVP */
            dp.Add("@ServiceIds",
                CreateServiceIdTable(dto.ServiceIds),
                dbType: DbType.Object);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageAgencies",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }



        /* ===================== UPDATE ===================== */
        public async Task<int> UpdateAgency(AgencyModel model)
        {
            var dp = new DynamicParameters();

            dp.Add("@p_action", "UPD");
            dp.Add("@AgencyID", model.AgencyID);
            dp.Add("@AgencyName", model.AgencyName);
            dp.Add("@OwnerName", model.OwnerName);
            dp.Add("@GSTIN", model.GSTIN);
            dp.Add("@Address", model.Address);
            dp.Add("@City", model.City);
            dp.Add("@District", model.District);
            dp.Add("@State", model.State);
            dp.Add("@ContactPerson", model.ContactPerson);
            dp.Add("@Phone", model.Phone);
            dp.Add("@Email", model.Email);
            dp.Add("@ValidityFrom", model.ValidityFrom);
            dp.Add("@ValidityTo", model.ValidityTo);
            dp.Add("@IsActive", model.IsActive);

            /* Audit */
            dp.Add("@UserId", model.ModifiedByUserId);
            dp.Add("@UserName", model.ModifiedByUserName);
            dp.Add("@UserTypeCd", model.ModifiedByUserTypeCd);
            dp.Add("@UserTypeName", model.ModifiedByUserTypeName);
            dp.Add("@IpAddress", model.ModifiedIpAddress);

            /* 🔥 TVP */
            dp.Add("@ServiceIds",
                CreateServiceIdTable(model.ServiceIds),
                dbType: DbType.Object);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageAgencies",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }




        private DataTable CreateServiceIdTable(List<string> serviceIds)
        {
            var table = new DataTable();
            table.Columns.Add("ServiceId", typeof(string));

            foreach (var id in serviceIds)
                table.Rows.Add(id);

            return table;
        }



        /* ===================== DELETE (SOFT) ===================== */
        public async Task<int> DeleteAgency(AgencyDeleteDTO dto)
        {
            DynamicParameters dp = new DynamicParameters();

            dp.Add("@p_action", "DEL");
            dp.Add("@AgencyID", dto.AgencyID);
            dp.Add("@UserId", dto.DeletedByUserId);
            dp.Add("@UserName", dto.DeletedByUserName);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageAgencies",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }



        /* ===================== GET BY ID ===================== */
        public async Task<AgencyModel> GetAgencyById(int agencyId)
        {
            DynamicParameters dp = new DynamicParameters();

            dp.Add("@p_action", "GET");
            dp.Add("@AgencyID", agencyId);

            return await Connection.QueryFirstOrDefaultAsync<AgencyModel>(
                "Sp_ManageAgencies",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }

        /* ===================== GET ALL ===================== */
        public async Task<List<AgencyModel>> GetAllAgencies()
        {
            DynamicParameters dp = new DynamicParameters();
            dp.Add("@p_action", "ALL");

            var result = await Connection.QueryAsync<AgencyModel>(
                "Sp_ManageAgencies",
                dp,
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }


        /* ===================== PAGINATION + SEARCH ===================== */
        public async Task<(List<AgencyModel> Data, int TotalCount)> GetAgenciesPaged(
            int pageNumber,
            int pageSize,
            string searchText)
        {
            DynamicParameters dp = new DynamicParameters();

            dp.Add("@p_action", "PAGE");
            dp.Add("@PageNumber", pageNumber);
            dp.Add("@PageSize", pageSize);
            dp.Add("@SearchText", searchText);

            using var multi = await Connection.QueryMultipleAsync(
                "Sp_ManageAgencies",
                dp,
                commandType: CommandType.StoredProcedure
            );

            return (
                multi.Read<AgencyModel>().ToList(),
                multi.ReadFirst<int>()
            );
        }


        /* ================= REPOSITORY ================= */
        public async Task<int> InsertDisplayBoard(DisplayBoardCreateDTO dto)
        {
            DynamicParameters dp = new DynamicParameters();

            dp.Add("@p_action", "INS");

            dp.Add("@AgencyID", dto.AgencyID);
            dp.Add("@LocationName", dto.LocationName);
            dp.Add("@StateCode", dto.StateCode);
            dp.Add("@DistrictId", dto.DistrictId);
            dp.Add("@City", dto.City);
            dp.Add("@LocationType", dto.LocationType);

            dp.Add("@DisplayBoardLandmark", dto.DisplayBoardLandmark);
            dp.Add("@DisplayBoardSize", dto.DisplayBoardSize);
            dp.Add("@ApprovedBy", dto.ApprovedBy);
            dp.Add("@DisplayBoardSpecification", dto.DisplayBoardSpecification);
            dp.Add("@Remarks", dto.Remarks);

            dp.Add("@BoardLatitude", dto.BoardLatitude);
            dp.Add("@BoardLongitude", dto.BoardLongitude);
            dp.Add("@PhotoPath", dto.PhotoPath);

            dp.Add("@MediaType", dto.MediaType);

            dp.Add("@ValidityFrom", dto.ValidityFrom);
            dp.Add("@ValidityTo", dto.ValidityTo);
            dp.Add("@IsAvailable", dto.IsAvailable);

            dp.Add("@Facing", dto.Facing);
            dp.Add("@StartTime", dto.StartTime);
            dp.Add("@EndTime", dto.EndTime);

            dp.Add("@UserId", dto.CreatedByUserId);
            dp.Add("@UserName", dto.CreatedByUserName);
            dp.Add("@UserTypeCd", dto.CreatedByUserTypeCd);
            dp.Add("@UserTypeName", dto.CreatedByUserTypeName);
            dp.Add("@IpAddress", dto.CreatedIpAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageDisplayBoards",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<object> GetDisplayBoardById(int displayBoardId)
        {
            DynamicParameters dp = new DynamicParameters();

            dp.Add("@p_action", "GET");
            dp.Add("@DisplayBoardID", displayBoardId);

            return await Connection.QueryFirstOrDefaultAsync(
                "Sp_ManageDisplayBoards",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<int> UpdateDisplayBoard(DisplayBoardUpdateDTO dto)
        {
            DynamicParameters dp = new DynamicParameters();

            dp.Add("@p_action", "UPD");
            dp.Add("@DisplayBoardID", dto.DisplayBoardID);
            dp.Add("@AgencyID", dto.AgencyID);

            dp.Add("@LocationName", dto.LocationName);
            dp.Add("@StateCode", dto.StateCode);
            dp.Add("@DistrictId", dto.DistrictId);
            dp.Add("@City", dto.City);
            dp.Add("@LocationType", dto.LocationType);

            dp.Add("@DisplayBoardLandmark", dto.DisplayBoardLandmark);
            dp.Add("@DisplayBoardSize", dto.DisplayBoardSize);
            dp.Add("@ApprovedBy", dto.ApprovedBy);
            dp.Add("@DisplayBoardSpecification", dto.DisplayBoardSpecification);
            dp.Add("@Remarks", dto.Remarks);

            dp.Add("@BoardLatitude", dto.BoardLatitude);
            dp.Add("@BoardLongitude", dto.BoardLongitude);
            dp.Add("@PhotoPath", dto.PhotoPath);

            dp.Add("@MediaType", dto.MediaType);
            dp.Add("@ValidityFrom", dto.ValidityFrom);
            dp.Add("@ValidityTo", dto.ValidityTo);
            dp.Add("@IsAvailable", dto.IsAvailable);

            dp.Add("@Facing", dto.Facing);
            dp.Add("@StartTime", dto.StartTime);
            dp.Add("@EndTime", dto.EndTime);

            /* MODIFIED AUDIT */
            dp.Add("@UserId", dto.ModifiedByUserId);
            dp.Add("@UserName", dto.ModifiedByUserName);
            dp.Add("@UserTypeCd", dto.ModifiedByUserTypeCd);
            dp.Add("@UserTypeName", dto.ModifiedByUserTypeName);
            dp.Add("@IpAddress", dto.ModifiedIpAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageDisplayBoards",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<IEnumerable<DisplayBoardListDTO>> GetAllDisplayBoards(List<int>? agencyIds = null)
        {
            string csv = null;
            if (agencyIds != null && agencyIds.Any())
            {
                csv = string.Join(",", agencyIds);
            }
            DynamicParameters dp = new DynamicParameters();


            dp.Add("@p_action", "GET");
            dp.Add("@AgencyIdsCsv", csv);

            return await Connection.QueryAsync<DisplayBoardListDTO>(
                "Sp_ManageDisplayBoards",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<IEnumerable<dynamic>> GetAllLedVehicles(List<int>? agencyIds = null)
        {
            string csv = null;
            if (agencyIds != null && agencyIds.Any())
            {
                csv = string.Join(",", agencyIds);
            }

            return await Connection.QueryAsync(
                "Sp_ManageLedMountedVehicle",
                new
                {
                    p_action = "GETALL",
                    AgencyIdsCsv = csv
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertLedVehicle(LedVehicleCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INS");
            dp.Add("@AgencyId", dto.AgencyId);
            dp.Add("@AgencyName", dto.AgencyName);

            dp.Add("@VehicleNo", dto.VehicleNo);
            dp.Add("@OwnerName", dto.OwnerName);
            dp.Add("@RcPhotoPath", dto.RcPhotoPath);
            dp.Add("@FitnessPath ", dto.FitnessPath);
            dp.Add("@InsurancePath ", dto.InsurancePath);
            dp.Add("@FitnessUpto", dto.FitnessUpto);
            dp.Add("@InsuranceUpto", dto.InsuranceUpto);
            dp.Add("@UserId", dto.CreatedBy);
            dp.Add("@IpAddress", dto.CreatedIpAddress);
            dp.Add("@Specification", dto.Specification);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageLedMountedVehicle", dp, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertBusPrinting(BusPrintingCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INS");
            dp.Add("@AgencyId", dto.AgencyId);
            dp.Add("@BusNo", dto.BusNo);
            dp.Add("@BusType", dto.BusType);
            dp.Add("@OwnerName", dto.OwnerName);
            dp.Add("@RcPhotoPath", dto.RcPhotoPath);
            dp.Add("@FitnessPath ", dto.FitnessPath);
            dp.Add("@InsurancePath ", dto.InsurancePath);
            dp.Add("@FitnessUpto", dto.FitnessUpto);
            dp.Add("@InsuranceUpto", dto.InsuranceUpto);
            dp.Add("@UserId", dto.CreatedBy);
            dp.Add("@IpAddress", dto.CreatedIpAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageBusPrinting", dp, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateLedVehicle(LedVehicleUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPD");
            dp.Add("@VehicleId", dto.VehicleId);
            dp.Add("@AgencyId", dto.AgencyId);
            dp.Add("@VehicleNo", dto.VehicleNo);
            dp.Add("@OwnerName", dto.OwnerName);
            dp.Add("@RcPhotoPath", dto.RcPhotoPath);
            dp.Add("@FitnessPath ", dto.FitnessPath);
            dp.Add("@InsurancePath ", dto.InsurancePath);
            dp.Add("@FitnessUpto", dto.FitnessUpto);
            dp.Add("@InsuranceUpto", dto.InsuranceUpto);
            dp.Add("@IsActive", dto.IsActive);
            dp.Add("@UserId", dto.ModifiedBy);
            dp.Add("@IpAddress", dto.ModifiedIpAddress);
            dp.Add("@Specification", dto.Specification);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageLedMountedVehicle", dp, commandType: CommandType.StoredProcedure);
        }


        public async Task<int> UpdateBusPrinting(BusPrintingUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPD");
            dp.Add("@BuseId", dto.BusId);
            dp.Add("@AgencyId", dto.AgencyId);
            dp.Add("@BusNo", dto.BusNo);
            dp.Add("@BusType", dto.BusType);
            dp.Add("@OwnerName", dto.OwnerName);
            dp.Add("@RcPhotoPath", dto.RcPhotoPath);
            dp.Add("@FitnessPath ", dto.FitnessPath);
            dp.Add("@InsurancePath ", dto.InsurancePath);
            dp.Add("@FitnessUpto", dto.FitnessUpto);
            dp.Add("@InsuranceUpto", dto.InsuranceUpto);
            dp.Add("@IsActive", dto.IsActive);
            dp.Add("@UserId", dto.ModifiedBy);
            dp.Add("@IpAddress", dto.ModifiedIpAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_ManageBusPrinting", dp, commandType: CommandType.StoredProcedure);
        }

        //public async Task<IEnumerable<dynamic>> GetAllLedVehicles(int? agencyid)
        //{
        //    return await Connection.QueryAsync(
        //        "Sp_ManageLedMountedVehicle",
        //        new { p_action = "GETALL" , AgencyId =agencyid},
        //        commandType: CommandType.StoredProcedure);
        //}


        //public async Task<IEnumerable<dynamic>> GetAllBuses()
        //{
        //    return await Connection.QueryAsync(
        //        "Sp_ManageBusPrinting",  
        //        new { p_action = "GETALL" },
        //        commandType: CommandType.StoredProcedure);
        //}

        public async Task<IEnumerable<dynamic>> GetAllBuses()
        {
            try
            {
                return await Connection.QueryAsync(
                    "Sp_ManageBusPrinting",
                    new { p_action = "GETALL" },
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                // Optional: log here if you want
                // _logger.LogError(ex, "Error in GetAllBuses");

                throw; // Important → send error to controller
            }
        }
        public async Task<IEnumerable<dynamic>> GetAllBusTypes()
        {
            return await Connection.QueryAsync(
                "sp_GetAllBusTypes",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<dynamic> GetLedVehicleById(int vehicleId)
        {
            return await Connection.QueryFirstOrDefaultAsync(
                "Sp_ManageLedMountedVehicle",
                new { p_action = "GET", VehicleId = vehicleId },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetBusById(int busId)
        {
            return await Connection.QueryFirstOrDefaultAsync(
                "Sp_ManageBusPrinting",
                new { p_action = "GET", BusId = busId },
                commandType: CommandType.StoredProcedure);
        }



        public async Task<IEnumerable<dynamic>> GetAgenciesByService(string serviceId)
        {
            DynamicParameters dp = new DynamicParameters();
            dp.Add("@ServiceId", serviceId);
            dp.Add("@p_action", "AG");

            return await Connection.QueryAsync(
                "GetActiveDistricts",
                dp,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<int> SaveFinancialYear(FinancialYearDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@act", dto.FyId == 0 ? "INS" : "UPD");
            dp.Add("@fy_id", dto.FyId);
            dp.Add("@fy_name", dto.FyName);
            dp.Add("@sd", dto.StartDate);
            dp.Add("@ed", dto.EndDate);
            dp.Add("@ip", dto.IpAddress);
            dp.Add("@mip", dto.ModifyIpAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "Sp_FinancialYearMaster", dp, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<FinancialYearDTO>> GetFinancialYears()
        {
            return await Connection.QueryAsync<FinancialYearDTO>(
                "Sp_FinancialYearMaster",
                new { act = "GET" },
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertInitialStartingNo(InitialStartingNoCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
            //dp.Add("@Sno", dto.Sno);
            dp.Add("@advt_no", dto.advt_no);
            dp.Add("@bill_advt_no", dto.bill_advt_no);
            dp.Add("@ledger_no", dto.ledger_no);
            dp.Add("@H_RequestId", dto.H_RequestId);
            dp.Add("@scrutiny_no", dto.scrutiny_no);
            dp.Add("@schedule_no", dto.schedule_no);
            dp.Add("@btr_no", dto.btr_no);
            dp.Add("@financial_year", dto.financial_year);
            dp.Add("@avak_ref_id", dto.avak_ref_id);
            dp.Add("@display_no", dto.display_no);
            dp.Add("@dpr_em_job_no", dto.dpr_em_job_no);
            dp.Add("@em_job_no", dto.em_job_no);
            dp.Add("@Printing_ReqNo", dto.Printing_ReqNo);
            dp.Add("@bill_display_no", dto.bill_display_no);
            dp.Add("@wo_printing", dto.wo_printing);
            dp.Add("@entry_date", DateTime.Now.Date);
            dp.Add("@entry_time", DateTime.Now.ToString("HH:mm:ss"));
            dp.Add("@ip_address", dto.IpAddress);
           // dp.Add("@UserId", dto.UserId);  // if your SP uses it

            return await Connection.ExecuteScalarAsync<int>(
                "SP_InitialStartingNo_Operations",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateInitialStartingNo(InitialStartingNoUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@Sno", dto.Sno);
            dp.Add("@advt_no", dto.advt_no);
            dp.Add("@bill_advt_no", dto.bill_advt_no);
            dp.Add("@ledger_no", dto.ledger_no);
            dp.Add("@H_RequestId", dto.H_RequestId);
            dp.Add("@scrutiny_no", dto.scrutiny_no);
            dp.Add("@schedule_no", dto.schedule_no);
            dp.Add("@btr_no", dto.btr_no);
            dp.Add("@financial_year", dto.financial_year);
            dp.Add("@avak_ref_id", dto.avak_ref_id);
            dp.Add("@display_no", dto.display_no);
            dp.Add("@dpr_em_job_no", dto.dpr_em_job_no);
            dp.Add("@em_job_no", dto.em_job_no);
            dp.Add("@Printing_ReqNo", dto.Printing_ReqNo);
            dp.Add("@bill_display_no", dto.bill_display_no);
            dp.Add("@wo_printing", dto.wo_printing);
            dp.Add("@modify_date", DateTime.Now.Date);
            dp.Add("@modify_time", DateTime.Now.ToString("HH:mm:ss"));
            dp.Add("@modify_ip_address", dto.IpAddress);
            dp.Add("@UserId", dto.UserId);  // if your SP uses it

            return await Connection.ExecuteScalarAsync<int>(
                "SP_InitialStartingNo_Operations",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllInitialStartingNo()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");

            return await Connection.QueryAsync<dynamic>(
                "SP_InitialStartingNo_Operations",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetInitialStartingNoBySno(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@Sno", sno);

            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_InitialStartingNo_Operations",
                dp,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertUploadFileExtension(UploadFileExtensionCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
            //dp.Add("@sno", dto.sno);
            dp.Add("@file_extension", dto.file_extension);
            dp.Add("@status", dto.status ?? "ACTIVE");
            dp.Add("@Hoarding_upload_flag", dto.Hoarding_upload_flag);
            dp.Add("@tender_upload_flag", dto.tender_upload_flag);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageUploadFileExtension",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateUploadFileExtension(UploadFileExtensionUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@sno", dto.sno);
            dp.Add("@file_extension", dto.file_extension);
            dp.Add("@status", dto.status);
            dp.Add("@Hoarding_upload_flag", dto.Hoarding_upload_flag);
            dp.Add("@tender_upload_flag", dto.tender_upload_flag);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageUploadFileExtension",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllUploadFileExtensions()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");

            return await Connection.QueryAsync<dynamic>(
                "SP_ManageUploadFileExtension",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetUploadFileExtensionBySno(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@sno", sno);

            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManageUploadFileExtension",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteUploadFileExtension(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@sno", sno);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageUploadFileExtension",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertLetterType(LetterTypeCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
           // dp.Add("@letter_code", dto.letter_code);
            dp.Add("@letter_type", dto.letter_type);
            dp.Add("@status", dto.status ?? 1);
            dp.Add("@displayorder", dto.displayorder);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageLetterType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateLetterType(LetterTypeUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@letter_code", dto.letter_code);
            dp.Add("@letter_type", dto.letter_type);
            dp.Add("@status", dto.status);
            dp.Add("@displayorder", dto.displayorder);
            dp.Add("@modify_ip_address", dto.modify_ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageLetterType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllLetterTypes()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");

            return await Connection.QueryAsync<dynamic>(
                "SP_ManageLetterType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetLetterTypeByCode(string letterCode)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@letter_code", letterCode);

            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManageLetterType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteLetterType(string letterCode, string ipAddress)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@letter_code", letterCode);
            dp.Add("@modify_ip_address", ipAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageLetterType",
                dp,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertAdvtCaption(AdvtCaptionCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
            //dp.Add("@caption_cd", dto.caption_cd);
            dp.Add("@caption_name", dto.caption_name);
            dp.Add("@caption_name_hindi", dto.caption_name_hindi);
            dp.Add("@allowed_ref_cate_id", dto.allowed_ref_cate_id);
            dp.Add("@status", dto.status ?? 1);
            dp.Add("@display_order", dto.display_order);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageAdvtCaption",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateAdvtCaption(AdvtCaptionUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@caption_cd", dto.caption_cd);
            dp.Add("@caption_name", dto.caption_name);
            dp.Add("@caption_name_hindi", dto.caption_name_hindi);
            dp.Add("@allowed_ref_cate_id", dto.allowed_ref_cate_id);
            dp.Add("@status", dto.status);
            dp.Add("@display_order", dto.display_order);
            dp.Add("@modify_ip_address", dto.modify_ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageAdvtCaption",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllAdvtCaptions(string? allowedRefCateId = null)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");
            dp.Add("@allowed_ref_cate_id", allowedRefCateId);

            return await Connection.QueryAsync<dynamic>(
                "SP_ManageAdvtCaption",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetAdvtCaptionByCd(string captionCd)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@caption_cd", captionCd);

            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManageAdvtCaption",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteAdvtCaption(string captionCd, string ipAddress)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@caption_cd", captionCd);
            dp.Add("@modify_ip_address", ipAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageAdvtCaption",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertPrintingCategory(PrintingCategoryCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
            //dp.Add("@printing_cd", dto.printing_cd);
            dp.Add("@printing_name", dto.printing_name);
            dp.Add("@status", dto.status ?? 1);
            dp.Add("@order_no", dto.order_no);
            dp.Add("@extra_rate_flag", dto.extra_rate_flag);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintingCategory",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdatePrintingCategory(PrintingCategoryUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@printing_cd", dto.printing_cd);
            dp.Add("@printing_name", dto.printing_name);
            dp.Add("@status", dto.status);
            dp.Add("@order_no", dto.order_no);
            dp.Add("@extra_rate_flag", dto.extra_rate_flag);
            dp.Add("@modify_ip_address", dto.modify_ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintingCategory",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllPrintingCategories()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");

            return await Connection.QueryAsync<dynamic>(
                "SP_ManagePrintingCategory",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetPrintingCategoryByCd(string printingCd)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@printing_cd", printingCd);

            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManagePrintingCategory",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeletePrintingCategory(string printingCd, string ipAddress)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@printing_cd", printingCd);
            dp.Add("@modify_ip_address", ipAddress);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintingCategory",
                dp,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertTaxMaster(TaxMasterCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
            //dp.Add("@sno", dto.sno);
            dp.Add("@tax_type", dto.tax_type);
            dp.Add("@tax_percentage", dto.tax_percentage);
            dp.Add("@update_column_name", dto.update_column_name);
            dp.Add("@head_type", dto.head_type);
            dp.Add("@head_id", dto.head_id);
            dp.Add("@head_text", dto.head_text);
            dp.Add("@gst_state_id", dto.gst_state_id);
            dp.Add("@from_date", dto.from_date);
            dp.Add("@to_date", dto.to_date);
            dp.Add("@display_status", dto.display_status ?? "Y");
            dp.Add("@status", dto.status ?? "A");
            dp.Add("@display_order", dto.display_order);
            dp.Add("@tax_on_sno", dto.tax_on_sno);
            dp.Add("@IS_applicableFor", dto.IS_applicableFor);
            dp.Add("@entry_date", DateTime.Now);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageTaxMaster",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateTaxMaster(TaxMasterUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@sno", dto.sno);
            dp.Add("@tax_type", dto.tax_type);
            dp.Add("@tax_percentage", dto.tax_percentage);
            dp.Add("@update_column_name", dto.update_column_name);
            dp.Add("@head_type", dto.head_type);
            dp.Add("@head_id", dto.head_id);
            dp.Add("@head_text", dto.head_text);
            dp.Add("@gst_state_id", dto.gst_state_id);
            dp.Add("@from_date", dto.from_date);
            dp.Add("@to_date", dto.to_date);
            dp.Add("@display_status", dto.display_status);
            dp.Add("@status", dto.status);
            dp.Add("@display_order", dto.display_order);
            dp.Add("@tax_on_sno", dto.tax_on_sno);
            dp.Add("@IS_applicableFor", dto.IS_applicableFor);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageTaxMaster",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllTaxMaster()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");
            return await Connection.QueryAsync<dynamic>("SP_ManageTaxMaster", dp, commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetTaxMasterBySno(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@sno", sno);
            return await Connection.QueryFirstOrDefaultAsync<dynamic>("SP_ManageTaxMaster", dp, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteTaxMaster(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@sno", sno);
            return await Connection.ExecuteScalarAsync<int>("SP_ManageTaxMaster", dp, commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertPrintNoteMasterMain(PrintNoteMasterMainCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
            //dp.Add("@note_sno", dto.note_sno);
            dp.Add("@cat_id", dto.cat_id);
            dp.Add("@cat_text", dto.cat_text);
            dp.Add("@note_text", dto.note_text);
            dp.Add("@IS_ForTemp_WO", dto.IS_ForTemp_WO);
            dp.Add("@IS_ForRN", dto.IS_ForRN);
            dp.Add("@IS_ClientDpr", dto.IS_ClientDpr);
            dp.Add("@status", dto.status ?? "A");
            dp.Add("@display_order", dto.display_order);
            dp.Add("@ActiveDate", dto.ActiveDate);
            dp.Add("@ExpiryDate", dto.ExpiryDate);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintNoteMasterMain",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdatePrintNoteMasterMain(PrintNoteMasterMainUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@note_sno", dto.note_sno);
            dp.Add("@cat_id", dto.cat_id);
            dp.Add("@cat_text", dto.cat_text);
            dp.Add("@note_text", dto.note_text);
            dp.Add("@IS_ForTemp_WO", dto.IS_ForTemp_WO);
            dp.Add("@IS_ForRN", dto.IS_ForRN);
            dp.Add("@IS_ClientDpr", dto.IS_ClientDpr);
            dp.Add("@status", dto.status);
            dp.Add("@display_order", dto.display_order);
            dp.Add("@ActiveDate", dto.ActiveDate);
            dp.Add("@ExpiryDate", dto.ExpiryDate);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintNoteMasterMain",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllPrintNoteMasterMain()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");
            return await Connection.QueryAsync<dynamic>(
                "SP_ManagePrintNoteMasterMain",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetPrintNoteMasterMainBySno(string noteSno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@note_sno", noteSno);
            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManagePrintNoteMasterMain",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeletePrintNoteMasterMain(string noteSno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@note_sno", noteSno);
            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintNoteMasterMain",
                dp,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertPrintNoteSub(PrintNoteSubCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
           // dp.Add("@sno", dto.sno);
            dp.Add("@note_sno", dto.note_sno);
            dp.Add("@print_page_link", dto.print_page_link);
            dp.Add("@status", dto.status ?? "A");
            dp.Add("@display_order", dto.display_order);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintNoteMasterSub",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdatePrintNoteSub(PrintNoteSubUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@sno", dto.sno);
            dp.Add("@note_sno", dto.note_sno);
            dp.Add("@print_page_link", dto.print_page_link);
            dp.Add("@status", dto.status);
            dp.Add("@display_order", dto.display_order);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintNoteMasterSub",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeletePrintNoteSub(string sno, string note_sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@sno", sno);
            dp.Add("@note_sno", note_sno);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManagePrintNoteMasterSub",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetPrintNoteSubByKeys(string sno, string note_sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_SINGLE");
            dp.Add("@sno", sno);
            dp.Add("@note_sno", note_sno);

            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManagePrintNoteMasterSub",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetPrintNoteSubByNoteSno(string note_sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_BY_NOTE");
            dp.Add("@note_sno", note_sno);

            return await Connection.QueryAsync<dynamic>(
                "SP_ManagePrintNoteMasterSub",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertMasterPermission(MasterPermissionCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
           // dp.Add("@Sno", dto.Sno);
            dp.Add("@Avak_cat_id", dto.Avak_cat_id);
            dp.Add("@Avak_cat_text", dto.Avak_cat_text);
            dp.Add("@UserType", dto.UserType);
            dp.Add("@Permission_Type", dto.Permission_Type);
            dp.Add("@Permission_TL", dto.Permission_TL);
            dp.Add("@Active", dto.Active ?? "Y");
            dp.Add("@entry_by_user_id", dto.entry_by_user_id);
            dp.Add("@entry_by_user_name", dto.entry_by_user_name);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageMasterPermission",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateMasterPermission(MasterPermissionUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@Sno", dto.Sno);
            dp.Add("@Avak_cat_id", dto.Avak_cat_id);
            dp.Add("@Avak_cat_text", dto.Avak_cat_text);
            dp.Add("@UserType", dto.UserType);
            dp.Add("@Permission_Type", dto.Permission_Type);
            dp.Add("@Permission_TL", dto.Permission_TL);
            dp.Add("@Active", dto.Active);
            dp.Add("@modify_by_user_id", dto.modify_by_user_id);
            dp.Add("@modify_by_user_name", dto.modify_by_user_name);
            dp.Add("@modify_ip_address", dto.modify_ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageMasterPermission",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllMasterPermissions()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");
            return await Connection.QueryAsync<dynamic>(
                "SP_ManageMasterPermission",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetMasterPermissionBySno(int sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@Sno", sno);
            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManageMasterPermission",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteMasterPermission(int sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@Sno", sno);
            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageMasterPermission",
                dp,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> InsertReceivingModeType(ReceivingModeTypeCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
           // dp.Add("@rec_code", dto.rec_code);
            dp.Add("@receiving_mode", dto.receiving_mode);
            dp.Add("@status", dto.status ?? 1);
            dp.Add("@displayorder", dto.displayorder);
            dp.Add("@ip_address", dto.ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageReceivingModeType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateReceivingModeType(ReceivingModeTypeUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@rec_code", dto.rec_code);
            dp.Add("@receiving_mode", dto.receiving_mode);
            dp.Add("@status", dto.status);
            dp.Add("@displayorder", dto.displayorder);
            dp.Add("@modify_ip_address", dto.modify_ip_address);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageReceivingModeType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllReceivingModeTypes()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");
            return await Connection.QueryAsync<dynamic>(
                "SP_ManageReceivingModeType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetReceivingModeTypeByCode(string recCode)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@rec_code", recCode);
            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManageReceivingModeType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteReceivingModeType(string recCode)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@rec_code", recCode);
            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageReceivingModeType",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> InsertFinancialYear(FinancialYearCreateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "INSERT");
           // dp.Add("@Sno", dto.Sno);
            dp.Add("@financial_year", dto.financial_year);
            dp.Add("@status", dto.status ?? 1);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageFinancialYear",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateFinancialYear(FinancialYearUpdateDTO dto)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "UPDATE");
            dp.Add("@Sno", dto.Sno);
            dp.Add("@financial_year", dto.financial_year);
            dp.Add("@status", dto.status);

            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageFinancialYear",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<dynamic>> GetAllFinancialYears()
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT_ALL");
            return await Connection.QueryAsync<dynamic>(
                "SP_ManageFinancialYear",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<dynamic> GetFinancialYearBySno(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "SELECT");
            dp.Add("@Sno", sno);
            return await Connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ManageFinancialYear",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteFinancialYear(string sno)
        {
            var dp = new DynamicParameters();
            dp.Add("@p_action", "DELETE");
            dp.Add("@Sno", sno);
            return await Connection.ExecuteScalarAsync<int>(
                "SP_ManageFinancialYear",
                dp,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<List<Officemodel>> GetOfficenames(string dist, string dept)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "OT");
                dynamicParameters.Add("@BaseDeptCode", dept);
                dynamicParameters.Add("@DistrictCode", dist);

                var Officenames = await Connection.QueryAsync<Officemodel>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return Officenames.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<OfficeLevel>> GetOfficelevel( string dept)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "OL");
                dynamicParameters.Add("@BaseDeptCode", dept);

                var Officelevel = await Connection.QueryAsync<OfficeLevel>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return Officelevel.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Departmentmodel>> GetDepartments()
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "DEPT");

                var Deptnames = await Connection.QueryAsync<Departmentmodel>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return Deptnames.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ClientSection>> GetClientSection(string dist, string dept)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "CS");
                dynamicParameters.Add("@BaseDeptCode", dept);
                dynamicParameters.Add("@DistrictCode", dist);

                var Clientsection = await Connection.QueryAsync<ClientSection>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return Clientsection.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ClientDesignation>> GetClientDesignation()
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "DG");
               

                var ClientDesignation = await Connection.QueryAsync<ClientDesignation>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return ClientDesignation.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Officer>> GetOfficer(string dist, string dept)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@p_action", "OR");
                dynamicParameters.Add("@BaseDeptCode", dept);
                dynamicParameters.Add("@DistrictCode", dist);

                var Officer = await Connection.QueryAsync<Officer>(
                    "GetActiveDistricts",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure);

                return Officer.ToList(); // ✅ Now matches
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<OfficerFullModel> GetOfficerFullData(OfficerRequestDto request)
        {
            try
            {
                var param = new DynamicParameters();

                param.Add("@BaseDeptCode", request.BaseDeptCode);
                param.Add("@DistrictCode", request.DistrictCode);
                param.Add("@OfficeLevel", request.OfficeLevel);
                param.Add("@OfficeCode", request.OfficeCode);
                param.Add("@SectionCode", request.SectionCode);
                param.Add("@EmployeeCode", request.EmployeeCode);
                param.Add("@DesignationId", request.DesignationId);

                using (var multi = await Connection.QueryMultipleAsync(
                    "sp_GetOfficerFullData",
                    param,
                    commandType: CommandType.StoredProcedure))
                {
                    var result = new OfficerFullModel();

                    result.OfficerList = (await multi.ReadAsync()).ToList();
                    result.PrarupMaster = (await multi.ReadAsync()).ToList();
                    result.OfficerPrarupDetail = (await multi.ReadAsync()).ToList();

                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<(int Status, string Message)> InsertOfficeOfficerAsync(OfficeOfficerInsertRequest request)
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@CountryCode", request.CountryCode);
                param.Add("@StateCode", request.StateCode);
                param.Add("@designation_sno", request.DesignationSno);
                param.Add("@section_code", request.SectionCode);
                param.Add("@employee_code", request.EmployeeCode);
                param.Add("@base_dept_code", request.BaseDeptCode);
                param.Add("@office_code", request.OfficeCode);
                param.Add("@district_code", request.DistrictCode);
                param.Add("@user_code", request.UserCode);
                param.Add("@status", request.Status);
                param.Add("@designation_id", request.DesignationId);
                param.Add("@prarup_code", request.PrarupCode);
                param.Add("@head_code", request.HeadCode);
                param.Add("@Commision_Percentage", request.CommisionPercentage);
                param.Add("@ip_address", request.IpAddress);

                var result = await Connection.QueryFirstAsync<(int Status, string Message)>(
                    "sp_InsertOfficeOfficer",
                    param,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }
        // INSERT / UPDATE
        public async Task<(int Status, string Message)> ManageScrollerBoardAsync(ScrollerBoardRequest request)
        {
            try
            {
               string p_action = request.ScrollerBoardID == null || request.ScrollerBoardID == 0
                            ? "INSERT"
                            : "UPDATE";
                DynamicParameters param = new DynamicParameters();

                param.Add("@p_action", p_action);
                param.Add("@ScrollerBoardID", request.ScrollerBoardID);
                param.Add("@AgencyID", request.AgencyID);
                param.Add("@LocationName", request.LocationName);
                param.Add("@StateCode", request.StateCode);
                param.Add("@DistrictId", request.DistrictId);
                param.Add("@City", request.City);
                param.Add("@LocationType", request.LocationType);
                param.Add("@ScrollerBoardLandmark", request.ScrollerBoardLandmark);
                param.Add("@ScrollerBoardNo", request.ScrollerBoardNo);
                param.Add("@ScrollerBoardHight", request.ScrollerBoardHight);
                param.Add("@ScrollerBoardWidth", request.ScrollerBoardWidth);
                param.Add("@SizeUnit", request.SizeUnit);
                param.Add("@ApprovedBy", request.ApprovedBy);
                param.Add("@ScrollerBoardSpecification", request.ScrollerBoardSpecification);
                param.Add("@Remarks", request.Remarks);
                param.Add("@TimeDuration", request.TimeDuration);
                param.Add("@TimeDurationUnit", request.TimeDurationUnit);
                param.Add("@BoardLatitude", request.BoardLatitude);
                param.Add("@BoardLongitude", request.BoardLongitude);
                param.Add("@PhotoPath", request.PhotoPath);
                param.Add("@Media", request.Media);
                param.Add("@MediaType", request.MediaType);
                param.Add("@ValidityFrom", request.ValidityFrom);
                param.Add("@ValidityTo", request.ValidityTo);
                param.Add("@IsAvailable", request.IsAvailable);

                param.Add("@Facing", request.Facing);
                param.Add("@StartTime", request.StartTime);
                param.Add("@EndTime", request.EndTime);

                param.Add("@created_by_user_id", request.created_by_user_id);
                param.Add("@created_by_user_name", request.created_by_user_name);
                param.Add("@created_by_user_type_cd", request.created_by_user_type_cd);
                param.Add("@created_by_user_type_name", request.created_by_user_type_name);
                param.Add("@created_ip_address", request.created_ip_address);

                param.Add("@modified_by_user_id", request.modified_by_user_id);
                param.Add("@modified_by_user_name", request.modified_by_user_name);
                param.Add("@modified_by_user_type_cd", request.modified_by_user_type_cd);
                param.Add("@modified_by_user_type_name", request.modified_by_user_type_name);
                param.Add("@modified_ip_address", request.modified_ip_address);

                var result = await Connection.QueryFirstAsync<(int Status, string Message)>(
                    "sp_ScrollerBoardDetails",
                    param,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }


        // SELECT
        public async Task<IEnumerable<ScrollerBoardResponse>> GetScrollerBoardsAsync(int? id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_action", "SELECT");
            param.Add("@ScrollerBoardID", id);

            return await Connection.QueryAsync<ScrollerBoardResponse>(
                "sp_ScrollerBoardDetails",
                param,
                commandType: CommandType.StoredProcedure
            );
        }


        // DELETE (SOFT)
        public async Task<(int Status, string Message)> DeleteScrollerBoardAsync(int id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_action", "DELETE");
            param.Add("@ScrollerBoardID", id);

            return await Connection.QueryFirstAsync<(int Status, string Message)>(
                "sp_ScrollerBoardDetails",
                param,
                commandType: CommandType.StoredProcedure
            );
        }


    }
}
