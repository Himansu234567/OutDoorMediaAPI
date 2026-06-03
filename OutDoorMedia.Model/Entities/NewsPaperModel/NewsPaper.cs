using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Model.Entities.NewsPaperModel
{
    public class NewsPaper
    {
    }
    // DTOs/NewspaperDto.cs

    // DTOs/NpProfileRequestDto.cs
    public class NpProfileRequestDto
    {
        public string? UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? EmailId { get; set; }
        public string? LandlineNo { get; set; }
        public string? StdCode { get; set; }
        public string? FaxNo { get; set; }
        public string? Address { get; set; }
        public string? ContactNo { get; set; }
        public string? NpAddr1 { get; set; }
        public string? NpAddr2 { get; set; }
        public string? StateText { get; set; }
        public string? StateCode { get; set; }
        public string? NpCity { get; set; }
        public string? NpCityText { get; set; }
        public string? NpPostalCd { get; set; }
        public string? IpAddress { get; set; }
        public string? ByUserId { get; set; }
        public string? ByUserName { get; set; }
    }
    public class NewspaperDto
    {
        public string? NpCd { get; set; } = string.Empty;
        public string? NpName { get; set; } = string.Empty;
        public string? Edition { get; set; } = string.Empty;
        public string? Type { get; set; } = string.Empty;
        public string? LanguageId { get; set; } = string.Empty;
        public string? Language { get; set; } = string.Empty;
        public string? Status { get; set; } = string.Empty;
        public string? RniRegNo { get; set; } = string.Empty;
        public string? BankAcountNo { get; set; } = string.Empty;
        public string? BankName { get; set; } = string.Empty;
        public string? IfscCode { get; set; } = string.Empty;
        public int? DisplayOrder { get; set; }
        public string? WhoCreated { get; set; } = string.Empty;
        public bool? IsEligibleForGst { get; set; }
        public bool? IsGstVerifiedByAdmin { get; set; }
        public string? Contact { get; set; } = string.Empty;
        public string? Desn { get; set; } = string.Empty;
        public string? NpAddr1 { get; set; } = string.Empty;
        public string? NpAddr2 { get; set; } = string.Empty;
        public string? NpAddr3 { get; set; } = string.Empty;
        public string? NpState { get; set; } = string.Empty;
        public string? NpStateText { get; set; } = string.Empty;
        public string? NpCity { get; set; } = string.Empty;
        public string? NpCityText { get; set; } = string.Empty;
        public string? NpPostalCd { get; set; } = string.Empty;
        public string? NpPhone { get; set; } = string.Empty;
        public decimal? Yropbal { get; set; }
        public decimal? Commperc { get; set; }
        public string? Npname { get; set; } = string.Empty;
        public string? GstLegalName { get; set; } = string.Empty;
        public string? GstNumber { get; set; } = string.Empty;
        public string? GstStateId { get; set; } = string.Empty;
        public string? GstStateText { get; set; } = string.Empty;
        public DateTime? GstDateOfRegistration { get; set; }
        public string? GstTaxpayerType { get; set; } = string.Empty;
        public string? GstTradeName { get; set; } = string.Empty;
        public DateTime? GstDateOfIssue { get; set; }
        public string? StateCode { get; set; } = string.Empty;
        public string? DistrictCode { get; set; } = string.Empty;
        public string? StateText { get; set; } = string.Empty;
        public string? DistrictText { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string? EntryTime { get; set; } = string.Empty;
        public string? IpAddress { get; set; } = string.Empty;
        public string? EntryByUserId { get; set; } = string.Empty;
        public string? EntryByUserName { get; set; } = string.Empty;
        public DateTime? ModifyDate { get; set; }
        public string? ModifyTime { get; set; } = string.Empty;
        public string? ModifyIpAddress { get; set; } = string.Empty;
        public string? ModifyByUserId { get; set; } = string.Empty;
        public string? ModifyByUserName { get; set; } = string.Empty;
        public string? NpInfo { get; set; } = string.Empty;
    }

    // DTOs/NpUserWithNewspaperDto.cs
    public class NpUserWithNewspaperDto
    {
        public string? UserId { get; set; } = string.Empty;
        public string? ContactNo { get; set; } = string.Empty;
        public string? NpCd { get; set; } = string.Empty;
        public string? UserName { get; set; } = string.Empty;
        public string? StdCode { get; set; } = string.Empty;
        public string? LandlineNo { get; set; } = string.Empty;
        public string? EmailId { get; set; } = string.Empty;
        public string? FaxNo { get; set; } = string.Empty;
        public string? LoginAddr { get; set; } = string.Empty;
        public string? Status { get; set; } = string.Empty;
        public string? DistrictText { get; set; } = string.Empty;
        public string? DistrictCode { get; set; } = string.Empty;
        public string? StateText { get; set; } = string.Empty;
        public string? StateCode { get; set; } = string.Empty;
        public string? NpName { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
    }

    // DTOs/NpProfileResponse.cs
    public class NpProfileResponse
    {
        public int? Status { get; set; }
        public string? Message { get; set; } = string.Empty;
    }


    // DTOs/NoticeDto.cs
    public class NoticeDto
    {
        public int? Sno { get; set; }
        public string? Information { get; set; } = string.Empty;
        public string? NoticeForUserType { get; set; } = string.Empty;
        public string? IsActive { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? EntryDate { get; set; } = string.Empty; // formatted dd/MM/yyyy
    }
    // DTOs/ApiResponse.cs (your common response wrapper)
    public class ApiResponse<T>
    {
        public bool? Success { get; set; }
        public int? Count { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool? Fake { get; set; } // for fake endpoint
    }

    // DTOs/NpBankDetailDto.cs (for response / get)
    public class NpBankDetailDto
    {
        public string? UserId { get; set; } = string.Empty;
        public string? NpCd { get; set; } = string.Empty;
        public string? BankName { get; set; } = string.Empty;
        public string? AccountNo { get; set; } = string.Empty;
        public string? AccountHolderName { get; set; } = string.Empty;
        public string? IfscCode { get; set; } = string.Empty;
        public string? MicrCode { get; set; } = string.Empty;
        public string? Status { get; set; } = string.Empty;
        public string? District { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? BranchName { get; set; } = string.Empty;
        public string? IpAddress { get; set; } = string.Empty;
        public string? ByUserId { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
        public string? ByUserName { get; set; } = string.Empty;
    }

    // DTOs/NpBankDetailResponse.cs (for insert/update output)
    public class NpBankDetailResponse
    {
        public int? Status { get; set; }
        public string? Message { get; set; } = string.Empty;
    }

    // DTOs/NpBankSubDetailDto.cs (for response data)
    public class NpBankSubDetailDto
    {
        public string? UserId { get; set; } = string.Empty;
        public string? NpCd { get; set; } = string.Empty;
        public string? CateCd { get; set; } = string.Empty;
        public string? TaxNo { get; set; } = string.Empty;
        public int? MaxSno { get; set; }
        public string? IpAddress { get; set; } = string.Empty;
        // Add other fields returned by your procedure if any
    }

    // DTOs/NpBankSubDetailResponse.cs (for final API response)
    public class NpBankSubDetailResponse
    {
        public bool? Success { get; set; }
        public string? Action { get; set; } = string.Empty;
        public List<NpBankSubDetailDto> Data { get; set; } = new();
        public string? Message { get; set; } = string.Empty;
    }

    public class NpBankSubDetailRequest
    {
        public string? Action { get; set; }
        public string? UserId { get; set; }
        public string? NpCd { get; set; }
        public string? CateCd { get; set; }
        public string? TaxNo { get; set; }
        public int? MaxSno { get; set; }
        public string? IpAddress { get; set; }
    }

    // DTOs/GstDetailDto.cs (for response / get)
    public class GstDetailDto
    {
        public string? UserId { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
        public string? GstLegalName { get; set; } = string.Empty;
        public string? GstNumber { get; set; } = string.Empty;
        public string? GstStateId { get; set; } = string.Empty;
        public string? GstStateText { get; set; } = string.Empty;
        public DateTime? GstDateOfRegistration { get; set; }
        public string? GstTaxpayerType { get; set; } = string.Empty;
        public bool? IsGstExists { get; set; } // for check endpoint
    }

    // DTOs/GstDetailResponse.cs (for update / common response)
    public class GstDetailResponse
    {
        public bool Success { get; set; }
        public int? Status { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // DTOs/RoListDto.cs (for getROList response)
    public class RoListDto
    {
        public string AdvtNo { get; set; } = string.Empty;
        public string AvakRefId { get; set; } = string.Empty;
        public string FinancialYear { get; set; } = string.Empty;
        public string RoNo { get; set; } = string.Empty;
        public string NpNewsCd { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        // Add all other columns returned by NP_ROList
    }

    // DTOs/ActionStatusDto.cs (for getActionStatus)
    public class ActionStatusDto
    {
        public string ActionName { get; set; } = string.Empty;
        public string ActionStatusCd { get; set; } = string.Empty;
        public int OrderNo { get; set; }
    }

    // DTOs/RoActionResponse.cs (for rejectRO / upload)
    public class RoActionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty; // for upload
    }
    public class RejectRoRequest
    {
        public string AdvtNo { get; set; } = string.Empty;
        public string AvakRefId { get; set; } = string.Empty;
        public string FinancialYear { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public int NpNewsCd { get; set; }
        public string RejectByUserId { get; set; } = string.Empty;
    }
    public class PrintRoResponseDTO
    {
        public string WorkOrder { get; set; }  // JSON string
    }
    public class BulkRoNotificationRequest
    {
        //public int roId { get; set; }
        public List<string> npCdList { get; set; }
        public string title { get; set; }
        public string body { get; set; }
        //public string type { get; set; }
    }
    public class UserDeviceModel
    {
        public string user_id { get; set; }
        public string device_token { get; set; }
    }
}
