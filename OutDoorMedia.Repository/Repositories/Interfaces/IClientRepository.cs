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
        Task<ClientAdvtRequestResponse> DeleteClientAdvtRequestAsync(
      ClientAdvtRequestDto dto,
      string action);
        Task<List<ClientAdvtRequest>> GetClientAdvtRequestsAsync(
            string userId,
            string financialYear,
            string action,
            string ref_id = "",
            string category = "");
        Task<ClientAdvtRequestDto?> GetClientAdvtRequestByIdAsync(
            string refId,
            string userId,
            string financialYear);
       
        Task<IEnumerable<dynamic>> GetAvakFiles(string financial_year, string avak_ref_id);
        Task<dynamic> GetSingleAction(string action_cd);
        //Task<List<NewsPaperWithRateDto>> GetNewsPaperWithRatesAsync();
        //Task<IEnumerable<dynamic>> GetUploadCategories(string? ref_id=null, string? financial_year= null);
        //Task<IEnumerable<dynamic>> GetFilesRef_Catcd(string ref_id, string financial_year, string categary_cd);

        Task<List<UploadCategoryDto>> GetUploadCategoriesAsync(string refId, string financialYear);
        Task<List<ClientFileDtoFinal>> GetFilesAsync(string refId, string financialYear, string? categoryCd);
        Task<List<ClientFileDto>> GetFilesByRefAndCategoryAsync(string refId, string categoryCd);
        Task<ClientFileResponse> ExecuteFileCrudAsync(
            ClientFileDto dto,
            string action);

        Task<IEnumerable<dynamic>> GetUploadCategories(string ref_id, string financial_year);
        Task<int> C_Client_Advt_Forward(C_Client_Advt_Forward_Model model);
        Task<List<NewsPaperWithRates>> getNewsPaperWithRates();
        Task<IEnumerable<dynamic>> GetClientPublishedRecordAsync(
    string userId,
    string finYear,
    string? refId,
    string recordType);
        Task<IEnumerable<dynamic>> AvakCrud(string finYear, string action = "get_client_request");
        Task<dynamic> RejectClientRequest(A_RejectClientRequest_Remark_Model model);
        Task<dynamic> CreateUpdateAvak(A_CreateUpdate_Avak_Model model);
        Task<dynamic> A_Avak_getRecord(A_Avak_getRecord_Model model);
        Task<dynamic> Get_ClientRequest_Record(Get_ClientRequest_Record_Model model);
        Task<IEnumerable<dynamic>> GetAvakList(
    string? finYear,
    string? userId,
    string? sectionCd,
    string? avakRefId,
    string? dataType);
        Task<IEnumerable<dynamic>> GetForwardUsers(string? forward_by_user_id);

        Task<IEnumerable<dynamic>> GetActionList(
            string? fin_year,
            string? section_ref_id,
            string? user_id,
            string? section_cd
        );
        Task<dynamic> Get_Client_Detail_BYSno(int sno);
        Task<dynamic> A_Avak_Forward(A_Avak_Forward_Model model);
        Task<dynamic> A_Avak_Action(A_Avak_Action_Model model);
        Task<dynamic> ForwardFromClassified(A_ForwardAdvt_Model model);
        Task<dynamic> MarkClassifiedFile(MarkFileModel model);

        Task<IEnumerable<dynamic>> GetClientNamePrarupwise(
            string client_cd,
            string base_dept_code,
            string office_code,
            string office_level_code,
            string district_code,
            string section_code);

        //Task<(int status, IEnumerable<dynamic> data)> GetFiles(string ref_id, string financial_year, string categary_cd);

        //Task<int> UploadFile(ClientFileUploadModel model);

        //Task<int> UpdateFile(ClientFileUploadModel model);

        //Task<int> DeleteFile(string ref_id, string financial_year, int sno, string user_id, string user_name, string user_ip);
    }
}
