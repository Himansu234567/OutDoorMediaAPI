using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutDoorMedia.API.Helpers;
using OutDoorMedia.Model.Entities.Master;
using OutDoorMedia.Model.Entities.ODTransaction;
using OutDoorMedia.Repository.Repositories.Interfaces;

namespace OutDoorMedia.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OutDoorMediaTransactionController : ControllerBase
    {
        public IConfiguration _configuration;
        private IODTransaction _iODTransaction;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly CommonFileUploadService _uploadService;
        private readonly ErrorLog _errorLog;
        public OutDoorMediaTransactionController(IODTransaction iODTransaction, IConfiguration configuration, IWebHostEnvironment hostingEnvironment, CommonFileUploadService uploadService, ErrorLog errorLog)
        {
            _iODTransaction = iODTransaction;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _uploadService = uploadService;
            _errorLog = errorLog;
        }

        //[HttpPost("savecounter")]
        //public async Task<IActionResult> SaveCounter([FromBody] OutDoorCounterModel model)
        //{
        //    var result = await _iODTransaction.SaveAsync(model);
        //    return Ok(result);
        //}


        //    [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        //    [RequestSizeLimit(52428800)]
        //    [HttpPost("savecounter")]
        //    public async Task<IActionResult> SaveCounter(
        //[FromForm] OutDoorCounterModel model,
        //[FromForm] List<IFormFile> files)
        //    {
        //        var uploadResult = await _uploadService.UploadLikeNewsClipAsync(files, "Counter");

        //        if (!uploadResult.Status)
        //            return BadRequest(uploadResult.Message);

        //        model.upload_doc_path = uploadResult.UploadedFiles.Any()
        //                            ? string.Join(",", uploadResult.UploadedFiles)
        //                            : null;

        //       // model.FileBytes = uploadResult.ClipBytes;

        //        var result = await _iODTransaction.SaveAsync(model);
        //        return Ok(result);
        //    }



        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        [RequestSizeLimit(52428800)]
        [HttpPost("savecounter")]
        public async Task<IActionResult> SaveCounter(
    [FromForm] OutDoorCounterModel model,
    [FromForm] List<IFormFile> files)
        {
            try
            {
                var uploadResult = await _uploadService.UploadLikeNewsClipAsync(files, "Counter");

                if (!uploadResult.Status)
                    return BadRequest(uploadResult.Message);

                model.upload_doc_path = uploadResult.UploadedFiles.Any()
                                        ? string.Join(",", uploadResult.UploadedFiles)
                                        : null;

                var result = await _iODTransaction.SaveAsync(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // ✅ Centralized error log
                _errorLog.WriteError(
                    ex,
                    nameof(SaveCounter),
                    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                );

                return StatusCode(500, "An error occurred while saving counter details.");
            }
        }

        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        [RequestSizeLimit(52428800)]
        [HttpPost("dbsavecounter")]
        public async Task<IActionResult> DBSaveCounter(
    [FromForm] OutDoorDBCounterModel model,
    [FromForm] List<IFormFile> files)
        {
            try
            {
                var uploadResult = await _uploadService.UploadLikeNewsClipAsync(files, "DisplayBoardCounter");

                if (!uploadResult.Status)
                    return BadRequest(uploadResult.Message);

                model.upload_doc_path = uploadResult.UploadedFiles.Any()
                                        ? string.Join(",", uploadResult.UploadedFiles)
                                        : null;

                var result = await _iODTransaction.SaveDbCounter(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // ✅ Centralized error log
                _errorLog.WriteError(
                    ex,
                    nameof(SaveCounter),
                    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                );

                return StatusCode(500, "An error occurred while saving counter details.");
            }
        }



        [HttpPost("savedbjoballocation")]
        public async Task<IActionResult> SaveDbJobAllocation([FromBody] ODMJobAllocationModel model)
        {
            var id =  await _iODTransaction.SaveJobAllocation(model);
            return Ok(new { success = true, main_id = id });
        }

        [HttpGet("editdbjoballocation/{id?}")]
        public async Task<IActionResult> EditDBjoballocation(int? id = null, int? agencyId=null)
        {
            var data = await _iODTransaction.GetJobAllocation(id,agencyId);
            return Ok(data);
        }
        [HttpGet("getdbjoballocation")]
        public async Task<IActionResult> GetDBjoballocation(int? id = null, int? agencyId=null)
        {
            var data = await _iODTransaction.GetJobAllocation(id, agencyId);
            return Ok(data);
        }


        [HttpGet("editoutdoorcounter/{id?}")]
        public async Task<IActionResult> EditOutDoorCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorCounter(id);
            return Ok(data);
        }

        [HttpGet("getoutdoorcounter")]
        public async Task<IActionResult> GetOutDoorCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorCounter(id);
            return Ok(data);
        }

        [HttpPost("savelvjoballocation")]
        public async Task<IActionResult> SaveLVJobAllocation([FromBody] ODMLVJobAllocationModel model)
        {
            var id = await _iODTransaction.SaveLVJobAllocation(model);
            return Ok(new { success = true, main_id = id });
        }

        [HttpGet("getlvjoballocation")]
        public async Task<IActionResult> GetLVjoballocation(int? id = null, int? agencyId = null)
        {
            var data = await _iODTransaction.GetLVJobAllocation(id, agencyId);
            return Ok(data);
        }

        [HttpPost("savesbjoballocation")]
        public async Task<IActionResult> SaveSBJobAllocation([FromBody] SBJobAllocationRequest request)
        {
            if (request == null)
                return BadRequest(new { Status = 0, Message = "Request is null" });

            var result = await _iODTransaction.SaveSBJobAllocationAsync(request);

            if (result.Status == 1)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("getsbjoballocation")]
        public async Task<IActionResult> GetSBjoballocation(int? id = null, int? agencyId = null)
        {
            var data = await _iODTransaction.GetSBJobAllocation(id, agencyId);
            return Ok(data);
        }

        [HttpPost("savebusjoballocation")]
        public async Task<IActionResult> SaveBusAllocation([FromBody] BusJobAllocationRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request.");

            var result = await _iODTransaction.SaveBusJobAllocationAsync(request);

            if (result.Status == 0)
                return BadRequest(result);

            return Ok(new
            {
                status = result.Status,
                message = result.Message,
                main_id = result.MainId
            });
        }

        [HttpPost("saveledvehicleallocationdetails")]
        [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB if needed
        public async Task<IActionResult> SaveDetails([FromBody] JobAllocationSaveRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                });
            }

            if (request.Details == null || !request.Details.Any())
            {
                return BadRequest(new ApiResponse { Success = false, Message = "At least one detail row is required" });
            }

            try
            {
                var rowsInserted = await _iODTransaction.SaveLvJobAllocationDetails(request);
                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = $"Successfully saved {rowsInserted} detail rows (pending allocation)",
                    Data = new { RowsInserted = rowsInserted }
                });
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in SaveDetails");
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = "Internal server error while saving details",
                    Data = ex.Message
                });
            }
        }


        [HttpPost("allocateledmountedvehicle")]
        public async Task<IActionResult> Allocate([FromBody] JobAllocationAllocateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                });
            }

            try
            {
                var allocatedVendors = await _iODTransaction.AllocateLvJob(request);
                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = $"Successfully allocated {allocatedVendors} vendors",
                    Data = new { AllocatedVendorsCount = allocatedVendors }
                });
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in Allocate");
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = "Internal server error during allocation",
                    Data = ex.Message
                });
            }
        }
        [HttpGet("getsubrecordswithtotals")]
        public async Task<IActionResult> GetSubRecordsWithTotals(
    [FromQuery] string financialYear = null,
    [FromQuery] string avakRefId = null,
    [FromQuery] string jobNo = null,
    [FromQuery] string vendorId = null)
        {
            var (records, totals) = await _iODTransaction.GetSubRecordsWithTotals(
                financialYear, avakRefId, jobNo, vendorId);

            return Ok(new
            {
                status = 200,
                records = records,
                summary = totals
            });
        }
        [HttpPost("lvnotesheetprocess")]
        public async Task<IActionResult> ProcessNotesheet([FromBody] NotesheetRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
                string.IsNullOrWhiteSpace(request.AvakRefId) ||
                string.IsNullOrWhiteSpace(request.JobNo))
            {
                return BadRequest(new { message = "FinancialYear, AvakRefId, and JobNo are required" });
            }

            if (string.IsNullOrWhiteSpace(request.NotesheetByUserId))
            {
                return BadRequest(new { message = "NotesheetByUserId is required" });
            }

            var summary = await _iODTransaction.ProcessNotesheetPhase(
                request.FinancialYear,
                request.AvakRefId,
                request.JobNo,
                request.NotesheetByUserId,
                request.NotesheetByUsername ?? "System",
                request.NotesheetByIp ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
                request.Details ?? new List<JobAllocationSubDetail>()
            );

            return Ok(new
            {
                status = 200,
                message = "Notesheet phase processed successfully",
                removedToHistory = summary.RecordsRemovedToHistory,
                added = summary.RecordsAdded,
                notesheetUpdated = summary.RecordsWithNotesheetY
            });
        }

        [HttpPost("approveledvehicle")]
        [ProducesResponseType(typeof(ApproveLedVehicleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApproveNotesheet([FromBody] ApproveLedVehicleRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
                string.IsNullOrWhiteSpace(request.AvakRefId) ||
                string.IsNullOrWhiteSpace(request.JobNo) ||
                string.IsNullOrWhiteSpace(request.ApprovalAction) ||
                string.IsNullOrWhiteSpace(request.ApprovedByUserId) ||
                string.IsNullOrWhiteSpace(request.ApprovedByUsername))
            {
                return BadRequest("All required fields must be provided.");
            }

            if (request.ApprovalAction != "A" && request.ApprovalAction != "R")
            {
                return BadRequest("approval_action must be 'A' or 'R'.");
            }

            try
            {
                //var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                //request.ApprovedByIp = ipAddress; // override with real client IP

                var response = await _iODTransaction.ApproveNotesheetAsync(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in ApproveNotesheet endpoint");
                return StatusCode(500, new { message = "An error occurred while processing the approval."+ex });
            }
        }


        [HttpGet("editdboutdoorcounter/{id?}")]
        public async Task<IActionResult> EditDbOutDoorCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorDbCounter(id);
            return Ok(data);
        }

        [HttpGet("getoutdoordbcounter")]
        public async Task<IActionResult> GetOutDoorDbCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorDbCounter(id);
            return Ok(data);
        }
        

        [HttpPost("savedbjoballocationdetails")]
        [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB if needed
        public async Task<IActionResult> SaveDbJobAllocationDetails([FromBody] JobAllocationDbSaveRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                });
            }

            if (request.Details == null || !request.Details.Any())
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "At least one detail row is required"
                });
            }

            try
            {
                var rowsInserted = await _iODTransaction.SaveDbJobAllocationDetails(request);

                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = $"Successfully saved {rowsInserted} detail rows (pending allocation)",
                    Data = new { RowsInserted = rowsInserted }
                });
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error in SaveDbJobAllocationDetails");
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = "Internal server error while saving DB job allocation details",
                    Data = ex.Message
                });
            }
        }

        [HttpGet("getdbsubrecordswithtotals")]
        public async Task<IActionResult> GetDBSubRecordsWithTotals(
   [FromQuery] string financialYear = null,
   [FromQuery] string avakRefId = null,
   [FromQuery] string jobNo = null,
   [FromQuery] string vendorId = null)
        {
            var (records, totals) = await _iODTransaction.GetDBSubRecordsWithTotals(
                financialYear, avakRefId, jobNo, vendorId);

            return Ok(new
            {
                status = 200,
                records = records,
                summary = totals
            });
        }
        [HttpPost("dbnotesheetprocess")]
        public async Task<IActionResult> ProcessDbNotesheet([FromBody] NotesheetDbRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
                string.IsNullOrWhiteSpace(request.AvakRefId) ||
                string.IsNullOrWhiteSpace(request.JobNo))
            {
                return BadRequest(new { message = "FinancialYear, AvakRefId, and JobNo are required" });
            }

            if (string.IsNullOrWhiteSpace(request.NotesheetByUserId))
            {
                return BadRequest(new { message = "NotesheetByUserId is required" });
            }

            var summary = await _iODTransaction.ProcessDbNotesheetPhase(
                request.FinancialYear,
                request.AvakRefId,
                request.JobNo,
                request.NotesheetByUserId,
                request.NotesheetByUsername ?? "System",
                request.NotesheetByIp ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
                request.Details ?? new List<JobAllocationDbSubDetail>()
            );

            return Ok(new
            {
                status = 200,
                message = "Notesheet phase processed successfully for DB allocation",
                removedToHistory = summary.RecordsRemovedToHistory,
                added = summary.RecordsAdded,
                notesheetUpdated = summary.RecordsWithNotesheetY
            });
        }

        [HttpPost("approvedisplayboard")]
        [ProducesResponseType(typeof(ApproveDBResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApproveDbNotesheet([FromBody] ApproveDBRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
                string.IsNullOrWhiteSpace(request.AvakRefId) ||
                string.IsNullOrWhiteSpace(request.JobNo) ||
                string.IsNullOrWhiteSpace(request.ApprovalAction) ||
                string.IsNullOrWhiteSpace(request.ApprovedByUserId) ||
                string.IsNullOrWhiteSpace(request.ApprovedByUsername))
            {
                return BadRequest("All required fields must be provided.");
            }

            if (request.ApprovalAction != "A" && request.ApprovalAction != "R")
            {
                return BadRequest("approval_action must be 'A' or 'R'.");
            }

            try
            {
                //var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                //request.ApprovedByIp = ipAddress; // override with real client IP

                var response = await _iODTransaction.ApproveDBNotesheetAsync(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error in ApproveNotesheet endpoint");
                return StatusCode(500, new { message = "An error occurred while processing the approval." + ex });
            }
        }
    }
}
