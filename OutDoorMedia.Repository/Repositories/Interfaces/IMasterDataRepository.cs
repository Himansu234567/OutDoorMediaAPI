using OutDoorMedia.Model.Entities.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Interfaces
{
    public interface IMasterDataRepository
    {
        Task<List<Districtmodel>> GetDistrictname();
        Task<List<ServiceTypeModel>> GetServiceType(string avak_cate_id);
        Task<List<Statemodel>> GetStatename();

        Task<int> InsertAgency(AgencyCreateDTO dto);

        Task<int> UpdateAgency(AgencyModel model);

        Task<int> DeleteAgency(AgencyDeleteDTO dto);


        Task<AgencyModel> GetAgencyById(int agencyId);

        Task<List<AgencyModel>> GetAllAgencies();

        /* ===================== PAGINATION + SEARCH ===================== */

        Task<(List<AgencyModel> Data, int TotalCount)> GetAgenciesPaged(
            int pageNumber,
            int pageSize,
            string searchText
        );
        Task<int> InsertDisplayBoard(DisplayBoardCreateDTO dto);

        Task<object> GetDisplayBoardById(int displayBoardId);
        Task<int> UpdateDisplayBoard(DisplayBoardUpdateDTO dto);

        Task<IEnumerable<DisplayBoardListDTO>> GetAllDisplayBoards(List<int>? agencyIds = null);

        Task<int> InsertLedVehicle(LedVehicleCreateDTO dto);
        Task<int> UpdateBusPrinting(BusPrintingUpdateDTO dto);
        Task<int> UpdateLedVehicle(LedVehicleUpdateDTO dto);
        Task<int> InsertBusPrinting(BusPrintingCreateDTO dto);
        //Task<IEnumerable<dynamic>> GetAllLedVehicles(int? agencyid);

        Task<IEnumerable<dynamic>> GetAllLedVehicles(List<int>? agencyIds = null);
        Task<IEnumerable<dynamic>> GetAllBuses();
        Task<IEnumerable<dynamic>> GetAllBusTypes();
        Task<dynamic> GetBusById(int busId);
        Task<dynamic> GetLedVehicleById(int vehicleId);

        Task<IEnumerable<dynamic>> GetAgenciesByService(string serviceId);

        Task<int> SaveFinancialYear(FinancialYearDTO dto);
        Task<IEnumerable<FinancialYearDTO>> GetFinancialYears();
        //Task<int> SaveReceivingMode(ReceivingModeDTO dto);
        //Task<IEnumerable<ReceivingModeDTO>> GetReceivingModes();

        Task<int> InsertInitialStartingNo(InitialStartingNoCreateDTO dto);
        Task<int> UpdateInitialStartingNo(InitialStartingNoUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllInitialStartingNo();
        Task<dynamic> GetInitialStartingNoBySno(string sno);
       // Task<int> SoftDeleteInitialStartingNo(string sno);

        Task<int> InsertUploadFileExtension(UploadFileExtensionCreateDTO dto);
        Task<int> UpdateUploadFileExtension(UploadFileExtensionUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllUploadFileExtensions();
        Task<dynamic> GetUploadFileExtensionBySno(string sno);
        Task<int> DeleteUploadFileExtension(string sno);  // Soft delete


        Task<int> InsertLetterType(LetterTypeCreateDTO dto);
        Task<int> UpdateLetterType(LetterTypeUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllLetterTypes();
        Task<dynamic> GetLetterTypeByCode(string letterCode);
        Task<int> DeleteLetterType(string letterCode, string ipAddress);


        Task<int> InsertAdvtCaption(AdvtCaptionCreateDTO dto);
        Task<int> UpdateAdvtCaption(AdvtCaptionUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllAdvtCaptions(string? allowedRefCateId = null);
        Task<dynamic> GetAdvtCaptionByCd(string captionCd);
        Task<int> DeleteAdvtCaption(string captionCd, string ipAddress);

        Task<int> InsertPrintingCategory(PrintingCategoryCreateDTO dto);
        Task<int> UpdatePrintingCategory(PrintingCategoryUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllPrintingCategories();
        Task<dynamic> GetPrintingCategoryByCd(string printingCd);
        Task<int> DeletePrintingCategory(string printingCd, string ipAddress);

        Task<int> InsertTaxMaster(TaxMasterCreateDTO dto);
        Task<int> UpdateTaxMaster(TaxMasterUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllTaxMaster();
        Task<dynamic> GetTaxMasterBySno(string sno);
        Task<int> DeleteTaxMaster(string sno);

        Task<int> InsertPrintNoteMasterMain(PrintNoteMasterMainCreateDTO dto);
        Task<int> UpdatePrintNoteMasterMain(PrintNoteMasterMainUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllPrintNoteMasterMain();
        Task<dynamic> GetPrintNoteMasterMainBySno(string noteSno);
        Task<int> DeletePrintNoteMasterMain(string noteSno);

        Task<int> InsertPrintNoteSub(PrintNoteSubCreateDTO dto);
        Task<int> UpdatePrintNoteSub(PrintNoteSubUpdateDTO dto);
        Task<int> DeletePrintNoteSub(string sno, string note_sno);
        Task<dynamic> GetPrintNoteSubByKeys(string sno, string note_sno);
        Task<IEnumerable<dynamic>> GetPrintNoteSubByNoteSno(string note_sno);

        Task<int> InsertMasterPermission(MasterPermissionCreateDTO dto);
        Task<int> UpdateMasterPermission(MasterPermissionUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllMasterPermissions();
        Task<dynamic> GetMasterPermissionBySno(int sno);
        Task<int> DeleteMasterPermission(int sno);

        Task<int> InsertReceivingModeType(ReceivingModeTypeCreateDTO dto);
        Task<int> UpdateReceivingModeType(ReceivingModeTypeUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllReceivingModeTypes();
        Task<dynamic> GetReceivingModeTypeByCode(string recCode);
        Task<int> DeleteReceivingModeType(string recCode);



        Task<int> InsertFinancialYear(FinancialYearCreateDTO dto);
        Task<int> UpdateFinancialYear(FinancialYearUpdateDTO dto);
        Task<IEnumerable<dynamic>> GetAllFinancialYears();
        Task<dynamic> GetFinancialYearBySno(string sno);
        Task<int> DeleteFinancialYear(string sno);
        Task<List<Departmentmodel>> GetDepartments();
        Task<List<Officemodel>> GetOfficenames(string dist, string dept);
        Task<List<OfficeLevel>> GetOfficelevel(string dept);
        Task<List<ClientSection>> GetClientSection(string dist, string dept);
        Task<List<Officer>> GetOfficer(string dist, string dept);
        Task<List<ClientDesignation>> GetClientDesignation();
        Task<OfficerFullModel> GetOfficerFullData(OfficerRequestDto request);
        Task<(int Status, string Message)> InsertOfficeOfficerAsync(OfficeOfficerInsertRequest request);
        Task<(int Status, string Message)> ManageScrollerBoardAsync(ScrollerBoardRequest request);
        Task<IEnumerable<ScrollerBoardResponse>> GetScrollerBoardsAsync(int? id);
        Task<(int Status, string Message)> DeleteScrollerBoardAsync(int id);
    }
}
