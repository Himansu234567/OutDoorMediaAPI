using OutDoorMedia.Model.Entities.ClientModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Interfaces
{
    public interface IClientRepository
    {
        Task<List<NoticeDto>> GetClientNoticesAsync();
        Task<List<AvakCategoryDto>> GetAvakCategoriesAsync();
        Task<ClientAdvtRequestResponse> ExecuteClientAdvtRequestAsync(
        ClientAdvtRequestDto dto,
        string action);
        Task<List<ClientAdvtRequestDto>> GetClientAdvtRequestsAsync(
            string userId,
            string financialYear,
            string category = "");
        Task<ClientAdvtRequestDto?> GetClientAdvtRequestByIdAsync(
            string refId,
            string userId,
            string financialYear);
        Task<List<NewsPaperWithRateDto>> GetNewsPaperWithRatesAsync();

        Task<List<UploadCategoryDto>> GetUploadCategoriesAsync(string refId, string financialYear);
        Task<List<ClientFileDto>> GetFilesAsync(string refId, string financialYear, string categoryCd);
        Task<List<ClientFileDto>> GetFilesByRefAndCategoryAsync(string refId, string categoryCd);
        Task<ClientFileResponse> ExecuteFileCrudAsync(
            ClientFileDto dto,
            string action);
    }
}
