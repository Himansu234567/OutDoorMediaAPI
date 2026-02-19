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

        Task<string> SaveAsync(OutDoorCounterModel model);
        Task<string> SaveDbCounter(OutDoorDBCounterModel model);
        Task<int> SaveJobAllocation(ODMJobAllocationModel model);
        Task<object> GetJobAllocation(int? id, int? agencyId);
        Task<object> GetLVJobAllocation(int? id, int? agencyId);
        Task<object> GetSBJobAllocation(int? id, int? agencyId);
        Task<object> GetOutDoorCounter(int? id);
        Task<object> GetOutDoorDbCounter(int? id);
        Task<int> SaveDbJobAllocationDetails(JobAllocationDbSaveRequest request);
        Task<int> SaveLVJobAllocation(ODMLVJobAllocationModel model);
        Task<(int Status, string Message, int MainId)> SaveSBJobAllocationAsync(SBJobAllocationRequest request);
        Task<(int Status, string Message, int MainId)> SaveBusJobAllocationAsync(BusJobAllocationRequest request);
        Task<int> SaveLvJobAllocationDetails(JobAllocationSaveRequest request);
        Task<int> AllocateLvJob(JobAllocationAllocateRequest request);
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

    }
}
