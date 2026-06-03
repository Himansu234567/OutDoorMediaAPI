using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OutDoorMedia.Model.Entities.ODTransaction
{
    public class OutDoorCounterModel
    {
        public string? job_id { get; set; }
        public string? financial_year { get; set; }
        public string? action_by_section_cd { get; set; }
        public string? user_type_cd { get; set; }
        public string? forward_to_section_cd { get; set; }

        
        public string? client_ref_id { get; set; }
        public string? avak_ref_id { get; set; }
        public string? is_client_dpr { get; set; }
        public string ref_no { get; set; }
        public int? od_servicetype_id { get; set; }
        public string? subject { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ref_date { get; set; }
        public DateTime? receipt_date { get; set; }

        public string client_cd { get; set; }
        public string? client_name { get; set; }
        public string? office_address { get; set; }

        public string? Billing_client_cd { get; set; }
        public string? Billing_client_name { get; set; }
        public string? Billing_address { get; set; }
        public string? Billing_base_dept_code { get; set; }
        public string? Billing_office_level_code { get; set; }
        public string? Billing_office_code { get; set; }
        public string? Billing_officer_code { get; set; }
        public string? Billing_district_code { get; set; }
        public string? Billing_section_code { get; set; }
        public string? Billing_client_prarup_code { get; set; }

        public string? section_code { get; set; }
        public string? base_dept_code { get; set; }
        public string? office_level_code { get; set; }
        public string? office_code { get; set; }
        public string? officer_code { get; set; }
        public string? district_code { get; set; }

        public string? remarks { get; set; }
        public string? upload_doc_path { get; set; }

        //public string? commission_percentage { get; set; }
        //public decimal? commission_amount { get; set; }
        //public decimal? amount_with_commission { get; set; }
        //public string? gst_percentage { get; set; }
        //public decimal? gst_amount { get; set; }
        //public decimal? toatl_amount { get; set; }

        public string? ip_address { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? current_status { get; set; }
        public string? entry_user_name { get; set; }
        public string? action_name { get; set; }
        public string? entry_by_user_type_cd { get; set; }
        public string? modify_by_user_type_cd { get; set; }

        //public List<OutDoorCounterDetailModel> DetailList { get; set; }
    }


    public class OutDoorDBCounterModel
    {
        public string? job_id { get; set; }
        public string financial_year { get; set; }

        public string? client_ref_id { get; set; }
        public string? avak_ref_id { get; set; }
        public string? is_client_dpr { get; set; }
        public string ref_no { get; set; }
        public int? od_servicetype_id { get; set; }
        public string? subject { get; set; }
        public int? no_of_media_count { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ref_date { get; set; }
        public DateTime? receipt_date { get; set; }

        public string client_cd { get; set; }
        public string? client_name { get; set; }
        public string? office_address { get; set; }

        public string? Billing_client_cd { get; set; }
        public string? Billing_client_name { get; set; }
        public string? Billing_address { get; set; }
        public string? Billing_base_dept_code { get; set; }
        public string? Billing_office_level_code { get; set; }
        public string? Billing_office_code { get; set; }
        public string? Billing_officer_code { get; set; }
        public string? Billing_district_code { get; set; }
        public string? Billing_section_code { get; set; }
        public string? Billing_client_prarup_code { get; set; }
        public string? entry_by_user_type_cd { get; set; }
        public string? modify_by_user_type_cd { get; set; }

        public string? section_code { get; set; }
        public string? base_dept_code { get; set; }
        public string? office_level_code { get; set; }
        public string? office_code { get; set; }
        public string? officer_code { get; set; }
        public string? district_code { get; set; }

        public string? remarks { get; set; }
        public string? upload_doc_path { get; set; }

        //public string? commission_percentage { get; set; }
        //public decimal? commission_amount { get; set; }
        //public decimal? amount_with_commission { get; set; }
        //public string? gst_percentage { get; set; }
        //public decimal? gst_amount { get; set; }
        //public decimal? toatl_amount { get; set; }

        public string? ip_address { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_user_name { get; set; }
        public string? action_by_section_cd { get; set; }
        public string? user_type_cd { get; set; }
        public string? forward_to_section_cd { get; set; }

        //public List<OutDoorCounterDetailModel> DetailList { get; set; }
    }



    public class OutDoorBusCounterModel
    {
        public string? job_id { get; set; }
        public string financial_year { get; set; }

        public string? client_ref_id { get; set; }
        public string? avak_ref_id { get; set; }
        public string? is_client_dpr { get; set; }
        public string ref_no { get; set; }
        public int? od_servicetype_id { get; set; }
        public string? subject { get; set; }
        public int? no_of_bus { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ref_date { get; set; }
        public DateTime? receipt_date { get; set; }

        public string client_cd { get; set; }
        public string? client_name { get; set; }
        public string? office_address { get; set; }

        public string? Billing_client_cd { get; set; }
        public string? Billing_client_name { get; set; }
        public string? Billing_address { get; set; }
        public string? Billing_base_dept_code { get; set; }
        public string? Billing_office_level_code { get; set; }
        public string? Billing_office_code { get; set; }
        public string? Billing_district_code { get; set; }
        public string? Billing_section_code { get; set; }
        public string? Billing_client_prarup_code { get; set; }

        public string? section_code { get; set; }
        public string? base_dept_code { get; set; }
        public string? office_level_code { get; set; }
        public string? office_code { get; set; }
        public string? district_code { get; set; }

        public string? remarks { get; set; }
        public string? upload_doc_path { get; set; }

        //public string? commission_percentage { get; set; }
        //public decimal? commission_amount { get; set; }
        //public decimal? amount_with_commission { get; set; }
        //public string? gst_percentage { get; set; }
        //public decimal? gst_amount { get; set; }
        //public decimal? toatl_amount { get; set; }

        public string? ip_address { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_user_name { get; set; }
      

        //public List<OutDoorCounterDetailModel> DetailList { get; set; }
    }


    public class OutDoorCounterDetailModel
    {
        public int? display_board_id { get; set; }
        public string? description { get; set; }
        public int? media_unit_count { get; set; }
        public decimal? rate_per_unit { get; set; }
        public decimal? amount { get; set; }
    }
    public class ODMJobAllocationModel
    {
        public int? main_id { get; set; }
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        //public int ro_no { get; set; }
        public string? wo_subject { get; set; }
        public string? dpr_job_ref_no { get; set; }
        //public string wo_no { get; set; }
        public DateTime? wo_date { get; set; }

        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? client_cd { get; set; }
        public string? Billing_Client_cd { get; set; }
        public string? Billing_office_code { get; set; }
        public string? client_grp_cd { get; set; }
        public int? od_servicetype_id { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public float? Commision_Percentage { get; set; }
        public decimal? commission_amount { get; set; }
        public decimal? amount_with_commission { get; set; }
        public string? gst_percentage { get; set; }
        public decimal? gst_amount { get; set; }
        public decimal? toatl_amount { get; set; }

        public string? entry_ip_address { get; set; }
        //public DateTime entry_date { get; set; }
        //public string entry_time { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }

        public List<ODMJobAllocationSubModel> DetailList { get; set; }
    }

    public class ODMJobAllocationSubModel
    {
        public int? main_id { get; set; }
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        //public int ro_no { get; set; }
        //public string wo_no { get; set; }
        public DateTime? wo_date { get; set; }
        public string? dpr_job_ref_no { get; set; }

        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? vendor_cate_id { get; set; }
        public string? vendor_cate { get; set; }

        public int? display_board_id { get; set; }
        public string? description { get; set; }
        public decimal? rate { get; set; }
        public int? media_unit_count { get; set; }
        public int? no_of_spot { get; set; }
        public decimal? total_rate { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public string? entry_ip_address { get; set; }
        
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }
    }


    public class ODMLVJobAllocationModel
    {
        
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        //public int ro_no { get; set; }
        public string? wo_subject { get; set; }
        public string? dpr_job_ref_no { get; set; }
        public string? wo_no { get; set; }
        public DateTime? wo_date { get; set; }

        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? client_cd { get; set; }
        public string? Billing_Client_cd { get; set; }
        public string? Billing_office_code { get; set; }
        public string? client_grp_cd { get; set; }
        public int? od_servicetype_id { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public float? Commision_Percentage { get; set; }
        public decimal? commission_amount { get; set; }
        public decimal? amount_with_commission { get; set; }
        public string? gst_percentage { get; set; }
        public decimal? gst_amount { get; set; }
        public decimal? toatl_amount { get; set; }

        public string? entry_ip_address { get; set; }
        //public DateTime entry_date { get; set; }
        //public string entry_time { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }

        public List<ODMLVJobAllocationSubModel>? DetailList { get; set; }
    }

    public class ODMLVJobAllocationSubModel
    {
        public int? allocation_id { get; set; }
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        //public int ro_no { get; set; }
        public string? wo_no { get; set; }
        public DateTime? wo_date { get; set; }
        public string? dpr_job_ref_no { get; set; }

        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? vendor_cate_id { get; set; }
        public string? vendor_cate { get; set; }

        public int? led_vehicle_id { get; set; }
        public string? description { get; set; }
        public decimal? rate { get; set; }
        public int? no_of_vehicle { get; set; }
        public int? no_of_programme { get; set; }
        public decimal? total_rate { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public string? entry_ip_address { get; set; }

        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }
    }
    public class FileUploadModel
    {
        public int? sno { get; set; }
        public Guid? id { get; set; }
        public byte[]? file_data { get; set; }
        public decimal? file_size_in_bytes { get; set; }
        public string? content_type { get; set; }
        public string? financial_year { get; set; }
        public string? categary_cd { get; set; }
        public string? file_desc { get; set; }
        public string? link_name { get; set; }
        public string? file_path { get; set; }
        public string? enable_status { get; set; }
    }
    public class SBJobAllocationRequest
    {
        public int? MainId { get; set; }

        public string? FinancialYear { get; set; }
        public string? AvakRefId { get; set; }
        public string? JobNo { get; set; }

        public string?  WoSubject { get; set; }
        public string?  DprJobRefNo { get; set; }
        public DateTime? WoDate { get; set; }

        public string? ClientCd { get; set; }
        public string? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? BillingClientCd { get; set; }
        public string? BillingOfficeCode { get; set; }
        public string? ClientGrpCd { get; set; }
        public int? OdServiceTypeId { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public decimal? PrintingAmount { get; set; }
        public float? CommisionPercentage { get; set; }
        public decimal? CommissionAmount { get; set; }
        public decimal? AmountWithCommission { get; set; }
        public string? GstPercentage { get; set; }
        public decimal? GstAmount { get; set; }
        public decimal? ToatlAmount { get; set; }

        public string? EntryIpAddress { get; set; }
        public string? EntryByUserId { get; set; }
        public string? EntryByUsername { get; set; }

        public List<SBJobAllocationSubRequest> DetailList { get; set; }
    }
    public class SBJobAllocationSubRequest
    {
        public string? FinancialYear { get; set; }
        public string? AvakRefId { get; set; }
        public string? JobNo { get; set; }

        public int? RoNo { get; set; }
        public string? WoNo { get; set; }
        public DateTime? WoDate { get; set; }
        public string? DprJobRefNo { get; set; }

        public string? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCateId { get; set; }
        public string? VendorCate { get; set; }

        public int? ScrollerBoardId { get; set; }
        public string? Description { get; set; }

        public decimal? Rate { get; set; }
        public int? MediaUnitCount { get; set; }
        public int? NoOfBoard { get; set; }

        public int? AreaUnit { get; set; }
        public decimal? TotalRate { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? EntryIpAddress { get; set; }
        public string? EntryByUserId { get; set; }
        public string? EntryByUsername { get; set; }
    }



    public class ODMSBJobAllocationModel
    {
        public int? main_id { get; set; }

        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        public string? ro_no { get; set; }

        public string? wo_subject { get; set; }
        public string? dpr_job_ref_no { get; set; }
        public string? wo_no { get; set; }
        public DateTime? wo_date { get; set; }

        public string? client_cd { get; set; }
        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
                     
        public string? Billing_Client_cd { get; set; }
        public string? Billing_office_code { get; set; }
        public string? client_grp_cd { get; set; }

        public int? od_servicetype_id { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public decimal? printing_amount { get; set; }
        public double? Commision_Percentage { get; set; }
        public decimal? commission_amount { get; set; }
        public decimal? amount_with_commission { get; set; }

        public string? gst_percentage { get; set; }
        public decimal? gst_amount { get; set; }
        public decimal? toatl_amount { get; set; }

        public decimal? total_printing_area { get; set; }

        public string? entry_ip_address { get; set; }
        public DateTime? entry_date { get; set; }
        public string? entry_time { get; set; }

        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }

        public DateTime? modify_date { get; set; }
        public string? modify_time { get; set; }

        public string? modify_ip_address { get; set; }
        public string? modify_by_user_id { get; set; }
        public string? modify_by_username { get; set; }

        // ✅ Mapping
        public List<ODMSBJobAllocationSubModel> DetailList { get; set; } = new();
    }

    public class ODMSBJobAllocationSubModel
    {
        public int? sub_id { get; set; }
        public int? main_id { get; set; }

        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        public string? ro_no { get; set; }

        public string? wo_no { get; set; }
        public DateTime? wo_date { get; set; }
        public string? dpr_job_ref_no { get; set; }

        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }

        public int? vendor_cate_id { get; set; }
        public string? vendor_cate { get; set; }

        public int? scroller_board_id { get; set; }
        public string? description { get; set; }

        public decimal? rate { get; set; }
        public decimal? media_unit_count { get; set; }
        public decimal? no_of_board { get; set; }

        public decimal? total_area { get; set; }
        public string? area_unit { get; set; }
        public decimal? total_rate { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public string? entry_ip_address { get; set; }
        public DateTime? entry_date { get; set; }
        public string? entry_time { get; set; }

        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }
    }



    public class BusJobAllocationRequest
    {
        public int? main_id { get; set; }

        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        public string? wo_subject { get; set; }
        public string? dpr_job_ref_no { get; set; }
        public DateTime? wo_date { get; set; }

        public string? client_cd { get; set; }
        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? Billing_Client_cd { get; set; }
        public string? Billing_office_code { get; set; }
        public string? client_grp_cd { get; set; }
        public int? od_servicetype_id { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public double? Commision_Percentage { get; set; }
        public decimal? commission_amount { get; set; }
        public decimal? amount_with_commission { get; set; }
        public string? gst_percentage { get; set; }
        public decimal? gst_amount { get; set; }
        public decimal? toatl_amount { get; set; }

        public string? entry_ip_address { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }

        public List<BusJobSubDto> SubList { get; set; }
        public List<BusFlexDto> FlexList { get; set; }
    }

    public class BusJobSubDto
    {
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        public int? ro_no { get; set; }
        public string? wo_no { get; set; }
        public DateTime? wo_date { get; set; }
        public string? dpr_job_ref_no { get; set; }
        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? vendor_cate_id { get; set; }
        public string? vendor_cate { get; set; }
        public int? bus_id { get; set; }
        public string? description { get; set; }
        public decimal? rate_per_sqft { get; set; }
        public decimal? total_rate { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public string? entry_ip_address { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }
    }
    public class BusFlexDto
    {
        public string? avak_ref_id { get; set; }
        public string? H_RequestId { get; set; }
        public string? financial_year { get; set; }
        public string? agency_id { get; set; }
                     
        public string? flex_design_id { get; set; }
        public string? flex_subject { get; set; }
        public string? flexRate_id { get; set; }
        public string? flex_work_text { get; set; }
        public string? frequency_text { get; set; }
        public string? flex_gsm_text { get; set; }

        public DateTime? occupied_from_date { get; set; }
        public DateTime? occupied_to_date { get; set; }

        public int? size_height { get; set; }
        public int? size_width { get; set; }

        public decimal? rate_per_sqft { get; set; }
        public decimal? total_area { get; set; }
        public decimal? FlexRate { get; set; }

        public decimal? cgst_percentage { get; set; }
        public decimal? igst_percentage { get; set; }
        public decimal? cgst_amount { get; set; }
        public decimal? igst_amount { get; set; }

        public decimal? FlexTotalRate_incl_tax { get; set; }

        public string? design_path { get; set; }
        public string? remark { get; set; }
                     
        public string? current_status { get; set; }
        public string? notesheet_status { get; set; }
        public string? approve_status { get; set; }
                     
        public string? wo_status { get; set; }
        public string? delete_status { get; set; }
        public string? cancel_status { get; set; }
        public string? voucher_no { get; set; }
        public string? wo_approve_status { get; set; }
                     
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }
        public string? ip_address { get; set; }
    }

    // DTO / Model for incoming data in Step 1 (multi-row insert via TVP)
    public class JobAllocationSubDetail
    {
        public string? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCateId { get; set; } = "NA";
        public string? VendorCate { get; set; } = "NA";
        public int? LedVehicleId { get; set; }
        public string? Description { get; set; }
        public decimal? Rate { get; set; }
        public int? NoOfVehicle { get; set; }
        public int? NoOfProgramme { get; set; }
        public decimal? TotalRate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }



    // Request model for Step 2 - Allocate
    public class JobAllocationAllocateRequest
    {
        public string? FinancialYear { get; set; }
        public string? AvakRefId { get; set; }
        public string? JobNo { get; set; }
        public string? WoSubject { get; set; }
        public string? ClientCd { get; set; }
        public string? BillingClientCd { get; set; }
        public string? BillingOfficeCode { get; set; }
        public string? ClientGrpCd { get; set; }
        public int OdServiceTypeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public double? CommissionPercentage { get; set; }
        public string? GstPercentage { get; set; }  // e.g. "18", "5"
        public string? EntryIpAddress { get; set; }
        public string? EntryByUserId { get; set; }
        public string? EntryByUsername { get; set; }
    }

    // Simple response model
    public class ApiResponse
    {
        public bool? Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }

    public class NotesheetRequest
    {
        public string? FinancialYear { get; set; }
        public string? AvakRefId { get; set; }
        public string? JobNo { get; set; }
        public string? NotesheetByUserId { get; set; }
        public string? NotesheetByUsername { get; set; }
        public string? NotesheetByIp { get; set; }
        public List<JobAllocationSubDetail> Details { get; set; } = new List<JobAllocationSubDetail>();
    }
    public class NotesheetProcessSummary
    {
        public int? RecordsRemovedToHistory { get; set; }
        public int? RecordsAdded { get; set; }
        public int? RecordsWithNotesheetY { get; set; }
    }

    public class ApproveLedVehicleRequest
    {
        public string? FinancialYear { get; set; } = string.Empty;
        public string? AvakRefId { get; set; } = string.Empty;
        public string? JobNo { get; set; } = string.Empty;
        public string? ApprovalAction { get; set; } = string.Empty; // "A" or "R"
        public string? ApprovedByUserId { get; set; } = string.Empty;
        public string? ApprovedByUsername { get; set; } = string.Empty;
        public string? ApprovedByIp { get; set; } = string.Empty;
    }
    public class ApproveLedVehicleResponse
    {
        public string? ActionPerformed { get; set; } = string.Empty;
        public int? RecordsUpdated { get; set; }
        public string? FinancialYear { get; set; } = string.Empty;
        public string? AvakRefId { get; set; } = string.Empty;
        public string? JobNo { get; set; } = string.Empty;
    }


    public class ApproveDBRequest
    {
        public string? FinancialYear { get; set; } = string.Empty;
        public string? AvakRefId { get; set; } = string.Empty;
        public string? JobNo { get; set; } = string.Empty;
        public string? ApprovalAction { get; set; } = string.Empty; // "A" or "R"
        public string? ApprovedByUserId { get; set; } = string.Empty;
        public string? ApprovedByUsername { get; set; } = string.Empty;
        public string? ApprovedByIp { get; set; } = string.Empty;
    }
    public class ApproveDBResponse
    {
        public string? ActionPerformed { get; set; } = string.Empty;
        public int? RecordsUpdated { get; set; }
        public string? FinancialYear { get; set; } = string.Empty;
        public string? AvakRefId { get; set; } = string.Empty;
        public string? JobNo { get; set; } = string.Empty;
    }

    // DTOs/JobAllocationDbDetailDto.cs (single row in Details list)
    public class JobAllocationDbDetailDto
    {
        public string? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCateId { get; set; }
        public string? VendorCate { get; set; }

        public int? DisplayBoardId { get; set; }           // ← this replaces LedVehicleId

        public string? Description { get; set; }
        public decimal? Rate { get; set; }
        public int? MediaUnitCount { get; set; }
        public int? NoOfSpot { get; set; }
        public decimal? TotalRate { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? IsPostRo { get; set; }
    }

    // DTOs/JobAllocationDbSaveRequest.cs (full request body)
    public class JobAllocationDbSaveRequest
    {
        public string FinancialYear { get; set; } = string.Empty;
        public string AvakRefId { get; set; } = string.Empty;
        public string JobNo { get; set; } = string.Empty;
        public DateTime? WoDate { get; set; }
        public string? DprJobRefNo { get; set; }

        public string EntryIpAddress { get; set; } = string.Empty;
        public string EntryByUserId { get; set; } = string.Empty;
        public string EntryByUsername { get; set; } = string.Empty;

        public List<JobAllocationDbDetailDto> Details { get; set; } = new();
    }

    public class JobAllocationDbSubDetail
    {
        public string? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCateId { get; set; }
        public string? VendorCate { get; set; }

        public int? DisplayBoardId { get; set; }           // ← replaces LedVehicleId

        public string? Description { get; set; }
        public decimal? Rate { get; set; }
        public int? MediaUnitCount { get; set; }
        public int? NoOfSpot { get; set; }
        public decimal? TotalRate { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? IsPostRo { get; set; }
    }

    // DTOs/NotesheetDbRequest.cs (full request body)
    public class NotesheetDbRequest
    {
        public string FinancialYear { get; set; } = string.Empty;
        public string AvakRefId { get; set; } = string.Empty;
        public string JobNo { get; set; } = string.Empty;

        public string NotesheetByUserId { get; set; } = string.Empty;
        public string? NotesheetByUsername { get; set; }
        public string? NotesheetByIp { get; set; }

        public List<JobAllocationDbSubDetail> Details { get; set; } = new();
    }
    public class JobAllocationSaveRequest
    {
        public string? FinancialYear { get; set; }
        public string? AvakRefId { get; set; }
        public string? JobNo { get; set; }
        public string? rate_type { get; set; }
        public string? duration { get; set; }
        public string? DprJobRefNo { get; set; }
        public DateTime? WoDate { get; set; }

        public string? WoSubject { get; set; }
        public string? ClientCd { get; set; }
        public string? BillingClientCd { get; set; }
        public string? BillingOfficeCode { get; set; }
        public string? ClientGrpCd { get; set; }
        public int OdServicetypeId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal CommisionPercentage { get; set; }
        public string? sgst_percentage { get; set; }
        public string? cgst_percentage { get; set; }

        public string? EntryIpAddress { get; set; }
        public string? EntryByUserId { get; set; }
        public string? EntryByUsername { get; set; }

        public List<JobAllocationSubDetail> Details { get; set; } = new();
    }


    public class ODMForwardRequest
    {
        public string avak_ref_id_list { get; set; }
        public string job_id_list { get; set; }
        public string forward_to { get; set; }
        public string forward_to_type_cd { get; set; }
        public DateTime forward_date { get; set; }
        public string forward_time { get; set; }
        public string action_cd { get; set; }
        public string status_reason_cd { get; set; }
        public string financial_year { get; set; }
        public string forward_by_section_cd { get; set; }
        public string forward_to_section_cd { get; set; }
        public string action_taken_by { get; set; }
        public string action_taken_by_type_cd { get; set; }
        public string? remark { get; set; }
    }

    public class ODMDbForwardRequest
    {
        public string avak_ref_id_list { get; set; }
        public string job_id_list { get; set; }
        public string forward_to { get; set; }
        public string forward_to_type_cd { get; set; }
        public DateTime forward_date { get; set; }
        public string forward_time { get; set; }
        public string action_cd { get; set; }
        public string status_reason_cd { get; set; }
        public string financial_year { get; set; }
        public string forward_by_section_cd { get; set; }
        public string forward_to_section_cd { get; set; }
        public string action_taken_by { get; set; }
        public string action_taken_by_type_cd { get; set; }
        public string remark { get; set; }
        public string ip_address { get; set; }
    }

    public class AllocateVendorRequest
    {
        public string avak_ref_id { get; set; }
        public string job_id { get; set; }
        public string action_cd { get; set; }
        public string action_name { get; set; }
        public string status_reason_cd { get; set; }
        public DateTime forward_date { get; set; }
        public string forward_time { get; set; }
        public string who_done { get; set; }
        public string financial_year { get; set; }
        public string action_done_fully { get; set; }
        public string action_by_section_cd { get; set; }
        public string action_taken_by { get; set; }
        public string action_taken_by_type_cd { get; set; }
        public string remark { get; set; }
    }

    public class AllocateDBVendorRequest
    {
        public string avak_ref_id { get; set; }
        public string job_id { get; set; }
        public string action_cd { get; set; }
        public string action_name { get; set; }
        public string status_reason_cd { get; set; }
        public DateTime forward_date { get; set; }
        public string forward_time { get; set; }
        public string who_done { get; set; }
        public string financial_year { get; set; }
        public string action_done_fully { get; set; }
        public string action_by_section_cd { get; set; }
        public string action_taken_by { get; set; }
        public string action_taken_by_type_cd { get; set; }
        public string remark { get; set; }
    }

    public class JobAllocationApproveRequest
    {
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string job_no { get; set; }
        public string ro_no_list { get; set; }

        public string approval_action { get; set; }
        public string approved_by_user_id { get; set; }
        public string approved_by_username { get; set; }
        public string approved_by_ip { get; set; }

        public string action_cd { get; set; }
        public string status_reason_cd { get; set; }
        public string action_name { get; set; }
        public string remark { get; set; }

        public string approved_by_type_cd { get; set; }
        public string approved_by_section_cd { get; set; }
    }

    public class DBJobAllocationApproveRequest
    {
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string job_no { get; set; }
        public string ro_no_list { get; set; }

        public string approval_action { get; set; }
        public string approved_by_user_id { get; set; }
        public string approved_by_username { get; set; }
        public string approved_by_ip { get; set; }

        public string action_cd { get; set; }
        public string status_reason_cd { get; set; }
        public string action_name { get; set; }
        public string remark { get; set; }

        public string approved_by_type_cd { get; set; }
        public string approved_by_section_cd { get; set; }
    }
    public class JobAllocationApproveResponse
    {
        public string ActionPerformed { get; set; }
        public int RecordsUpdated { get; set; }
        public string FinancialYear { get; set; }
        public string AvakRefId { get; set; }
        public string JobNo { get; set; }
    }
    public class JobAllocationSubModel
    {
        public string vendor_id { get; set; }
        public string vendor_name { get; set; }
        public string vendor_cate_id { get; set; }
        public string vendor_cate { get; set; }
        public string led_vehicle_id { get; set; }

        public string description { get; set; }

        public decimal rate { get; set; }
        public int no_of_vehicle { get; set; }
        public int no_of_programme { get; set; }

        public decimal total_rate { get; set; }

        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
    }
    public class JobAllocationNotesheetRequest
    {
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string job_no { get; set; }

        public string notesheet_by_user_id { get; set; }
        public string notesheet_by_username { get; set; }
        public string notesheet_by_ip { get; set; }

        public string action_done_fully { get; set; }
        public string action_cd { get; set; }
        public string action_name { get; set; }
        public string status_reason_cd { get; set; }

        public string notesheet_by_section_cd { get; set; }
        public string notesheet_by_type_cd { get; set; }

        public string remark { get; set; }

        public List<JobAllocationSubModel> NewDetailList { get; set; }
    }

    public class DBJobAllocationNotesheetRequest
    {
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string job_no { get; set; }

        public string notesheet_by_user_id { get; set; }
        public string notesheet_by_username { get; set; }
        public string notesheet_by_ip { get; set; }

        public string action_done_fully { get; set; }
        public string action_cd { get; set; }
        public string action_name { get; set; }
        public string status_reason_cd { get; set; }

        public string notesheet_by_section_cd { get; set; }
        public string notesheet_by_type_cd { get; set; }

        public string remark { get; set; }

        public List<ODMDBJobAllocationSubModel> NewDetailList { get; set; }
    }
    public class GenerateRORequest
    {
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string job_no { get; set; }

        public string wo_subject { get; set; }

        public string client_cd { get; set; }
        public string Billing_Client_cd { get; set; }
        public string Billing_office_code { get; set; }
        public string client_grp_cd { get; set; }

        public int od_servicetype_id { get; set; }

        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }

        public double Commision_Percentage { get; set; }

        public string gst_percentage { get; set; }

        public string entry_ip_address { get; set; }
        public string entry_by_user_id { get; set; }
        public string entry_by_username { get; set; }

        public string ro_no_list { get; set; }

        public string action_cd { get; set; }
        public string action_name { get; set; }
        public string status_reason_cd { get; set; }

        public string remark { get; set; }

        public string entry_by_section_cd { get; set; }
        public string entry_by_type_cd { get; set; }
    }

    public class GenerateDBRORequest
    {
        public string financial_year { get; set; }
        public string avak_ref_id { get; set; }
        public string job_no { get; set; }

        public string wo_subject { get; set; }

        public string client_cd { get; set; }
        public string Billing_Client_cd { get; set; }
        public string Billing_office_code { get; set; }
        public string client_grp_cd { get; set; }

        public int od_servicetype_id { get; set; }

        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }

        public double Commision_Percentage { get; set; }

        public string gst_percentage { get; set; }

        public string entry_ip_address { get; set; }
        public string entry_by_user_id { get; set; }
        public string entry_by_username { get; set; }

        public string ro_no_list { get; set; }

        public string action_cd { get; set; }
        public string action_name { get; set; }
        public string status_reason_cd { get; set; }

        public string remark { get; set; }

        public string entry_by_section_cd { get; set; }
        public string entry_by_type_cd { get; set; }
    }
    public class GenerateROResponse
    {
        public int Vendors_Allocated { get; set; }
    }
    public class ODMDBJobAllocationRequest
    {
        public string? financial_year { get; set; }
        public string? avak_ref_id { get; set; }
        public string? job_no { get; set; }
        public string? dpr_job_ref_no { get; set; }
        public DateTime? wo_date { get; set; }

        public string? wo_subject { get; set; }
        public string? client_cd { get; set; }
        public string? Billing_Client_cd { get; set; }
        public string? Billing_office_code { get; set; }
        public string? client_grp_cd { get; set; }
        public int? od_servicetype_id { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public double? Commision_Percentage { get; set; }
        public string? gst_percentage { get; set; }

        public string? entry_ip_address { get; set; }
        public string? entry_by_user_id { get; set; }
        public string? entry_by_username { get; set; }

        public List<ODMDBJobAllocationSubModel> DetailList { get; set; }
    }
    public class ODMDBJobAllocationSubModel
    {
        public string? vendor_id { get; set; }
        public string? vendor_name { get; set; }
        public string? vendor_cate_id { get; set; }
        public string? vendor_cate { get; set; }

        public int? display_board_id { get; set; }
        public string? description { get; set; }
        public decimal? rate { get; set; }
        public int? media_unit_count { get; set; }
        public int? no_of_spot { get; set; }
        public decimal? total_rate { get; set; }

        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
    }

    public class ODM_LV_RateParameterRequest
    {
        public string? tender_cate_cd { get; set; }
        public string? tender_type_id { get; set; }
        public string? tender_id { get; set; }
        public int? work_type_id { get; set; }
        public string? work_detail_id { get; set; }
        public string? param { get; set; } = "search";
        public string? search_param { get; set; }

        public string? flag { get; set; }     // NEW
        public string? STATUS { get; set; }   // NEW
    }
    public class ODM_LV_SelectRateRequest
    {
        public string tender_cate_id { get; set; }
        public string work_type_cd { get; set; }
        public string work_cd { get; set; }
        public string? rate_duration_id { get; set; }

    }

    public class HoardingAvailabilityRequest
    {
        public string AgencyID { get; set; }
        public string DurationType { get; set; } = "M";
        public string? DurationId { get; set; }
        public string? VehicleId { get; set; }
        public string? work_cd { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        
    }

}
