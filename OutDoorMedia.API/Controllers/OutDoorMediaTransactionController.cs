using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutDoorMedia.API.Helpers;
using OutDoorMedia.Model.Entities.Master;
using OutDoorMedia.Model.Entities.ODTransaction;
using OutDoorMedia.Repository.Repositories.Interfaces;
using OutDoorMedia.Repository.Repositories.Repository;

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



        //    [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        //    [RequestSizeLimit(52428800)]
        //    [HttpPost("savecounter")]
        //    public async Task<IActionResult> SaveCounter(
        //[FromForm] OutDoorCounterModel model,
        //[FromForm] List<IFormFile> files)
        //    {
        //        try
        //        {
        //            var uploadResult = await _uploadService.UploadLikeNewsClipAsync(files, "Counter");

        //            if (!uploadResult.Status)
        //                return BadRequest(uploadResult.Message);

        //            model.upload_doc_path = uploadResult.UploadedFiles.Any()
        //                                    ? string.Join(",", uploadResult.UploadedFiles)
        //                                    : null;

        //            var result = await _iODTransaction.SaveAsync(model);
        //            return Ok(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            // ✅ Centralized error log
        //            _errorLog.WriteError(
        //                ex,
        //                nameof(SaveCounter),
        //                $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
        //            );

        //            return StatusCode(500, "An error occurred while saving counter details.");
        //        }
        //    }


        //        [HttpPost("savecounter")]
        //        public async Task<IActionResult> SaveCounter(
        //[FromForm] OutDoorCounterModel model,
        //[FromForm] List<IFormFile> files)
        //        {
        //            try
        //            {
        //                var uploadResult = await _uploadService.UploadLikeNewsClipAsync(files, "Counter");

        //                if (!uploadResult.Status)
        //                    return BadRequest(uploadResult.Message);

        //                var fileList = new List<FileUploadModel>();
        //                int sno = 1;

        //                foreach (var file in files)
        //                {
        //                    using var ms = new MemoryStream();
        //                    await file.CopyToAsync(ms);

        //                    fileList.Add(new FileUploadModel
        //                    {
        //                            sno = sno++,
        //                            id = Guid.NewGuid(),
        //                            financial_year = model.financial_year,
        //                            categary_cd = "03",
        //                            file_desc = null,
        //                            file_data = ms.ToArray(),
        //                            file_size_in_bytes = file.Length,
        //                            content_type = file.ContentType,
        //                            link_name = file.FileName,
        //                            file_path = uploadResult.UploadedFiles[sno - 2],
        //                            enable_status = "Y"
        //                        });
        //                    }


        //                var result = await _iODTransaction.SaveAsync(model, fileList);

        //                return Ok(result);
        //            }
        //            catch (Exception ex)
        //            {
        //                return StatusCode(500, ex.Message);
        //            }
        //        }



        [HttpPost]
        [Route("save-lv-counter")]
        public async Task<IActionResult> SaveCounter([FromForm] OutDoorCounterModel model, List<IFormFile> files)
        {
            try
            {
                // 1️⃣ Save main record first
                var jobNo = await _iODTransaction.SaveAsync(model, null);

                if (string.IsNullOrEmpty(jobNo))
                    return BadRequest("Job not created");

                model.job_id = jobNo;

                var fileList = new List<FileUploadModel>();

                // 2️⃣ Create folder using job number
                string folderPath = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads", "Counter", jobNo);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                int sno = 1;

                // 3️⃣ Save files locally
                foreach (var file in files)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                    var fullPath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // 4️⃣ Convert file to byte[]
                    byte[] fileBytes;

                    using (var ms = new MemoryStream())
                    {
                        await file.CopyToAsync(ms);
                        fileBytes = ms.ToArray();
                    }

                    fileList.Add(new FileUploadModel
                    {
                        sno = sno++,
                        id = Guid.NewGuid(),
                        financial_year = model.financial_year,
                        categary_cd = "03",
                        file_desc = file.FileName,
                        link_name = file.FileName,
                        file_data = fileBytes,
                        file_size_in_bytes = file.Length,
                        content_type = file.ContentType,
                        file_path = "/Uploads/Counter/" + jobNo + "/" + fileName,
                        enable_status = "Y"
                    });
                }

                // 5️⃣ Save files in DB
                if (fileList.Count > 0)
                    await _iODTransaction.SaveAsync(model, fileList);

                return Ok(new { JobNo = jobNo });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save-db-counter")]
        public async Task<IActionResult> SaveDbCounter([FromForm] OutDoorDBCounterModel model, List<IFormFile> files)
        {
            try
            {
                // 1️⃣ Save main record
                var jobNo = await _iODTransaction.SaveDBAsync(model, null);

                if (string.IsNullOrEmpty(jobNo))
                    return BadRequest("Job not created");

                model.job_id = jobNo;

                var fileList = new List<FileUploadModel>();

                string folderPath = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads", "DBCounter", jobNo);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                int sno = 1;

                foreach (var file in files)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                    var fullPath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    byte[] fileBytes;

                    using (var ms = new MemoryStream())
                    {
                        await file.CopyToAsync(ms);
                        fileBytes = ms.ToArray();
                    }

                    fileList.Add(new FileUploadModel
                    {
                        sno = sno++,
                        id = Guid.NewGuid(),
                        financial_year = model.financial_year,
                        categary_cd = "DB", // DB Counter
                        file_desc = file.FileName,
                        link_name = file.FileName,
                        file_data = fileBytes,
                        file_size_in_bytes = file.Length,
                        content_type = file.ContentType,
                        file_path = "/Uploads/DBCounter/" + jobNo + "/" + fileName,
                        enable_status = "Y"
                    });
                }

                if (fileList.Count > 0)
                    await _iODTransaction.SaveDBAsync(model, fileList);

                return Ok(new { JobNo = jobNo });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpPost("savedbjoballocation")]
        //public async Task<IActionResult> SaveDbJobAllocation([FromBody] ODMJobAllocationModel model)
        //{
        //    var id =  await _iODTransaction.SaveJobAllocation(model);
        //    return Ok(new { success = true, main_id = id });
        //}

        //[HttpGet("editdbjoballocation/{id?}")]
        //public async Task<IActionResult> EditDBjoballocation(int? id = null, int? agencyId=null)
        //{
        //    var data = await _iODTransaction.GetJobAllocation(id,agencyId);
        //    return Ok(data);
        //}
        //[HttpGet("getdbjoballocation")]
        //public async Task<IActionResult> GetDBjoballocation(int? id = null, int? agencyId=null)
        //{
        //    var data = await _iODTransaction.GetJobAllocation(id, agencyId);
        //    return Ok(data);
        //}


        [HttpGet("editodmlvcounter/{id?}")]
        public async Task<IActionResult> EditOutDoorCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorCounter(id);
            return Ok(data);
        }

        [HttpGet("getodmlvcounter")]
        public async Task<IActionResult> GetOutDoorCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorCounter(id);
            return Ok(data);
        }

        //[HttpPost("savelvjoballocation")]
        //public async Task<IActionResult> SaveLVJobAllocation([FromBody] ODMLVJobAllocationModel model)
        //{
        //    var id = await _iODTransaction.SaveLVJobAllocation(model);
        //    return Ok(new { success = true, main_id = id });
        //}

        [HttpGet("getlvjoballocation")]
        public async Task<IActionResult> GetLVjoballocation(int? id = null, int? agencyId = null)
        {
            var data = await _iODTransaction.GetLVJobAllocation(id, agencyId);
            return Ok(data);
        }

        //[HttpPost("savesbjoballocation")]
        //public async Task<IActionResult> SaveSBJobAllocation([FromBody] SBJobAllocationRequest request)
        //{
        //    if (request == null)
        //        return BadRequest(new { Status = 0, Message = "Request is null" });

        //    var result = await _iODTransaction.SaveSBJobAllocationAsync(request);

        //    if (result.Status == 1)
        //        return Ok(result);

        //    return BadRequest(result);
        //}

        //[HttpGet("getsbjoballocation")]
        //public async Task<IActionResult> GetSBjoballocation(int? id = null, int? agencyId = null)
        //{
        //    var data = await _iODTransaction.GetSBJobAllocation(id, agencyId);
        //    return Ok(data);
        //}

        //[HttpPost("savebusjoballocation")]
        //public async Task<IActionResult> SaveBusAllocation([FromBody] BusJobAllocationRequest request)
        //{
        //    if (request == null)
        //        return BadRequest("Invalid request.");

        //    var result = await _iODTransaction.SaveBusJobAllocationAsync(request);

        //    if (result.Status == 0)
        //        return BadRequest(result);

        //    return Ok(new
        //    {
        //        status = result.Status,
        //        message = result.Message,
        //        main_id = result.MainId
        //    });
        //}

        [HttpPost("odm-lv-allocation-save")]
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
        [HttpGet("get-odm-lv-counter-files")]
        public async Task<IActionResult> GetCounterFiles(
        [FromQuery] string financial_year,
        [FromQuery] string job_no)
        {
            var data = await _iODTransaction.GetCounterFiles(financial_year, job_no);

            if (data == null)
                return NotFound();

            return Ok(data);
        }
        [HttpPost("odm-lv-forward")]
        public async Task<IActionResult> Forward([FromBody] ODMForwardRequest request)
        {
            try
            {
                var result = await _iODTransaction.ForwardAsync(request);

                if (result == 1)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Forwarded successfully"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Forward failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    data = ex.Message
                });
            }
        }

        [HttpPost("odm-lv-allocate-vendor")]
        public async Task<IActionResult> AllocateVendor([FromBody] AllocateVendorRequest request)
        {
            try
            {
                var result = await _iODTransaction.AllocateVendorAsync(request);

                if (result == 1)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Vendor allocated successfully"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Vendor allocation failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    data = ex.Message
                });
            }
        }

        [HttpPost("odm-lv-approve-job-allocation")]
        public async Task<IActionResult> ApproveJobAllocation([FromBody] JobAllocationApproveRequest request)
        {
            try
            {
                var result = await _iODTransaction.ApproveJobAllocation(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("odm-lv-notesheet-process")]
        public async Task<IActionResult> ProcessNotesheet(
     [FromBody] JobAllocationNotesheetRequest request)
        {
            try
            {
                var result = await _iODTransaction.ProcessNotesheet(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("get-odm-lv-notesheet-data")]
        public async Task<IActionResult> GetNotesheetODM(string finYear, string jobNo)
        {
            var result = await _iODTransaction.GetNotesheetODM(finYear, jobNo);

            if (result == null || !result.Any())
                return NotFound("No data found");

            return Ok(result);
        }

        [HttpGet("odm-lv-notesheet-taxcalc")] 
        public async Task<IActionResult> GetNotesheetTax(string jobNo, string finYear)
        {
            var result = await _iODTransaction.GetNotesheetTaxCalc(jobNo, finYear);

            if (result == null || !result.Any())
                return NotFound("No data found");

            return Ok(result);
        }

        [HttpGet("odm_lv_pending-ro-list")]
        public async Task<IActionResult> GetPendingROList()
        {
            var result = await _iODTransaction.GetPendingROList();

            return Ok(new
            {
                success = true,
                count = result.Count(),
                data = result
            });
        }

        [HttpGet("odm-lv-joballocation-notesheet-print")]
        public async Task<IActionResult> GetJobAllocationNoteSheetPrint(
    string financial_year,
    string job_no,
    string? avak_ref_id = null,
    bool audit_all = false)
        {
            try
            {
                var result = await _iODTransaction.GetJobAllocationNoteSheetPrint(
                    financial_year,
                    job_no,
                    avak_ref_id,
                    audit_all);

                return Ok(new
                {
                    success = true,
                    count = result?.Count() ?? 0,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("odm-lv-generate-ro")]
        public async Task<IActionResult> GenerateRO([FromBody] GenerateRORequest request)
        {
            try
            {
                var result = await _iODTransaction.GenerateROAsync(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [HttpGet("get-odm-lv-ro-data")]
        public async Task<IActionResult> GetROData(
        string finYear,
        string jobNo,
        string vendorId,
        string woNo)
        {
            var result = await _iODTransaction.GetROData(finYear, jobNo, vendorId, woNo);

            if (result == null || !result.Any())
                return NotFound("No data found");

            return Ok(result);
        }

        [HttpGet("GetHordingDurationByTypee")]
        public async Task<IActionResult> GetHordingDurationByType(string? type)
        {
            var result = await _iODTransaction.GetHordingDurationByType(type);

            return Ok(new
            {
                success = true,
                message = "Data fetched successfully",
                data = result
            });
        }

        [HttpPost("ODM_LV_SelectAllListAvailibility_BetweenDate")]
        public async Task<IActionResult> GetAvailability([FromBody] HoardingAvailabilityRequest request)
        {
            var result = await _iODTransaction.GetHoardingAvailability(request);

            return Ok(new
            {
                success = true,
                message = "Hoarding availability fetched successfully",
                data = result
            });
        }

        [HttpPost("odm-lv-get-rate-parameters")]
        public async Task<IActionResult> GetRateParameters([FromBody] ODM_LV_RateParameterRequest request)
        {
            try
            {
                var result = await _iODTransaction.GetRateParameters(request);

                return Ok(new
                {
                    success = true,
                    message = "Data fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }


        [HttpPost("odm-lv-get-rate-allocation")]
        public async Task<IActionResult> GetRateForAllocation([FromBody] ODM_LV_SelectRateRequest request)
        {
            try
            {
                var result = await _iODTransaction.GetRateForAllocation(request);

                return Ok(new
                {
                    success = true,
                    message = "Data fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }


        [HttpGet("get-odm-db-counter-files")]
        public async Task<IActionResult> GetDBCounterFiles(
        [FromQuery] string financial_year,
        [FromQuery] string job_no)
        {
            var data = await _iODTransaction.GetDBCounterFiles(financial_year, job_no);

            if (data == null)
                return NotFound();

            return Ok(data);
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
        //[HttpPost("lvnotesheetprocess")]
        //public async Task<IActionResult> ProcessNotesheet([FromBody] NotesheetRequest request)
        //{
        //    if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
        //        string.IsNullOrWhiteSpace(request.AvakRefId) ||
        //        string.IsNullOrWhiteSpace(request.JobNo))
        //    {
        //        return BadRequest(new { message = "FinancialYear, AvakRefId, and JobNo are required" });
        //    }

        //    if (string.IsNullOrWhiteSpace(request.NotesheetByUserId))
        //    {
        //        return BadRequest(new { message = "NotesheetByUserId is required" });
        //    }

        //    var summary = await _iODTransaction.ProcessNotesheetPhase(
        //        request.FinancialYear,
        //        request.AvakRefId,
        //        request.JobNo,
        //        request.NotesheetByUserId,
        //        request.NotesheetByUsername ?? "System",
        //        request.NotesheetByIp ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
        //        request.Details ?? new List<JobAllocationSubDetail>()
        //    );

        //    return Ok(new
        //    {
        //        status = 200,
        //        message = "Notesheet phase processed successfully",
        //        removedToHistory = summary.RecordsRemovedToHistory,
        //        added = summary.RecordsAdded,
        //        notesheetUpdated = summary.RecordsWithNotesheetY
        //    });
        //}

        //[HttpPost("approveledvehicle")]
        //[ProducesResponseType(typeof(ApproveLedVehicleResponse), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> ApproveNotesheet([FromBody] ApproveLedVehicleRequest request)
        //{
        //    if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
        //        string.IsNullOrWhiteSpace(request.AvakRefId) ||
        //        string.IsNullOrWhiteSpace(request.JobNo) ||
        //        string.IsNullOrWhiteSpace(request.ApprovalAction) ||
        //        string.IsNullOrWhiteSpace(request.ApprovedByUserId) ||
        //        string.IsNullOrWhiteSpace(request.ApprovedByUsername))
        //    {
        //        return BadRequest("All required fields must be provided.");
        //    }

        //    if (request.ApprovalAction != "A" && request.ApprovalAction != "R")
        //    {
        //        return BadRequest("approval_action must be 'A' or 'R'.");
        //    }

        //    try
        //    {
        //        //var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        //        //request.ApprovedByIp = ipAddress; // override with real client IP

        //        var response = await _iODTransaction.ApproveNotesheetAsync(request);

        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //       // _logger.LogError(ex, "Error in ApproveNotesheet endpoint");
        //        return StatusCode(500, new { message = "An error occurred while processing the approval."+ex });
        //    }
        //}

        //[HttpPost("lvworkorder")]
        //public async Task<IActionResult> Allocate([FromBody] JobAllocationAllocateRequest request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(new ApiResponse
        //        {
        //            Success = false,
        //            Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
        //        });
        //    }

        //    try
        //    {
        //        var allocatedVendors = await _iODTransaction.AllocateLvJob(request);
        //        return Ok(new ApiResponse
        //        {
        //            Success = true,
        //            Message = $"Successfully allocated {allocatedVendors} vendors",
        //            Data = new { AllocatedVendorsCount = allocatedVendors }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // _logger.LogError(ex, "Error in Allocate");
        //        return StatusCode(500, new ApiResponse
        //        {
        //            Success = false,
        //            Message = "Internal server error during allocation",
        //            Data = ex.Message
        //        });
        //    }
        //}

        [HttpGet("getlvworkorder")]
        public async Task<IActionResult> GetLVWo( int? agencyId = null)
        {
            var data = await _iODTransaction.GetLVWo( agencyId);
            return Ok(data);
        }

        [HttpGet("getlvworkorderdetail")]
        public async Task<IActionResult> GetLVWo(string wono, string jobno)
        {
            var data = await _iODTransaction.GetLVWoDetail(wono,jobno);
            return Ok(data);
        }
        [HttpGet("lv-work-order-print")]
        public async Task<IActionResult> GetLVWorkorderPrint(
    string financialYear,
    string jobNo,
    string avakRefId,
    string woNo,
    int agency_id)
        {
            var data = await _iODTransaction.GetLVWorkorderPrint(
                financialYear, jobNo, avakRefId, woNo,agency_id);

            return Ok(data);
        }

        //      [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        //      [RequestSizeLimit(52428800)]
        //      [HttpPost("dbsavecounter")]
        //      public async Task<IActionResult> DBSaveCounter(
        //[FromForm] OutDoorDBCounterModel model,
        //[FromForm] List<IFormFile> files)
        //      {
        //          try
        //          {
        //              var uploadResult = await _uploadService.UploadLikeNewsClipAsync(files, "DisplayBoardCounter");

        //              if (!uploadResult.Status)
        //                  return BadRequest(uploadResult.Message);

        //              model.upload_doc_path = uploadResult.UploadedFiles.Any()
        //                                      ? string.Join(",", uploadResult.UploadedFiles)
        //                                      : null;

        //              var result = await _iODTransaction.SaveDbCounter(model);
        //              return Ok(result);
        //          }
        //          catch (Exception ex)
        //          {
        //              // ✅ Centralized error log
        //              _errorLog.WriteError(
        //                  ex,
        //                  nameof(SaveCounter),
        //                  $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
        //              );

        //              return StatusCode(500, "An error occurred while saving counter details.");
        //          }
        //      }


        [HttpGet("edit-odm-db-counter/{id?}")]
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
        [HttpPost("odm_db-job-allocation-save")]
        public async Task<IActionResult> SaveDBJobAllocation([FromBody] ODMDBJobAllocationRequest request)
        {
            try
            {
                if (request == null || request.DetailList == null || !request.DetailList.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid request or empty DetailList"
                    });
                }

                var result = await _iODTransaction.SaveDBJobAllocationAsync(request);

                return Ok(new
                {
                    success = true,
                    message = "Saved successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    data = ex.Message
                });
            }
        }


        [HttpPost("forward-odm-db")]
        public async Task<IActionResult> ForwardODMDb([FromBody] ODMDbForwardRequest request)
        {
           // var result = await _iODTransaction.ForwardODMDbAsync(request);

            try
            {
                var result = await _iODTransaction.ForwardODMDbAsync(request);

                if (result == 1)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Forwarded successfully"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Forward failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    data = ex.Message
                });
            }

            
        }


        [HttpPost("odm-db-allocate-vendor")]
        public async Task<IActionResult> AllocateDBVendor([FromBody] AllocateDBVendorRequest request)
        {
            try
            {
                var result = await _iODTransaction.AllocateDBVendorAsync(request);

                if (result == 1)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Vendor allocated successfully"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Vendor allocation failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error",
                    data = ex.Message
                });
            }
        }

        [HttpPost("odm-db-approve-job-allocation")]
        public async Task<IActionResult> ApproveDBJobAllocation([FromBody] DBJobAllocationApproveRequest request)
        {
            try
            {
                var result = await _iODTransaction.ApproveDBJobAllocation(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("odm-db-notesheet-process")]
        public async Task<IActionResult> ProcessDBNotesheet(
    [FromBody] DBJobAllocationNotesheetRequest request)
        {
            try
            {
                var result = await _iODTransaction.ProcessDBNotesheet(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("odm-db-generate-ro")]
        public async Task<IActionResult> GenerateDBRO([FromBody] GenerateDBRORequest request)
        {
            try
            {
                var result = await _iODTransaction.GenerateDBROAsync(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        //[HttpPost("savedbjoballocationdetails")]
        //[RequestSizeLimit(50 * 1024 * 1024)] // 50 MB if needed
        //public async Task<IActionResult> SaveDbJobAllocationDetails([FromBody] JobAllocationDbSaveRequest request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(new ApiResponse
        //        {
        //            Success = false,
        //            Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
        //        });
        //    }

        //    if (request.Details == null || !request.Details.Any())
        //    {
        //        return BadRequest(new ApiResponse
        //        {
        //            Success = false,
        //            Message = "At least one detail row is required"
        //        });
        //    }

        //    try
        //    {
        //        var rowsInserted = await _iODTransaction.SaveDbJobAllocationDetails(request);

        //        return Ok(new ApiResponse
        //        {
        //            Success = true,
        //            Message = $"Successfully saved {rowsInserted} detail rows (pending allocation)",
        //            Data = new { RowsInserted = rowsInserted }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // _logger.LogError(ex, "Error in SaveDbJobAllocationDetails");
        //        return StatusCode(500, new ApiResponse
        //        {
        //            Success = false,
        //            Message = "Internal server error while saving DB job allocation details",
        //            Data = ex.Message
        //        });
        //    }
        //}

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
        //     [HttpPost("dbnotesheetprocess")]
        //     public async Task<IActionResult> ProcessDbNotesheet([FromBody] NotesheetDbRequest request)
        //     {
        //         if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
        //             string.IsNullOrWhiteSpace(request.AvakRefId) ||
        //             string.IsNullOrWhiteSpace(request.JobNo))
        //         {
        //             return BadRequest(new { message = "FinancialYear, AvakRefId, and JobNo are required" });
        //         }

        //         if (string.IsNullOrWhiteSpace(request.NotesheetByUserId))
        //         {
        //             return BadRequest(new { message = "NotesheetByUserId is required" });
        //         }

        //         var summary = await _iODTransaction.ProcessDbNotesheetPhase(
        //             request.FinancialYear,
        //             request.AvakRefId,
        //             request.JobNo,
        //             request.NotesheetByUserId,
        //             request.NotesheetByUsername ?? "System",
        //             request.NotesheetByIp ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
        //             request.Details ?? new List<JobAllocationDbSubDetail>()
        //         );

        //         return Ok(new
        //         {
        //             status = 200,
        //             message = "Notesheet phase processed successfully for DB allocation",
        //             removedToHistory = summary.RecordsRemovedToHistory,
        //             added = summary.RecordsAdded,
        //             notesheetUpdated = summary.RecordsWithNotesheetY
        //         });
        //     }

        //     [HttpPost("approvedisplayboard")]
        //     [ProducesResponseType(typeof(ApproveDBResponse), StatusCodes.Status200OK)]
        //     [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //     [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //     public async Task<IActionResult> ApproveDbNotesheet([FromBody] ApproveDBRequest request)
        //     {
        //         if (string.IsNullOrWhiteSpace(request.FinancialYear) ||
        //             string.IsNullOrWhiteSpace(request.AvakRefId) ||
        //             string.IsNullOrWhiteSpace(request.JobNo) ||
        //             string.IsNullOrWhiteSpace(request.ApprovalAction) ||
        //             string.IsNullOrWhiteSpace(request.ApprovedByUserId) ||
        //             string.IsNullOrWhiteSpace(request.ApprovedByUsername))
        //         {
        //             return BadRequest("All required fields must be provided.");
        //         }

        //         if (request.ApprovalAction != "A" && request.ApprovalAction != "R")
        //         {
        //             return BadRequest("approval_action must be 'A' or 'R'.");
        //         }

        //         try
        //         {
        //             //var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        //             //request.ApprovedByIp = ipAddress; // override with real client IP

        //             var response = await _iODTransaction.ApproveDBNotesheetAsync(request);

        //             return Ok(response);
        //         }
        //         catch (Exception ex)
        //         {
        //             // _logger.LogError(ex, "Error in ApproveNotesheet endpoint");
        //             return StatusCode(500, new { message = "An error occurred while processing the approval." + ex });
        //         }
        //     }

        //     [HttpPost("dbworkorder")]
        //     public async Task<IActionResult> DbAllocate([FromBody] JobAllocationAllocateRequest request)
        //     {
        //         if (!ModelState.IsValid)
        //         {
        //             return BadRequest(new ApiResponse
        //             {
        //                 Success = false,
        //                 Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
        //             });
        //         }

        //         try
        //         {
        //             var allocatedVendors = await _iODTransaction.AllocateDbJob(request);
        //             return Ok(new ApiResponse
        //             {
        //                 Success = true,
        //                 Message = $"Successfully allocated {allocatedVendors} vendors",
        //                 Data = new { AllocatedVendorsCount = allocatedVendors }
        //             });
        //         }
        //         catch (Exception ex)
        //         {
        //             // _logger.LogError(ex, "Error in Allocate");
        //             return StatusCode(500, new ApiResponse
        //             {
        //                 Success = false,
        //                 Message = "Internal server error during allocation",
        //                 Data = ex.Message
        //             });
        //         }
        //     }

        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        [RequestSizeLimit(52428800)]
        [HttpPost("savebuscounter")]
        public async Task<IActionResult> SaveBusCounter(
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


        [HttpGet("editbusoutdoorcounter/{id?}")]
        public async Task<IActionResult> EditBusOutDoorCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorBusCounter(id);
            return Ok(data);
        }

        [HttpGet("getoutdoorbuscounter")]
        public async Task<IActionResult> GetOutDoorBusCounter(int? id = null)
        {
            var data = await _iODTransaction.GetOutDoorBusCounter(id);
            return Ok(data);
        }




     

    }
}
