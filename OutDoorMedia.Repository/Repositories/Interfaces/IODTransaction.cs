using OutDoorMedia.Model.Entities.ODTransaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutDoorMedia.Repository.Repositories.Interfaces
{
    public interface IODTransaction
    {

        Task<string> SaveAsync(OutDoorCounterModel model, List<FileUploadModel> files);
        Task<string> SaveDbCounter(OutDoorDBCounterModel model);
        Task<int> SaveJobAllocation(ODMJobAllocationModel model);
        Task<object> GetJobAllocation(int? id, int? agencyId);
        Task<object> GetLVJobAllocation(int? id, int? agencyId);
        Task<object> GetSBJobAllocation(int? id, int? agencyId);
        Task<object> GetOutDoorCounter(int? id);
        Task<object> GetOutDoorDbCounter(int? id);
        Task<object> GetOutDoorBusCounter(int? id);
        Task<int> SaveDbJobAllocationDetails(JobAllocationDbSaveRequest request);
        Task<int> SaveLVJobAllocation(ODMLVJobAllocationModel model);
        Task<(int Status, string Message, int MainId)> SaveSBJobAllocationAsync(SBJobAllocationRequest request);
        Task<(int Status, string Message, int MainId)> SaveBusJobAllocationAsync(BusJobAllocationRequest request);
        Task<dynamic> SaveLvJobAllocationDetails(JobAllocationSaveRequest request);
        Task<int> AllocateLvJob(JobAllocationAllocateRequest request);
        Task<string> SaveDBAsync(OutDoorDBCounterModel model, List<FileUploadModel> files);
        Task<(IEnumerable<dynamic> Records, dynamic Totals)> GetSubRecordsWithTotals(
    string financialYear = null,
    string avakRefId = null,
    string jobNo = null,
    string vendorId = null);
        Task<(IEnumerable<dynamic> Records, dynamic Totals)> GetDBSubRecordsWithTotals(
  string financialYear = null,
  string avakRefId = null,
  string jobNo = null,
  string vendorId = null);
        Task<NotesheetProcessSummary> ProcessNotesheetPhase(
         string financialYear,
         string avakRefId,
         string jobNo,
         string notesheetByUserId,
         string notesheetByUsername,
         string notesheetByIp,
         List<JobAllocationSubDetail> details);

        Task<NotesheetProcessSummary> ProcessDbNotesheetPhase(
    string financialYear,
    string avakRefId,
    string jobNo,
    string notesheetByUserId,
    string notesheetByUsername,
    string notesheetByIp,
    List<JobAllocationDbSubDetail> details);
        Task<ApproveLedVehicleResponse> ApproveNotesheetAsync(ApproveLedVehicleRequest request);
        Task<ApproveDBResponse> ApproveDBNotesheetAsync(ApproveDBRequest request);
        Task<int> AllocateDbJob(JobAllocationAllocateRequest request);
        Task<IEnumerable<dynamic>> GetHordingDurationByType(string? type);
        Task<object> GetLVWo(int? agencyId);
        Task<object> GetLVWoDetail(string wono, string jobno);
        Task<int> ForwardAsync(ODMForwardRequest request);
        Task<IEnumerable<dynamic>> GetLVWorkorderPrint(
    string financialYear,
    string jobNo,
    string avakRefId,
    string woNo,
    int agency_id
    );
        Task<int> AllocateVendorAsync(AllocateVendorRequest request);
        Task<int> AllocateDBVendorAsync(AllocateDBVendorRequest request);
        Task<IEnumerable<dynamic>> GetHoardingAvailability(HoardingAvailabilityRequest request);
        Task<JobAllocationApproveResponse> ApproveJobAllocation(JobAllocationApproveRequest request);
        Task<object> ProcessNotesheet(JobAllocationNotesheetRequest request);
        Task<GenerateROResponse> GenerateROAsync(GenerateRORequest request);
        Task<IEnumerable<dynamic>> GetCounterFiles(string financial_year, string job_no);
        Task<IEnumerable<dynamic>> GetDBCounterFiles(string financial_year, string job_no);
        Task<object> SaveDBJobAllocationAsync(ODMDBJobAllocationRequest request);
        Task<int> ForwardODMDbAsync(ODMDbForwardRequest request);
        Task<JobAllocationApproveResponse> ApproveDBJobAllocation(DBJobAllocationApproveRequest request);
        Task<object> ProcessDBNotesheet(DBJobAllocationNotesheetRequest request);
        Task<GenerateROResponse> GenerateDBROAsync(GenerateDBRORequest request);
        Task<dynamic> GetRateParameters(ODM_LV_RateParameterRequest request);
        Task<dynamic> GetRateForAllocation(ODM_LV_SelectRateRequest request);
        Task<IEnumerable<dynamic>> GetNotesheetODM(string finYear, string jobNo);
        Task<IEnumerable<dynamic>> GetNotesheetTaxCalc(string jobNo, string finYear);
        Task<IEnumerable<dynamic>> GetROData(string finYear, string jobNo, string vendorId, string woNo);
        Task<IEnumerable<dynamic>> GetPendingROList();
        Task<IEnumerable<dynamic>> GetJobAllocationNoteSheetPrint(
    string financial_year,
    string job_no,
    string? avak_ref_id,
    bool audit_all);
    }
}
