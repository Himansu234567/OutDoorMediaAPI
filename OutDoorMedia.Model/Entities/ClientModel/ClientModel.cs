using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OutDoorMedia.Model.Entities.ClientModel
{
    public class ClientModel
    {
    }
    // DTOs/NoticeDto.cs (create this file)
    public class NoticeDto
    {
        public int? Sno { get; set; }
        public string? Information { get; set; } = string.Empty;
        public string? NoticeForUserType { get; set; } = string.Empty;
        public string? IsActive { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? EntryDate { get; set; } = string.Empty; // dd/MM/yyyy
    }
    // DTOs/AvakCategoryDto.cs
    public class AvakCategoryDto
    {
        public string? CatText { get; set; } = string.Empty;
        public string? CatId { get; set; } = string.Empty;
    }
    // DTOs/ClientAdvtRequestDto.cs (for response)
    public class ClientAdvtRequestDto
    {
        public string? RefId { get; set; } = string.Empty;
        public string? FinancialYear { get; set; } = string.Empty;
        public string? Subject { get; set; } = string.Empty;
        public long? ClientSnoKey { get; set; }
        public string? ClientCd { get; set; } = string.Empty;
        public decimal? TenderAmt { get; set; }
        public string? BaseDeptCode { get; set; } = string.Empty;
        public string? OfficeCode { get; set; } = string.Empty;
        public string? OfficeLevelCode { get; set; } = string.Empty;
        public string? SectionCode { get; set; } = string.Empty;
        public string? DistrictCode { get; set; } = string.Empty;
        public string? LetterNo { get; set; } = string.Empty;
        public DateTime? LetterDate { get; set; }
        public string? CaptionCd { get; set; } = string.Empty;
        public DateTime? ScheduleDate { get; set; }
        public string? Remarks { get; set; } = string.Empty;
        public string? FixedDate { get; set; } = string.Empty;
        public int? PrintInNationalNp { get; set; }
        public int? PrintInLocalNp { get; set; }
        public int? PrintInStateNp { get; set; }
        public int? PrintInOtherNp { get; set; }
        public string? PrintInOtherRemark { get; set; } = string.Empty;
        public string? DeleteStatus { get; set; } = string.Empty;
        public string? ForwardStatus { get; set; } = string.Empty;
        public string? RefCategoryText { get; set; } = string.Empty;
        public string? RefCategoryId { get; set; } = string.Empty;
        public string? ip_address { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string? EntryTime { get; set; } = string.Empty;
    }

    // DTOs/ClientAdvtRequestResponse.cs (for insert/update/delete output)

    public class ClientAdvtRequest
    {
        public string? Ref_Id { get; set; }
        public string? Financial_Year { get; set; }
        public string? Avak_Ref_Id { get; set; }
        public string? Advt_No { get; set; }
                     
        public string? Ref_Category_Id { get; set; }
        public string? Ref_Category_Text { get; set; }

        public string? Letter_No { get; set; }
        public DateTime? Letter_Date { get; set; }

        public int? Client_Sno_Key { get; set; }
        public string? Client_Cd { get; set; }
        public string? office_code { get; set; }

        public string? Caption_Cd { get; set; }
        public decimal? Tender_Amt { get; set; }

        public DateTime? Schedule_Date { get; set; }
        public string? Fixed_Date { get; set; }

        public string? Subject { get; set; }

        public int? Print_In_National_Np { get; set; }
        public int? Print_In_Local_Np { get; set; }
        public int? Print_In_State_Np { get; set; }
        public int? Print_In_Other_Np { get; set; }

        public string? Print_In_Other_Remark { get; set; }
                     
        public string? Delete_Status { get; set; }
        public string? Forward_Status { get; set; }
                     
        public string? Status { get; set; }
                     
        public string? Reject_Remark { get; set; }
                     
        public string? User_Id { get; set; }
        public string? Ip_Address { get; set; }

        public DateTime? Entry_Date { get; set; }
        public string? Entry_Time { get; set; }
                     
        public string? Remarks { get; set; }
                     
        public string? Count_Attachment { get; set; }
    }
    public class ClientAdvtRequestResponse
    {
        public int? Status { get; set; }
        public string? Message { get; set; } = string.Empty;
        public string? RefId { get; set; } = string.Empty;
        public string? ip_used { get; set; } = string.Empty;
    }
    public class DeleteRequestBody
    {
        public string? FinancialYear { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public string? ref_Category_id { get; set; } = string.Empty;
       // public string? ref_id { get; set; } = string.Empty;
        //public DateTime? date { get; set; }
        //public string? time { get; set; }
       
        public string? ip_address { get; set; } = string.Empty;
    }


    public class C_Client_Advt_Forward_Model
    {
        public string? ref_id { get; set; }
        public string? fin_year { get; set; }
        public string? forward_by_user_id { get; set; }
        public string? forward_by_ip_address { get; set; }
        public DateTime? forward_date { get; set; }
        public string? forward_time { get; set; }
    }


    // DTOs/NewsPaperWithRateDto.cs (parent)
    public class NewsPaperWithRateDto
    {
        public int? SrNo { get; set; }
        public string? NpCd { get; set; } = string.Empty;
        public string? NP { get; set; } = string.Empty;
        public int? Count { get; set; }
        public List<NPRateDetailDto> Rates { get; set; } = new();
    }

    // DTOs/NPRateDetailDto.cs (child rates)
    public class NPRateDetailDto
    {
        public string? NpCd { get; set; } = string.Empty;
        public string? RateCd { get; set; } = string.Empty;
        public int? NoOfCirculation { get; set; }
        public string? CcRate { get; set; } = string.Empty;
        public string? Remark { get; set; } = string.Empty;
        public string? FromDate { get; set; } = string.Empty;
        public string? ToDate { get; set; } = string.Empty;
        public string? RateCategoryName { get; set; } = string.Empty;
        public string? UnitId { get; set; } = string.Empty;
        public string? ToUnitCd { get; set; } = string.Empty;
        public decimal? ScRate { get; set; }
    }

    public class NewsPaperWithRates
    {
        public int? sr_no { get; set; }
        public int? total_count { get; set; }
        public string? np_cd { get; set; }
        public string? NP { get; set; }

        public List<NPRateDetails> rates { get; set; }
    }

    public class NPRateDetails
    {
        public string? np_cd { get; set; }
        public string? rate_cd { get; set; }
        public int? no_of_circulation { get; set; }
        public string? cc_rate { get; set; }
        public string? remark { get; set; }
        public string? from_date { get; set; }
        public string? to_date { get; set; }
        public string? rate_category_name { get; set; }
        public int? unit_id { get; set; }
        public int? to_unit_cd { get; set; }
        public decimal? sc_rate { get; set; }
    }

    // DTOs/UploadCategoryDto.cs
    public class UploadCategoryDto
    {
        public string? CategoryCd { get; set; } = string.Empty;
        public string? CategoryName { get; set; } = string.Empty;
        // Add other fields if your procedure returns more columns
    }

    // DTOs/ClientFileDto.cs (for file list / get responses)
    public class ClientFileDto
    {
        public string? RefId { get; set; } = string.Empty;
        public string? FinancialYear { get; set; } = string.Empty;
        public string? CategoryCd { get; set; } = string.Empty;
        public string? file_path { get; set; } = string.Empty;
        public int? Sno { get; set; }
        public string? LinkName { get; set; } = string.Empty;
        public string? ContentType { get; set; } = string.Empty;
        public long? FileSizeInBytes { get; set; }
        public string? UserId { get; set; } = string.Empty;
        public byte[]? file_data { get; set; }
        public string? UserName { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string? EntryTime { get; set; } = string.Empty;
        //public IFormFile? File { get; set; }
    }
    public class ClientFileUploadRequest
    {
        public IFormFile? File { get; set; }
        public string? UserIp { get; set; } = string.Empty;

        public string? savedRefId { get; set; }
        public string? financialYear { get; set; }
        public string? categary_cd { get; set; }
        public string? user_id { get; set; }
        public string? user_name { get; set; }
        public int? Sno { get; set; }
        public string? nextCount { get; set; }
    }
    //public class ClientFileUploadModel
    //{
    //    public string? ref_id { get; set; }
    //    public string? financial_year { get; set; }
    //    public string? categary_cd { get; set; }
    //    public int? sno { get; set; }
    //    public string? link_name { get; set; }
    //    public byte[]? file_data { get; set; }
    //    public string? content_type { get; set; }
    //    public decimal? file_size_in_bytes { get; set; }
    //    public string? user_id { get; set; }
    //    public string? user_name { get; set; }
    //    public string? user_ip { get; set; }
    //    public string? action { get; set; }
    //}
    public class ClientFileDtoFinal
    {
        public string? ref_id { get; set; } = string.Empty;
        public string? FinancialYear { get; set; } = string.Empty;
        public string? categary_cd { get; set; } = string.Empty;
        public string? cat_name { get; set; } = string.Empty;
        public int? sno { get; set; }
        public string? link_name { get; set; } = string.Empty;
        public string? content_type  { get; set; } = string.Empty;
        public long? file_size_in_bytes { get; set; }
        //public string? UserId { get; set; } = string.Empty;
        //public string? UserName { get; set; } = string.Empty;
        //public string? UserIp { get; set; } = string.Empty;
        //public DateTime? EntryDate { get; set; }
        //public string? EntryTime { get; set; } = string.Empty;
    }

    // DTOs/ClientFileResponse.cs (for insert/update/delete output)
    public class ClientFileResponse
    {
        public int? Status { get; set; }
        public string? Message { get; set; } = string.Empty;
        public string? LinkName { get; set; } = string.Empty;
    }


    public class DeleteFileBody
    {
        public string? UserId { get; set; } = string.Empty;
        public string? UserName { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
    }

    public class ClientFileUploadModel
    {
        public string? ref_id { get; set; }
        public string? financial_year { get; set; }
        public string? categary_cd { get; set; }
        public int? sno { get; set; }
        public string? link_name { get; set; }
        public byte[]? file_data { get; set; }
        public string? content_type { get; set; }
        public decimal? file_size_in_bytes { get; set; }
        public string? user_id { get; set; }
        public string? user_name { get; set; }
        public string? user_ip { get; set; }
        public string? action { get; set; }
    }

    public class A_RejectClientRequest_Remark_Model
    {
        public string? ref_id { get; set; }
        public string? fin_year { get; set; }
        public string? requested_by_user_id { get; set; }
        public string? reject_remark { get; set; }
        public string? rejected_by_user_id { get; set; }
        public string? rejected_by_user_type { get; set; }
        public string? rejected_by_ip_address { get; set; }
        public DateTime? reject_date { get; set; }
        public string? reject_time { get; set; }
    }
    public class A_CreateUpdate_Avak_Model
    {
        public string? subject { get; set; }
        public string? Avak_category { get; set; }
        public DateTime? received_date { get; set; }
        public string? fixed_date { get; set; }
        public decimal? tender_amt { get; set; }
        public string? letter_no { get; set; }
        public DateTime? letter_date { get; set; }
        public string? caption_cd { get; set; }
        public string? total_pages { get; set; }
        public string? receiving_mode_code { get; set; }
        public string? letter_type_code { get; set; }
        public string? remarks { get; set; }
        public string? financial_year { get; set; }

        public string? client_cd { get; set; }
        public string? base_dept_code { get; set; }
        public string? office_code { get; set; }
        public string? office_level_code { get; set; }
        public string? district_code { get; set; }
        public string? section_code { get; set; }
        public string? client_prarup_code { get; set; }
        public string? client_name { get; set; }
        public string? client_address { get; set; }
        public string? client_city { get; set; }
        public DateTime? schedule_date { get; set; }
        public string? is_post_ro { get; set; }
        public string? ref_id { get; set; }
        public string? avak_ref_id { get; set; }
        public string? create_update_flag_name { get; set; }

        public string? entry_by_user_type_cd { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_by_section_cd { get; set; }

        public string? client_exist { get; set; }
        public DateTime? entry_date { get; set; }
        public string? entry_time { get; set; }
        public string? ip_address { get; set; }
    }
    public class A_Avak_getRecord_Model
    {
        public string? avak_ref_id { get; set; }
        public string? fin_year { get; set; }
    }
    public class Get_ClientRequest_Record_Model
    {
        public string? client_ref_id { get; set; }
        public string? fin_year { get; set; }
    }

    public class A_Avak_Forward_Model
    {
        public string? avak_ref_id_list { get; set; }
        public string? forward_to { get; set; }
        public string? forward_to_type_cd { get; set; }
        public DateTime? forward_date { get; set; }
        public string? forward_time { get; set; }
        public string? action_cd { get; set; }
        public string? status_reason_cd { get; set; }
        public string? financial_year { get; set; }
        public string? forward_by_section_cd { get; set; }
        public string? forward_to_section_cd { get; set; }
        public string? action_taken_by { get; set; }
        public string? action_taken_by_type_cd { get; set; }
        public string? remark { get; set; }
    }
    public class A_Avak_Action_Model
    {
        public string? avak_ref_id_list { get; set; }
        public DateTime? action_date { get; set; }
        public string? action_time { get; set; }
        public string? action_name { get; set; }
        public string? action_cd { get; set; }
        public string? action_reason_cd { get; set; }
        public string? financial_year { get; set; }
        public string? action_by_section_cd { get; set; }
        public string? action_taken_by_user_id { get; set; }
        public string? action_taken_by_type_cd { get; set; }
        public string? remark { get; set; }
        public string? ip_address { get; set; }
    }
    public class A_ForwardAdvt_Model
    {
        public string? avak_ref_id_list { get; set; }
        public string? advt_no_list { get; set; }
        public string? forward_to { get; set; }
        public string? forward_to_type_cd { get; set; }
        public DateTime? forward_date { get; set; }
        public string? forward_time { get; set; }
        public string? action_cd { get; set; }
        public string? status_reason_cd { get; set; }
        public string? financial_year { get; set; }
        public string? forward_by_section_cd { get; set; }
        public string? forward_to_section_cd { get; set; }
        public string? action_taken_by { get; set; }
        public string? action_taken_by_type_cd { get; set; }
        public string? remark { get; set; }
        public string? ip_address { get; set; }
    }

    public class MarkFileModel
    {
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? advt_no { get; set; }
        public DateTime? marking_date { get; set; }
        public string? remark { get; set; }
        public string? advt_status_cd { get; set; }
        public string? status_reason_cd { get; set; }
        public string? who_marked { get; set; }
        public string? forward_time { get; set; }
        public string? action_taken_by { get; set; }
        public string? action_done_fully { get; set; }
        public string? action_taken_by_type_cd { get; set; }
        public int? action_sno { get; set; }
    }
}
