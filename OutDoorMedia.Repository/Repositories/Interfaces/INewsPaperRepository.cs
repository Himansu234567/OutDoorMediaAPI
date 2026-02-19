using OutDoorMedia.Model.Entities.NewsPaperModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Interfaces
{
    public interface INewsPaperRepository
    {
        Task<List<NewspaperDto>> GetNewspapersAsync();
        Task<NpUserWithNewspaperDto?> GetNpUserWithNewspaperAsync(string userId);
        Task<NpProfileResponse> NpProfileHandlerAsync(
            NpProfileRequestDto dto,
            string action);

        Task<List<NoticeDto>> GetActiveNoticesAsync(string userType = "NPUsers");
        Task<List<NpBankDetailDto>> GetNpBankDetailsAsync(string userId, string npCd);
        Task<NpBankDetailResponse> ExecuteNpBankDetailCrudAsync(
            NpBankDetailDto dto,
            string action);

        Task<NpBankSubDetailResponse> GetNpBankSubDetailsAsync(
        string? userId,
        string? npCd,
        string? cateCd,
        string? taxNo,
        int? maxSno,
        string? ipAddress,
        string action);
        Task<GstDetailDto?> GetGstDetailsAsync(string userId);
        Task<bool> CheckGstExistsAsync(string userId);
        Task<GstDetailResponse> UpdateGstDetailsAsync(GstDetailDto dto);
        Task<List<RoListDto>> GetRoListAsync(string userId, string finYear, string npCd);
        Task<RoActionResponse> RejectRoAsync(
            string advtNo,
            string avakRefId,
            string financialYear,
            string remark,
            int npNewsCd,
            string rejectByUserId,
            string ipAddress);
        Task<List<ActionStatusDto>> GetActionStatusAsync();
        Task<RoActionResponse> UploadPublishProofAsync(
            string advtNo,
            string finYear,
            int roNo,
            string contentType,
            long fileSize,
            string linkName,
            string advtFilePath,
            string fileUrl,
            string enableStatus,
            string ipAddress);


    }
}
