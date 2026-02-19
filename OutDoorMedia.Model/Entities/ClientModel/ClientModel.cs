using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public string? IpAddress { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string? EntryTime { get; set; } = string.Empty;
    }

    // DTOs/ClientAdvtRequestResponse.cs (for insert/update/delete output)
    public class ClientAdvtRequestResponse
    {
        public int? Status { get; set; }
        public string? Message { get; set; } = string.Empty;
        public string? RefId { get; set; } = string.Empty;
        public string? IpUsed { get; set; } = string.Empty;
    }
    public class DeleteRequestBody
    {
        public string? FinancialYear { get; set; } = string.Empty;
        public string? UserId { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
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
        public int? Sno { get; set; }
        public string? LinkName { get; set; } = string.Empty;
        public string? ContentType { get; set; } = string.Empty;
        public long? FileSizeInBytes { get; set; }
        public string? UserId { get; set; } = string.Empty;
        public string? UserName { get; set; } = string.Empty;
        public string? UserIp { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string? EntryTime { get; set; } = string.Empty;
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
}
