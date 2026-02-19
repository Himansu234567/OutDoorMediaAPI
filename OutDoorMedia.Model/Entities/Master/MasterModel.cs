using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Model.Entities.Master
{
    public class MasterModel
    {

    }
    public class Districtmodel
    {
        public string? Dstrictid { get; set; }
        public string? Stdcode { get; set; }
        public string? Districtname { get; set; }
        public string? Districtnameen { get; set; }
        public string? Countrycode { get; set; }
        public int? flag { get; set; }
    }

    public class Statemodel
    {
        public string? StateName { get; set; }
        public string? StateCode { get; set; }
        
    }
    public class ServiceTypeModel
    {
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }

    }

    public class AgencyFilter
    {
        public List<int>? AgencyIds { get; set; }  // null or empty = all
    }
    public class FinancialYearDTO
    {
        public int FyId { get; set; }
        public string FyName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string IpAddress { get; set; }
        public string ModifyIpAddress { get; set; }
    }

    public class InitialStartingNo
    {
        public string Sno { get; set; }                  // PK
        public string advt_no { get; set; }
        public string bill_advt_no { get; set; }
        public string ledger_no { get; set; }
        public string H_RequestId { get; set; }
        public string scrutiny_no { get; set; }
        public string schedule_no { get; set; }
        public string btr_no { get; set; }
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string display_no { get; set; }
        public string dpr_em_job_no { get; set; }
        public string em_job_no { get; set; }
        public string Printing_ReqNo { get; set; }
        public string bill_display_no { get; set; }
        public string wo_printing { get; set; }
        public DateTime? entry_date { get; set; }
        public string entry_time { get; set; }
        public DateTime? modify_date { get; set; }
        public string modify_time { get; set; }
        public string ip_address { get; set; }
        public string modify_ip_address { get; set; }
        //public bool IsDeleted { get; set; }
    }


    public class InitialStartingNoCreateDTO
    {
       // public string Sno { get; set; }
        public string advt_no { get; set; }
        public string bill_advt_no { get; set; }
        public string ledger_no { get; set; }
        public string H_RequestId { get; set; }
        public string scrutiny_no { get; set; }
        public string schedule_no { get; set; }
        public string btr_no { get; set; }
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string display_no { get; set; }
        public string dpr_em_job_no { get; set; }
        public string em_job_no { get; set; }
        public string Printing_ReqNo { get; set; }
        public string bill_display_no { get; set; }
        public string wo_printing { get; set; }

        // Will be set in controller/service
        public string UserId { get; set; }           // CreatedBy
        public string IpAddress { get; set; }        // CreatedIpAddress
    }

    public class InitialStartingNoUpdateDTO
    {
        public string Sno { get; set; }              // required for update
        public string advt_no { get; set; }
        public string bill_advt_no { get; set; }
        public string ledger_no { get; set; }
        public string H_RequestId { get; set; }
        public string scrutiny_no { get; set; }
        public string schedule_no { get; set; }
        public string btr_no { get; set; }
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string display_no { get; set; }
        public string dpr_em_job_no { get; set; }
        public string em_job_no { get; set; }
        public string Printing_ReqNo { get; set; }
        public string bill_display_no { get; set; }
        public string wo_printing { get; set; }

        // Will be set in controller
        public string UserId { get; set; }           // ModifiedBy
        public string IpAddress { get; set; }        // ModifiedIpAddress
    }

    public class UploadFileExtensionCreateDTO
    {
        public string sno { get; set; }
        public string file_extension { get; set; }
        public string status { get; set; }              // e.g. "ACTIVE"
        public int? Hoarding_upload_flag { get; set; }
        public int? tender_upload_flag { get; set; }
    }

    public class UploadFileExtensionUpdateDTO
    {
        public string sno { get; set; }                 // required
        public string file_extension { get; set; }
        public string status { get; set; }
        public int? Hoarding_upload_flag { get; set; }
        public int? tender_upload_flag { get; set; }
    }

    public class LetterTypeCreateDTO
    {
       // public string letter_code { get; set; }      // nchar(2) → usually string
        public string letter_type { get; set; }
        public int? status { get; set; }             // 1 = Active
        public int? displayorder { get; set; }

        // Will be set in controller
        public string ip_address { get; set; }
    }

    public class LetterTypeUpdateDTO
    {
        public string letter_code { get; set; }      // required
        public string letter_type { get; set; }
        public int? status { get; set; }
        public int? displayorder { get; set; }

        // Will be set in controller
        public string modify_ip_address { get; set; }
    }

    public class AdvtCaptionCreateDTO
    {
        //public string caption_cd { get; set; }           // PK - varchar(3)
        public string caption_name { get; set; }
        public string caption_name_hindi { get; set; }
        public string allowed_ref_cate_id { get; set; }  // comma separated? or single value
        public int? status { get; set; }                 // default 1
        public int? display_order { get; set; }

        // Set in controller
        public string ip_address { get; set; }
    }

    public class AdvtCaptionUpdateDTO
    {
        public string caption_cd { get; set; }           // required

        public string caption_name { get; set; }
        public string caption_name_hindi { get; set; }
        public string allowed_ref_cate_id { get; set; }
        public int? status { get; set; }
        public int? display_order { get; set; }

        // Set in controller
        public string modify_ip_address { get; set; }
    }

    public class PrintingCategoryCreateDTO
    {
        //public string printing_cd { get; set; }         // PK - varchar(2)
        public string printing_name { get; set; }       // required
        public int? status { get; set; }                // default 1
        public int? order_no { get; set; }
        public string extra_rate_flag { get; set; }     // 'Y' / 'N' / null

        // Set in controller
        public string ip_address { get; set; }
    }

    public class PrintingCategoryUpdateDTO
    {
        public string printing_cd { get; set; }         // required

        public string printing_name { get; set; }
        public int? status { get; set; }
        public int? order_no { get; set; }
        public string extra_rate_flag { get; set; }

        // Set in controller
        public string modify_ip_address { get; set; }
    }


    public class TaxMasterCreateDTO
    {
        //public string sno { get; set; }                  // PK - varchar(2)
        public string tax_type { get; set; }
        public double? tax_percentage { get; set; }
        public string update_column_name { get; set; }
        public string head_type { get; set; }
        public string head_id { get; set; }
        public string head_text { get; set; }
        public string gst_state_id { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public string display_status { get; set; }       // 'Y'/'N'
        public string status { get; set; }               // 'A'/'I'
        public int? display_order { get; set; }
        public string tax_on_sno { get; set; }
        public string IS_applicableFor { get; set; }

        // Will be set in controller
        public string ip_address { get; set; }
    }

    public class TaxMasterUpdateDTO
    {
        public string sno { get; set; }                  // Required

        public string tax_type { get; set; }
        public double? tax_percentage { get; set; }
        public string update_column_name { get; set; }
        public string head_type { get; set; }
        public string head_id { get; set; }
        public string head_text { get; set; }
        public string gst_state_id { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public string display_status { get; set; }
        public string status { get; set; }
        public int? display_order { get; set; }
        public string tax_on_sno { get; set; }
        public string IS_applicableFor { get; set; }

        // Will be set in controller
        public string ip_address { get; set; }
    }


    public class PrintNoteMasterMainCreateDTO
    {
       // public string note_sno { get; set; }           // PK - varchar(3)
        public string cat_id { get; set; }
        public string cat_text { get; set; }
        public string note_text { get; set; }
        public int? IS_ForTemp_WO { get; set; }
        public string IS_ForRN { get; set; }           // 'Y'/'N' or '1'/'0'
        public string IS_ClientDpr { get; set; }       // 'Y'/'N' or '1'/'0'
        public string status { get; set; }             // default 'A'
        public int? display_order { get; set; }
        public DateTime? ActiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class PrintNoteMasterMainUpdateDTO
    {
        public string note_sno { get; set; }           // required

        public string cat_id { get; set; }
        public string cat_text { get; set; }
        public string note_text { get; set; }
        public int? IS_ForTemp_WO { get; set; }
        public string IS_ForRN { get; set; }
        public string IS_ClientDpr { get; set; }
        public string status { get; set; }
        public int? display_order { get; set; }
        public DateTime? ActiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class PrintNoteSubCreateDTO
    {
       // public string sno { get; set; }             // required
        public string note_sno { get; set; }        // required
        public string print_page_link { get; set; }
        public string status { get; set; }          // default 'A'
        public int? display_order { get; set; }
    }

    public class PrintNoteSubUpdateDTO
    {
        public string sno { get; set; }             // required
        public string note_sno { get; set; }        // required

        public string print_page_link { get; set; }
        public string status { get; set; }
        public int? display_order { get; set; }
    }


    public class MasterPermissionCreateDTO
    {
       // public int Sno { get; set; }                    // PK
        public string Avak_cat_id { get; set; }
        public string Avak_cat_text { get; set; }
        public string UserType { get; set; }
        public string Permission_Type { get; set; }
        public int? Permission_TL { get; set; }
        public string Active { get; set; }              // default "Y"

        // Audit fields - usually set in controller/service
        public string entry_by_user_id { get; set; }
        public string entry_by_user_name { get; set; }
        public string ip_address { get; set; }
    }

    public class MasterPermissionUpdateDTO
    {
        public int Sno { get; set; }                    // required

        public string Avak_cat_id { get; set; }
        public string Avak_cat_text { get; set; }
        public string UserType { get; set; }
        public string Permission_Type { get; set; }
        public int? Permission_TL { get; set; }
        public string Active { get; set; }

        // Audit fields - usually set in controller
        public string modify_by_user_id { get; set; }
        public string modify_by_user_name { get; set; }
        public string modify_ip_address { get; set; }
    }


    public class ReceivingModeTypeCreateDTO
    {
     //   public string rec_code { get; set; }         // nchar(2) → string
        public string receiving_mode { get; set; }
        public int? status { get; set; }             // default 1
        public int? displayorder { get; set; }

        // Set in controller
        public string ip_address { get; set; }
    }

    public class ReceivingModeTypeUpdateDTO
    {
        public string rec_code { get; set; }         // required

        public string receiving_mode { get; set; }
        public int? status { get; set; }
        public int? displayorder { get; set; }

        // Set in controller
        public string modify_ip_address { get; set; }
    }


    public class FinancialYearCreateDTO
    {
       // public string Sno { get; set; }              // PK - varchar(3)
        public string financial_year { get; set; }   // e.g. "2024-25", "2025-26"
        public int? status { get; set; }             // default 1
    }

    public class FinancialYearUpdateDTO
    {
        public string Sno { get; set; }              // required

        public string financial_year { get; set; }
        public int? status { get; set; }
    }

    public class Officemodel
    {
        public string? BaseDeptCode { get; set; }
        public string? OfficeName { get; set; }
        public string? OfficeLevel { get; set; }
        public string? NewOfficeCode { get; set; }
        public string? DistrictCodeNew { get; set; }
        public string? CountryCode { get; set; }
        public int? StateCode { get; set; }
        public string? OfficeAddress { get; set; }


    }
    public class Departmentmodel
    {
        public string? Deptid { get; set; }
        public string? Deptname { get; set; }
        public decimal CommisionPercentage { get; set; }
        public decimal DiscountPercent { get; set; }

    }
    public class OfficeLevel
    {
        public string? OfficeLevelName { get; set; }
        public string? OfficeLevelCode { get; set; }

    }
    public class ClientSection
    {
        public string? SectionName { get; set; }
        public string? SectionCode { get; set; }

    }
    public class Officer
    {
        public string? EmployeeName { get; set; }
        public string? EmployeeId { get; set; }

    }
    public class ClientDesignation
    {
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }

    }

    public class OfficerRequestDto
    {
        public string? BaseDeptCode { get; set; }
        public string? Sno { get; set; }
        public string? DistrictCode { get; set; }
        public string? OfficeLevel { get; set; }
        public string? OfficeCode { get; set; }
        public string? SectionCode { get; set; }
        public string? EmployeeCode { get; set; }
        public string? DesignationId { get; set; }
    }
    public class OfficerFullModel
    {
        public List<dynamic>? OfficerList { get; set; }
        public List<dynamic>? PrarupMaster { get; set; }
        public List<dynamic>? OfficerPrarupDetail { get; set; }
    }

    public class OfficeOfficerInsertRequest
    {
        public string? DesignationSno { get; set; }
        public string? SectionCode { get; set; }
        public string? EmployeeCode { get; set; }
        public string? BaseDeptCode { get; set; }
        public string? OfficeCode { get; set; }
        public string? DistrictCode { get; set; }
        public string? UserCode { get; set; }
        public string? Status { get; set; }
        public string? DesignationId { get; set; }
        public string? PrarupCode { get; set; }
        public string? HeadCode { get; set; }
        public string? CommisionPercentage { get; set; }
        public string? IpAddress { get; set; }
        public string? CountryCode { get; set; } = "91"; // default
        public string? StateCode { get; set; } = "22";   // default
    }

    public class ScrollerBoardRequest
    {
       // public string p_action { get; set; }
        public int? ScrollerBoardID { get; set; }
        public int? AgencyID { get; set; }

        public string? LocationName { get; set; }
        public string? StateCode { get; set; }
        public string? DistrictId { get; set; }
        public string? City { get; set; }
        public string? LocationType { get; set; }
        public string? ScrollerBoardLandmark { get; set; }
        public string? ScrollerBoardNo { get; set; }
        public int? ScrollerBoardHight { get; set; }
        public int? ScrollerBoardWidth { get; set; }
        public int? SizeUnit { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ScrollerBoardSpecification { get; set; }
        public string? Remarks { get; set; }
        public string? TimeDuration { get; set; }
        public int? TimeDurationUnit { get; set; }
        public decimal? BoardLatitude { get; set; }
        public IFormFile? PhotoFile { get; set; }
        public decimal? BoardLongitude { get; set; }
        public string? PhotoPath { get; set; }
        public string? Media { get; set; }
        public string? MediaType { get; set; }
        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public bool? IsAvailable { get; set; }

        public string? Facing { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public int? created_by_user_id { get; set; }
        public string? created_by_user_name { get; set; }
        public string? created_by_user_type_cd { get; set; }
        public string? created_by_user_type_name { get; set; }
        public string? created_ip_address { get; set; }

        public int? modified_by_user_id { get; set; }
        public string? modified_by_user_name { get; set; }
        public string? modified_by_user_type_cd { get; set; }
        public string? modified_by_user_type_name { get; set; }
        public string? modified_ip_address { get; set; }
    }

    public class ScrollerBoardResponse
    {
        public int ScrollerBoardID { get; set; }
        public int? AgencyID { get; set; }
        public string? LocationName { get; set; }
        public string? StateCode { get; set; }
        public string? DistrictId { get; set; }
        public string? City { get; set; }
        public string? LocationType { get; set; }
        public string? ScrollerBoardLandmark { get; set; }
        public string? ScrollerBoardNo { get; set; }
        public int? ScrollerBoardHight { get; set; }
        public int? ScrollerBoardWidth { get; set; }
        public int? SizeUnit { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ScrollerBoardSpecification { get; set; }
        public string? Remarks { get; set; }
        public string? TimeDuration { get; set; }
        public int? TimeDurationUnit { get; set; }
        public decimal? BoardLatitude { get; set; }
        public decimal? BoardLongitude { get; set; }
        public string PhotoPath { get; set; }
        public string? Media { get; set; }
        public string? MediaType { get; set; }
        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public bool IsAvailable { get; set; }

        public DateTime created_date { get; set; }
        public TimeSpan created_time { get; set; }
        public int? created_by_user_id { get; set; }
        public string? created_by_user_name { get; set; }
        public string? created_by_user_type_cd { get; set; }
        public string? created_by_user_type_name { get; set; }
        public string? created_ip_address { get; set; }

        public DateTime? modified_date { get; set; }
        public TimeSpan? modified_time { get; set; }
        public int? modified_by_user_id { get; set; }
        public string? modified_by_user_name { get; set; }
        public string? modified_by_user_type_cd { get; set; }
        public string? modified_by_user_type_name { get; set; }
        public string? modified_ip_address { get; set; }

        public string? Facing { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
    }

}
