using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutDoorMedia.Core;
using OutDoorMedia.Model.Entities.Master;
using OutDoorMedia.Repository.Repositories.Interfaces;
using OutDoorMedia.Repository.Repositories.Repository;
using System.Data.SqlClient;
using System.Security.Claims;
using Microsoft.Data.SqlClient;

namespace OutDoorMedia.API.Controllers
{

  


    [Route("api/[controller]")]
    [ApiController]
    public class ManageMasterController : ControllerBase
    {

        public IConfiguration _configuration;
        private IMasterDataRepository _imasterDataRepository;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly CommonFileUploadService _fileUploadService;
        public ManageMasterController(IMasterDataRepository imasterDataRepository ,IConfiguration configuration, IWebHostEnvironment hostingEnvironment, CommonFileUploadService fileUploadService)
        {
            _imasterDataRepository = imasterDataRepository;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _fileUploadService = fileUploadService;
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("getdistrictname")]
        [ProducesResponseType(typeof(APIResponsed<List<Districtmodel>>), 200)]
        public async Task<IActionResult> GetDistrictname()
        {
            try
            {
                var Districtsnames = await _imasterDataRepository.GetDistrictname();

                var response = new APIResponsed<List<Districtmodel>>
                {
                    Result = Districtsnames.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
          //      _errorLog.WriteError(
          //    ex,
          //    nameof(GetDistrictname),
          //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
          //);
                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching newspapers: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }

        [HttpGet]
        [Route("getservicetype")]
        [ProducesResponseType(typeof(APIResponsed<List<ServiceTypeModel>>), 200)]
        public async Task<IActionResult> GetServiceType(string avak_cate_id)
        {
            try
            {
                var Districtsnames = await _imasterDataRepository.GetServiceType(avak_cate_id);

                var response = new APIResponsed<List<ServiceTypeModel>>
                {
                    Result = Districtsnames.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                //      _errorLog.WriteError(
                //    ex,
                //    nameof(GetDistrictname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);
                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching newspapers: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("getstatename")]
        [ProducesResponseType(typeof(APIResponsed<List<Statemodel>>), 200)]
        public async Task<IActionResult> GetStatename()
        {
            try
            {
                var Statesnames = await _imasterDataRepository.GetStatename();

                var response = new APIResponsed<List<Statemodel>>
                {
                    Result = Statesnames.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                //      _errorLog.WriteError(
                //    ex,
                //    nameof(GetDistrictname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);
                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching newspapers: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }



        /* ================= CREATE ================= */
        [HttpPost("createagency")]
        public async Task<IActionResult> Create([FromBody] AgencyCreateDTO dto)
        {
            try
            {
                var result = await _imasterDataRepository.InsertAgency(dto);

                return Ok(new APIResponsed<int>
                {
                    Result = result,
                    Status = 200,
                    Message = "Agency created successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponsed<string>
                {
                    Status = 400,
                    Message = ex.Message
                });
            }
        }

        /* ================= UPDATE ================= */
        [HttpPut("updateagency")]
        public async Task<IActionResult> Update([FromBody] AgencyModel model)
        {
            try
            {
                var result = await _imasterDataRepository.UpdateAgency(model);

                return Ok(new APIResponsed<int>
                {
                    Result = result,
                    Status = 200,
                    Message = "Agency updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponsed<string>
                {
                    Status = 400,
                    Message = ex.Message
                });
            }
        }

        /* ================= DELETE ================= */
        [HttpDelete("deleteagency/{id}")]
        public async Task<IActionResult> Delete([FromBody] AgencyDeleteDTO model)
        {
            try
            {
                await _imasterDataRepository.DeleteAgency(model);

                return Ok(new APIResponsed<string>
                {
                    Result = "Success",
                    Status = 200,
                    Message = "Agency deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponsed<string>
                {
                    Status = 400,
                    Message = ex.Message
                });
            }
        }

        /* ================= GET BY ID ================= */
        [HttpGet("getagencybyid{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _imasterDataRepository.GetAgencyById(id);

                return Ok(new APIResponsed<AgencyModel>
                {
                    Result = data,
                    Status = 200,
                    Message = "Agency fetched successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponsed<string>
                {
                    Status = 400,
                    Message = ex.Message
                });
            }
        }

        /* ================= GET ALL ================= */
        [HttpGet("allagency")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _imasterDataRepository.GetAllAgencies();

                return Ok(new APIResponsed<List<AgencyModel>>
                {
                    Result = data,
                    Status = 200,
                    Message = "Agencies fetched successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponsed<string>
                {
                    Status = 400,
                    Message = ex.Message
                });
            }
        }

        /* ================= PAGINATION + SEARCH ================= */
        [HttpPost("searchagency")]
        public async Task<IActionResult> GetPaged([FromBody] PaginationRequest request)
        {
            var result = await _imasterDataRepository.GetAgenciesPaged(
                request.PageNumber,
                request.PageSize,
                request.SearchText
            );

            return Ok(new APIResponsed<PagedResult<AgencyModel>>
            {
                Result = new PagedResult<AgencyModel>
                {
                    Data = result.Data,
                    TotalCount = result.TotalCount
                },
                Status = 200,
                Message = "Agencies fetched successfully"
            });
        }


        [HttpGet("getagencybyserviceid/{serviceId}")]
        public async Task<IActionResult> GetAgencyByService(string serviceId)
        {
            try
            {
                var agencies = await _imasterDataRepository.GetAgenciesByService(serviceId);

                if (agencies != null && agencies.Any())
                {
                    return Ok(new
                    {
                        result = agencies,
                        status = 200,
                        message = "Agencies fetched successfully"
                    });
                }

                return Ok(new
                {
                    result = new List<object>(),
                    status = 404,
                    message = "No agencies found for this service"
                });
            }
            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(GetAgencyByService),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, new
                {
                    status = 500,
                    message = "Error while fetching agencies"
                });
            }
        }


        //[HttpPost("createdisplayboard")]
        //public async Task<IActionResult> CreateDisplayBoard([FromBody] DisplayBoardCreateDTO dto)
        //{
        //    try
        //    {
        //        var result = await _imasterDataRepository.InsertDisplayBoard(dto);

        //        return Ok(new APIResponsed<int>
        //        {
        //            Result = result,
        //            Status = 200,
        //            Message = "Display board created successfully"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new APIResponsed<string>
        //        {
        //            Status = 400,
        //            Message = ex.Message
        //        });
        //    }
        //}


        //[Authorize]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)] // 50 MB
        [RequestSizeLimit(52428800)]
        [Consumes("multipart/form-data")]
        [HttpPost("createdisplayboard")]
        public async Task<IActionResult> CreateDisplayBoard(
    [FromForm] DisplayBoardCreateDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new { message = "Invalid request data" });

                /* ================= FILE UPLOAD ================= */

                if (dto.photoFile != null && dto.photoFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var fileExtension = Path.GetExtension(dto.photoFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                        return BadRequest(new { message = "Only jpg, jpeg, png allowed" });

                    // 🔥 FIXED PHYSICAL PATH (AS REQUESTED)
                    string uploadRootPath = @"D:\Websites\OutdoorMedia\Uploads\DisplayBoradPhoto";

                    if (!Directory.Exists(uploadRootPath))
                        Directory.CreateDirectory(uploadRootPath);

                    string uniqueFileName =
                        $"{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileNameWithoutExtension(dto.photoFile.FileName)}{fileExtension}";

                    string fileSavePath = Path.Combine(uploadRootPath, uniqueFileName);

                    using (var stream = new FileStream(fileSavePath, FileMode.Create))
                    {
                        await dto.photoFile.CopyToAsync(stream);
                    }

                    // ✅ Save ONLY filename or relative path (your choice)
                    dto.PhotoPath = $"/Uploads/DisplayBoradPhoto/{uniqueFileName}";
                    
                }

                var result = await _imasterDataRepository.InsertDisplayBoard(dto);

                return Ok(new APIResponsed<int>
                {
                    Result = result,
                    Status = 200,
                    Message = "Display board created successfully"
                });
            }
            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(CreateDisplayBoard),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, new APIResponsed<string>
                {
                    Status = 500,
                    Message = ex.Message
                });
            }
        }


        [HttpGet("getdisplayboard/{id}")]
        public async Task<IActionResult> GetDisplayBoard(int id)
        {
            var result = await _imasterDataRepository.GetDisplayBoardById(id);

            return Ok(new APIResponsed<object>
            {
                Result = result,
                Status = 200,
                Message = "Display board fetched successfully"
            });
        }

       
        //[Authorize]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)] // 50 MB
        [RequestSizeLimit(52428800)]
        [Consumes("multipart/form-data")]
        [HttpPut("updatedisplayboard")]
        public async Task<IActionResult> UpdateDisplayBoard(
    [FromForm] DisplayBoardUpdateDTO dto)
        {
            try
            {
                if (dto == null || dto.DisplayBoardID <= 0)
                    return BadRequest(new { message = "Invalid request data" });

                /* ================= FILE UPLOAD (OPTIONAL) ================= */

                if (dto.photoFile != null && dto.photoFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var fileExtension = Path.GetExtension(dto.photoFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                        return BadRequest(new { message = "Only jpg, jpeg, png allowed" });

                    string uploadRootPath = @"D:\Websites\OutdoorMedia\Uploads\DisplayBoradPhoto";

                    if (!Directory.Exists(uploadRootPath))
                        Directory.CreateDirectory(uploadRootPath);

                    string uniqueFileName =
                        $"{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileNameWithoutExtension(dto.photoFile.FileName)}{fileExtension}";

                    string fileSavePath = Path.Combine(uploadRootPath, uniqueFileName);

                    using (var stream = new FileStream(fileSavePath, FileMode.Create))
                    {
                        await dto.photoFile.CopyToAsync(stream);
                    }

                    // ✅ overwrite PhotoPath only when new file uploaded
                    dto.PhotoPath = $"/Uploads/DisplayBoradPhoto/{uniqueFileName}";
                }

                /* ================= DB UPDATE ================= */

                var result = await _imasterDataRepository.UpdateDisplayBoard(dto);

                return Ok(new APIResponsed<int>
                {
                    Result = result,
                    Status = 200,
                    Message = "Display board updated successfully"
                });
            }
            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(UpdateDisplayBoard),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, new APIResponsed<string>
                {
                    Status = 500,
                    Message = ex.Message
                });
            }
        }


        //[HttpGet("getalldisplayboards")]
        //public async Task<IActionResult> GetAllDisplayBoards([FromQuery] string? searchText)
        //{
        //    var result = await _imasterDataRepository.GetAllDisplayBoards(searchText);

        //    return Ok(new APIResponsed<IEnumerable<DisplayBoardListDTO>>
        //    {
        //        Result = result,
        //        Status = 200,
        //        Message = "Display boards fetched successfully"
        //    });
        //}


        //[Authorize]
        [HttpPost("getalldisplayboards")]
        public async Task<IActionResult> GetAllDisplayBoards([FromBody] AgencyFilter filter)
        {
            try
            {
                var boards = await _imasterDataRepository.GetAllDisplayBoards(filter?.AgencyIds);

                if (boards != null && boards.Any())
                {
                    var result = boards.Select(db => new
                    {
                        db.DisplayBoardID,
                        db.DisplayBoardNo,

                        db.AgencyID,
                        db.AgencyName,

                        db.LocationName,
                        db.City,
                        db.LocationType,

                        db.StateCode,
                        db.StateName,
                        db.DistrictId,
                        db.DistrictName,

                        db.MediaType,
                        db.IsAvailable,

                        db.Facing,
                        db.StartTime,
                        db.EndTime,
                        db.TimeDuration,

                        db.RatePerMonth,
                        db.ValidityFrom,
                        db.ValidityTo,
                        db.DisplayBoardSpecification,

                        Imagepath = string.IsNullOrEmpty(db.PhotoPath)
                            ? null
                            : _configuration["RootImagePathUrl"] + db.PhotoPath,

                        db.CreatedIpAddress,
                        db.ModifiedIpAddress,
                        db.CreatedDate
                    });

                    return Ok(new
                    {
                        result,
                        status = 200,
                        message = "Display boards fetched successfully"
                    });
                }

                return Ok(new
                {
                    result = new object[] { },
                    status = 500,
                    message = "No display board found"
                });
            }
            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(GetAllDisplayBoards),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, "An error occurred while fetching display boards.");
            }
        }


        //[Consumes("multipart/form-data")]
        //[HttpPost("createledVehicle")]
        //public async Task<IActionResult> Create([FromForm] LedVehicleCreateDTO dto)
        //{
        //    if (dto.RcPhotoFile != null)
        //    {
        //        string folder = @"D:\Websites\OutdoorMedia\Uploads\LedVehicleRC";
        //        Directory.CreateDirectory(folder);

        //        string ext = Path.GetExtension(dto.RcPhotoFile.FileName);
        //        string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{ext}";
        //        string path = Path.Combine(folder, fileName);

        //        using var fs = new FileStream(path, FileMode.Create);
        //        await dto.RcPhotoFile.CopyToAsync(fs);

        //        dto.RcPhotoPath = $"/Uploads/LedVehicleRC/{fileName}";
        //    }

        //    var id = await _imasterDataRepository.InsertLedVehicle(dto);

        //    return Ok(new { status = 200, result = id, message = "Vehicle added successfully" });
        //}



        [Consumes("multipart/form-data")]
        [HttpPost("createledVehicle")]
        public async Task<IActionResult> Create([FromForm] LedVehicleCreateDTO dto)
        {
            // ✅ RC Upload
            if (dto.RcPhotoFile != null)
            {
                var rcResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.RcPhotoFile },
                    "LedVehicleRC"
                );

                if (!rcResult.Status)
                    return BadRequest(rcResult.Message);

                dto.RcPhotoPath = rcResult.UploadedFiles.FirstOrDefault();
            }

            // ✅ Fitness Upload
            if (dto.FitnessFile != null)
            {
                var fitnessResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.FitnessFile },
                    "LedVehicleFitness"
                );

                if (!fitnessResult.Status)
                    return BadRequest(fitnessResult.Message);

                dto.FitnessPath = fitnessResult.UploadedFiles.FirstOrDefault();
            }

            // ✅ Insurance Upload
            if (dto.InsuranceFile != null)
            {
                var insuranceResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.InsuranceFile },
                    "LedVehicleInsurance"
                );

                if (!insuranceResult.Status)
                    return BadRequest(insuranceResult.Message);

                dto.InsurancePath = insuranceResult.UploadedFiles.FirstOrDefault();
            }

            var id = await _imasterDataRepository.InsertLedVehicle(dto);

            //return Ok(new
            //{
            //    status = 200,
            //    result = id,
            //    message = "Vehicle added successfully"
            //});

            if (id == -1)
            {
                return Conflict(new
                {
                    status = 409,
                    result = id,
                    message = "Vehicle number already exists"
                });
            }

            return Ok(new
            {
                status = 200,
                result = id,
                message = "Vehicle added successfully"
            });
        }


        /* ================= UPDATE ================= */
        [Consumes("multipart/form-data")]
        [HttpPut("updateledVehicle")]
        public async Task<IActionResult> Update([FromForm] LedVehicleUpdateDTO dto)
        {
            if (dto.RcPhotoFile != null)
            {
                string folder = @"D:\Websites\OutdoorMedia\Uploads\LedVehicleRC";
                Directory.CreateDirectory(folder);

                string ext = Path.GetExtension(dto.RcPhotoFile.FileName);
                string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{ext}";
                string path = Path.Combine(folder, fileName);

                using var fs = new FileStream(path, FileMode.Create);
                await dto.RcPhotoFile.CopyToAsync(fs);

                dto.RcPhotoPath = $"/Uploads/LedVehicleRC/{fileName}";
            }

            var id = await _imasterDataRepository.UpdateLedVehicle(dto);
            return Ok(new { status = 200, result = id, message = "Vehicle updated successfully" });
        }

        /* ================= GET ALL ================= */
        //[HttpGet("get-all-ledVehicle")]
        //public async Task<IActionResult> GetAllLedVeichile(int? agencyid)
        //{
        //    var list = await _imasterDataRepository.GetAllLedVehicles(agencyid);
        //    return Ok(new { status = 200, result = list });
        //}


        [HttpPost("get-all-led-vehicle")]
        public async Task<IActionResult> GetAllLedVehicles([FromBody] AgencyFilter filter)
        {
            var list = await _imasterDataRepository.GetAllLedVehicles(filter?.AgencyIds);
            return Ok(new { status = 200, result = list });
        }

        /* ================= GET BY ID ================= */
        [HttpGet("getledVehicle/{id}")]
        public async Task<IActionResult> GetLedVeichileById(int id)
        {
            var data = await _imasterDataRepository.GetLedVehicleById(id);
            return Ok(new { status = 200, result = data });
        }



        [HttpPost("savefinancialyear")]
        public async Task<IActionResult> Save([FromBody] FinancialYearDTO dto)
        {
            var id = await _imasterDataRepository.SaveFinancialYear(dto);
            return Ok(new { status = 200, id });
        }

        [HttpGet("getfinancialyear")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _imasterDataRepository.GetFinancialYears());
        }

        [HttpPost("createinitialstartingno")]
        public async Task<IActionResult> Create([FromBody] InitialStartingNoCreateDTO dto)
        {
            try
            {
                //dto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM"; // or your auth way
                //dto.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var id = await _imasterDataRepository.InsertInitialStartingNo(dto);

                return Ok(new
                {
                    status = 200,
                    result = id,
                    message = "Record added successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updateinitialstartingno")]
        public async Task<IActionResult> Update([FromBody] InitialStartingNoUpdateDTO dto)
        {
            try
            {
                //dto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";
                //dto.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var id = await _imasterDataRepository.UpdateInitialStartingNo(dto);

                return Ok(new
                {
                    status = 200,
                    result = id,
                    message = "Record updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallinitialstartingno")]
        public async Task<IActionResult> GetAllInitialStartingNo()
        {
            var list = await _imasterDataRepository.GetAllInitialStartingNo();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getinitialstartingno/{sno}")]
        public async Task<IActionResult> GetBySno(string sno)
        {
            var data = await _imasterDataRepository.GetInitialStartingNoBySno(sno);

            if (data == null)
                return NotFound(new { status = 404, message = "Record not found" });

            return Ok(new { status = 200, result = data });
        }


        [HttpPost("createfileextension")]
        public async Task<IActionResult> Create([FromBody] UploadFileExtensionCreateDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.status))
                    dto.status = "ACTIVE";

                var result = await _imasterDataRepository.InsertUploadFileExtension(dto);
                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "File extension added successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updatefileextension")]
        public async Task<IActionResult> Update([FromBody] UploadFileExtensionUpdateDTO dto)
        {
            try
            {
                var result = await _imasterDataRepository.UpdateUploadFileExtension(dto);
                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "File extension updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallfileextension")]
        public async Task<IActionResult> GetAllFileExtension()
        {
            var list = await _imasterDataRepository.GetAllUploadFileExtensions();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getfileextension/{sno}")]
        public async Task<IActionResult> GetBySnofileextension(string sno)
        {
            var data = await _imasterDataRepository.GetUploadFileExtensionBySno(sno);

            if (data == null)
                return NotFound(new { status = 404, message = "Record not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deletefileextension/{sno}")]
        public async Task<IActionResult> Deletefileextension(string sno)
        {
            var result = await _imasterDataRepository.DeleteUploadFileExtension(sno);
            return Ok(new
            {
                status = 200,
                result = result,
                message = "File extension deactivated successfully"
            });
        }



        [HttpPost("createlettertype")]
        public async Task<IActionResult> CreateLetterType([FromBody] LetterTypeCreateDTO dto)
        {
            try
            {
                //dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                if (!dto.status.HasValue) dto.status = 1;

                var result = await _imasterDataRepository.InsertLetterType(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Letter type created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updatelettertype")]
        public async Task<IActionResult> UpdateLetterType([FromBody] LetterTypeUpdateDTO dto)
        {
            try
            {
                //dto.modify_ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = await _imasterDataRepository.UpdateLetterType(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Letter type updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getalllettertype")]
        public async Task<IActionResult> GetAllLetterType()
        {
            var list = await _imasterDataRepository.GetAllLetterTypes();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getlettertype/{letterCode}")]
        public async Task<IActionResult> GetByLetterTypeCode(string letterCode)
        {
            var data = await _imasterDataRepository.GetLetterTypeByCode(letterCode);

            if (data == null)
                return NotFound(new { status = 404, message = "Letter type not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deletelettertype/{letterCode}")]
        public async Task<IActionResult> DeleteLetterType(string letterCode)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
            var result = await _imasterDataRepository.DeleteLetterType(letterCode, ip);

            return Ok(new
            {
                status = 200,
                result = result,
                message = "Letter type deactivated successfully"
            });
        }

        [HttpPost("createAdvtCaptions")]
        public async Task<IActionResult> CreateAdvtCaptions([FromBody] AdvtCaptionCreateDTO dto)
        {
            try
            {
              //  dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                if (!dto.status.HasValue) dto.status = 1;

                var result = await _imasterDataRepository.InsertAdvtCaption(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Advertisement caption created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updateAdvtCaptions")]
        public async Task<IActionResult> UpdateAdvtCaptions([FromBody] AdvtCaptionUpdateDTO dto)
        {
            try
            {
                //dto.modify_ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = await _imasterDataRepository.UpdateAdvtCaption(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Advertisement caption updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallAdvtCaptions")]
        public async Task<IActionResult> GetAllAdvtCaptions(string? allowedRefCateId = null)
        {
            var list = await _imasterDataRepository.GetAllAdvtCaptions(allowedRefCateId);
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getAdvtCaptions/{captionCd}")]
        public async Task<IActionResult> GetAdvtCaptionsByCd(string captionCd)
        {
            var data = await _imasterDataRepository.GetAdvtCaptionByCd(captionCd);

            if (data == null)
                return NotFound(new { status = 404, message = "Caption not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deleteAdvtCaptions/{captionCd}")]
        public async Task<IActionResult> DeleteAdvtCaptions(string captionCd)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
            var result = await _imasterDataRepository.DeleteAdvtCaption(captionCd, ip);

            return Ok(new
            {
                status = 200,
                result = result,
                message = "Advertisement caption deactivated successfully"
            });
        }


        [HttpPost("createtPrintingCategory")]
        public async Task<IActionResult> CreatetPrintingCategory([FromBody] PrintingCategoryCreateDTO dto)
        {
            try
            {
               // dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                if (!dto.status.HasValue) dto.status = 1;

                var result = await _imasterDataRepository.InsertPrintingCategory(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Printing category created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updatetPrintingCategory")]
        public async Task<IActionResult> UpdatetPrintingCategory([FromBody] PrintingCategoryUpdateDTO dto)
        {
            try
            {
                //dto.modify_ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = await _imasterDataRepository.UpdatePrintingCategory(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Printing category updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getalltPrintingCategory")]
        public async Task<IActionResult> GetAlltPrintingCategory()
        {
            var list = await _imasterDataRepository.GetAllPrintingCategories();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("gettPrintingCategoryById/{printingCd}")]
        public async Task<IActionResult> GetByCd(string printingCd)
        {
            var data = await _imasterDataRepository.GetPrintingCategoryByCd(printingCd);

            if (data == null)
                return NotFound(new { status = 404, message = "Printing category not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deletetPrintingCategory/{printingCd}")]
        public async Task<IActionResult> Delete(string printingCd)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
            var result = await _imasterDataRepository.DeletePrintingCategory(printingCd, ip);

            return Ok(new
            {
                status = 200,
                result = result,
                message = "Printing category deactivated successfully"
            });
        }


        [HttpPost("createTaxMaster")]
        public async Task<IActionResult> CreateTaxMaster([FromBody] TaxMasterCreateDTO dto)
        {
            try
            {
              //  dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                //dto.status ??= "A";
                //dto.display_status ??= "Y";

                var result = await _imasterDataRepository.InsertTaxMaster(dto);

                return Ok(new { status = 200, result = result, message = "Tax record created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updateTaxMaster")]
        public async Task<IActionResult> UpdateTaxMaster([FromBody] TaxMasterUpdateDTO dto)
        {
            try
            {
                //dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = await _imasterDataRepository.UpdateTaxMaster(dto);

                return Ok(new { status = 200, result = result, message = "Tax record updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallTaxMaster")]
        public async Task<IActionResult> GetAllTaxMaster()
        {
            var list = await _imasterDataRepository.GetAllTaxMaster();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getTaxBySno/{sno}")]
        public async Task<IActionResult> GetTaxBySno(string sno)
        {
            var data = await _imasterDataRepository.GetTaxMasterBySno(sno);
            if (data == null)
                return NotFound(new { status = 404, message = "Tax record not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deleteTax/{sno}")]
        public async Task<IActionResult> DeleteTax(string sno)
        {
            var result = await _imasterDataRepository.DeleteTaxMaster(sno);
            return Ok(new { status = 200, result = result, message = "Tax record deactivated successfully" });
        }


        [HttpPost("createPrintNoteMasterMain")]
        public async Task<IActionResult> CreatePrintNoteMasterMain([FromBody] PrintNoteMasterMainCreateDTO dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.status))
                    dto.status = "A";

                var result = await _imasterDataRepository.InsertPrintNoteMasterMain(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Print note master created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updatePrintNoteMasterMain")]
        public async Task<IActionResult> UpdatePrintNoteMasterMain([FromBody] PrintNoteMasterMainUpdateDTO dto)
        {
            try
            {
                var result = await _imasterDataRepository.UpdatePrintNoteMasterMain(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Print note master updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallPrintNoteMasterMain")]
        public async Task<IActionResult> GetAllPrintNoteMasterMain()
        {
            var list = await _imasterDataRepository.GetAllPrintNoteMasterMain();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getPrintNoteMasterMain/{noteSno}")]
        public async Task<IActionResult> GetPrintNoteMasterMainBySno(string noteSno)
        {
            var data = await _imasterDataRepository.GetPrintNoteMasterMainBySno(noteSno);

            if (data == null)
                return NotFound(new { status = 404, message = "Record not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deletePrintNoteMasterMain/{noteSno}")]
        public async Task<IActionResult> DeletePrintNoteMasterMain(string noteSno)
        {
            var result = await _imasterDataRepository.DeletePrintNoteMasterMain(noteSno);
            return Ok(new
            {
                status = 200,
                result = result,
                message = "Print note master deactivated successfully"
            });
        }


        [HttpPost("createPrintNoteSub")]
        public async Task<IActionResult> CreatePrintNoteSub([FromBody] PrintNoteSubCreateDTO dto)
        {
            try
            {
                var result = await _imasterDataRepository.InsertPrintNoteSub(dto);
                return Ok(new { status = 200, result, message = "Sub item added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updatePrintNoteSub")]
        public async Task<IActionResult> UpdatePrintNoteSub([FromBody] PrintNoteSubUpdateDTO dto)
        {
            try
            {
                var result = await _imasterDataRepository.UpdatePrintNoteSub(dto);
                return Ok(new { status = 200, result, message = "Sub item updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getPrintNoteSubbynote/{noteSno}")]
        public async Task<IActionResult> GetPrintNoteSubByNote(string noteSno)
        {
            var items = await _imasterDataRepository.GetPrintNoteSubByNoteSno(noteSno);
            return Ok(new { status = 200, result = items });
        }

        [HttpGet("gettPrintNoteSubbykeys/{sno}/{noteSno}")]
        public async Task<IActionResult> GettPrintNoteSubByKeys(string sno, string noteSno)
        {
            var item = await _imasterDataRepository.GetPrintNoteSubByKeys(sno, noteSno);
            if (item == null)
                return NotFound(new { status = 404, message = "Sub item not found or inactive" });

            return Ok(new { status = 200, result = item });
        }

        [HttpDelete("deletePrintNoteSub/{sno}/{noteSno}")]
        public async Task<IActionResult> DeletePrintNoteSub(string sno, string noteSno)
        {
            var result = await _imasterDataRepository.DeletePrintNoteSub(sno, noteSno);
            return Ok(new { status = 200, result, message = "Sub item deactivated successfully" });
        }

        [HttpPost("createMasterPermissions")]
        public async Task<IActionResult> CreateMasterPermissions([FromBody] MasterPermissionCreateDTO dto)
        {
            try
            {
                // Set audit fields automatically
                dto.entry_by_user_id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";
                dto.entry_by_user_name = User.Identity?.Name ?? "System User";
                dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                dto.Active ??= "Y";

                var result = await _imasterDataRepository.InsertMasterPermission(dto);

                return Ok(new { status = 200, result, message = "Permission created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updateMasterPermissions")]
        public async Task<IActionResult> UpdateMasterPermissions([FromBody] MasterPermissionUpdateDTO dto)
        {
            try
            {
                // Set audit fields automatically
                dto.modify_by_user_id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "SYSTEM";
                dto.modify_by_user_name = User.Identity?.Name ?? "System User";
                dto.modify_ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = await _imasterDataRepository.UpdateMasterPermission(dto);

                return Ok(new { status = 200, result, message = "Permission updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallMasterPermissions")]
        public async Task<IActionResult> GetAllMasterPermissions()
        {
            var list = await _imasterDataRepository.GetAllMasterPermissions();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("get/{sno}")]
        public async Task<IActionResult> GetMasterPermissionsBySno(int sno)
        {
            var data = await _imasterDataRepository.GetMasterPermissionBySno(sno);
            if (data == null)
                return NotFound(new { status = 404, message = "Record not found or inactive" });
            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deleteMasterPermission/{sno}")]
        public async Task<IActionResult> DeleteMasterPermissions(int sno)
        {
            var result = await _imasterDataRepository.DeleteMasterPermission(sno);
            return Ok(new { status = 200, result, message = "Permission deactivated successfully" });
        }


        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ReceivingModeTypeCreateDTO dto)
        {
            try
            {
                dto.ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                if (!dto.status.HasValue) dto.status = 1;

                var result = await _imasterDataRepository.InsertReceivingModeType(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Receiving mode created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] ReceivingModeTypeUpdateDTO dto)
        {
            try
            {
                dto.modify_ip_address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

                var result = await _imasterDataRepository.UpdateReceivingModeType(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Receiving mode updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallReceivingModeTypes")]
        public async Task<IActionResult> GetAllReceivingModeTypes()
        {
            var list = await _imasterDataRepository.GetAllReceivingModeTypes();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getReceivingModeType/{recCode}")]
        public async Task<IActionResult> GetReceivingModeTypeByCode(string recCode)
        {
            var data = await _imasterDataRepository.GetReceivingModeTypeByCode(recCode);

            if (data == null)
                return NotFound(new { status = 404, message = "Receiving mode not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deleteReceivingModeType/{recCode}")]
        public async Task<IActionResult> DeleteReceivingModeType(string recCode)
        {
            var result = await _imasterDataRepository.DeleteReceivingModeType(recCode);
            return Ok(new
            {
                status = 200,
                result = result,
                message = "Receiving mode deactivated successfully"
            });
        }


        [HttpPost("createFinancialYear")]
        public async Task<IActionResult> CreateFinancialYear([FromBody] FinancialYearCreateDTO dto)
        {
            try
            {
                if (!dto.status.HasValue)
                    dto.status = 1;

                var result = await _imasterDataRepository.InsertFinancialYear(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Financial year created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpPut("updateFinancialYear")]
        public async Task<IActionResult> UpdateFinancialYear([FromBody] FinancialYearUpdateDTO dto)
        {
            try
            {
                var result = await _imasterDataRepository.UpdateFinancialYear(dto);

                return Ok(new
                {
                    status = 200,
                    result = result,
                    message = "Financial year updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 500, message = ex.Message });
            }
        }

        [HttpGet("getallFinancialYear")]
        public async Task<IActionResult> GetAllFinancialYear()
        {
            var list = await _imasterDataRepository.GetAllFinancialYears();
            return Ok(new { status = 200, result = list });
        }

        [HttpGet("getFinancialYear/{sno}")]
        public async Task<IActionResult> GetFinancialYearBySno(string sno)
        {
            var data = await _imasterDataRepository.GetFinancialYearBySno(sno);

            if (data == null)
                return NotFound(new { status = 404, message = "Financial year not found or inactive" });

            return Ok(new { status = 200, result = data });
        }

        [HttpDelete("deleteFinancialYear/{sno}")]
        public async Task<IActionResult> DeleteFinancialYear(string sno)
        {
            var result = await _imasterDataRepository.DeleteFinancialYear(sno);
            return Ok(new
            {
                status = 200,
                result = result,
                message = "Financial year deactivated successfully"
            });
        }

        [HttpGet]
        [Route("getdepartmentname")]
        [ProducesResponseType(typeof(APIResponsed<List<Departmentmodel>>), 200)]
        public async Task<IActionResult> GetDepartmentname()
        {
            try
            {
                var Departmentnames = await _imasterDataRepository.GetDepartments();

                var response = new APIResponsed<List<Departmentmodel>>
                {
                    Result = Departmentnames.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {

        //        _errorLog.WriteError(
        //    ex,
        //    nameof(GetDepartmentname),
        //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
        //);

                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching Department: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }

        [HttpGet]
        [Route("getofficename/{distcode}/{deptcode}")]
        [ProducesResponseType(typeof(APIResponsed<List<Officemodel>>), 200)]
        public async Task<IActionResult> GetOfficename(string distcode,string deptcode)
        {
            try
            {
                var Officenames = await _imasterDataRepository.GetOfficenames(distcode,deptcode);

                var response = new APIResponsed<List<Officemodel>>
                {
                    Result = Officenames.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {

                //        _errorLog.WriteError(
                //    ex,
                //    nameof(GetDepartmentname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching Office: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }

        [HttpGet]
        [Route("getofficelevel/{deptcode}")]
        [ProducesResponseType(typeof(APIResponsed<List<OfficeLevel>>), 200)]
        public async Task<IActionResult> GetOfficelevel(string deptcode)
        {
            try
            {
                var Officelevellist = await _imasterDataRepository.GetOfficelevel( deptcode);

                var response = new APIResponsed<List<OfficeLevel>>
                {
                    Result = Officelevellist.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {

                //        _errorLog.WriteError(
                //    ex,
                //    nameof(GetDepartmentname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching OfficeLevel: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }

        [HttpGet]
        [Route("getclientsection/{distcode}/{deptcode}")]
        [ProducesResponseType(typeof(APIResponsed<List<ClientSection>>), 200)]
        public async Task<IActionResult> GetClientSection(string distcode, string deptcode)
        {
            try
            {
                var clientsection = await _imasterDataRepository.GetClientSection(distcode,deptcode);

                var response = new APIResponsed<List<ClientSection>>
                {
                    Result = clientsection.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {

                //        _errorLog.WriteError(
                //    ex,
                //    nameof(GetDepartmentname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching ClientSection: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }

        [HttpGet]
        [Route("getofficer/{distcode}/{deptcode}")]
        [ProducesResponseType(typeof(APIResponsed<List<Officer>>), 200)]
        public async Task<IActionResult> GetOfficer(string distcode, string deptcode)
        {
            try
            {
                var officer = await _imasterDataRepository.GetOfficer(distcode, deptcode);

                var response = new APIResponsed<List<Officer>>
                {
                    Result = officer.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {

                //        _errorLog.WriteError(
                //    ex,
                //    nameof(GetDepartmentname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching Officer: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }


        [HttpGet]
        [Route("getclientdesignation")]
        [ProducesResponseType(typeof(APIResponsed<List<ClientDesignation>>), 200)]
        public async Task<IActionResult> GetClientDesignation()
        {
            try
            {
                var designation = await _imasterDataRepository.GetClientDesignation();

                var response = new APIResponsed<List<ClientDesignation>>
                {
                    Result = designation.ToList(),
                    Status = 200,
                    Message = "Data fetched successfully."
                };

                return Ok(response);
            }
            catch (Exception ex)
            {

                //        _errorLog.WriteError(
                //    ex,
                //    nameof(GetDepartmentname),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                var errorResponse = new APIResponsed<string>
                {
                    Result = null,
                    Status = 400,
                    Message = "Error in fetching ClientDesignation: " + ex.Message
                };

                return BadRequest(errorResponse);
            }
        }

        [HttpPost]
        [Route("getofficeofficerdata")]
        public async Task<IActionResult> GetOfficerFull([FromBody] OfficerRequestDto request)
        {
            try
            {
                var data = await _imasterDataRepository.GetOfficerFullData(request);

                return Ok(new
                {
                    Status = 200,
                    Message = "Data fetched successfully",
                    Result = data
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 500,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("saveofficeofficer")]
        public async Task<IActionResult> Insert([FromBody] OfficeOfficerInsertRequest request)
        {
            if (request == null)
                return BadRequest(new { Status = 0, Message = "Request cannot be null" });

            var result = await _imasterDataRepository.InsertOfficeOfficerAsync(request);

            if (result.Status == 1)
                return Ok(new { result.Status, result.Message });

            return BadRequest(new { result.Status, result.Message });
        }
        [Consumes("multipart/form-data")]
        [HttpPost("insertScrollerBoard")]
        public async Task<IActionResult> Insert([FromForm] ScrollerBoardRequest request)
        {
            if (request == null)
                return BadRequest(new { Status = 0, Message = "Request cannot be null" });

            if (request.PhotoFile != null)
            {
                var sbResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { request.PhotoFile },
                    "ScrollerBoardImage"
                );

                if (!sbResult.Status)
                    return BadRequest(sbResult.Message);

                request.PhotoPath = sbResult.UploadedFiles.FirstOrDefault();
            }

            var result = await _imasterDataRepository.ManageScrollerBoardAsync(request);

            if (result.Status == 1)
                return Ok(new { result.Status, result.Message });

            return BadRequest(new { result.Status, result.Message });
        }

        // UPDATE
        [HttpPost("updateScrollerBoard")]
        public async Task<IActionResult> Update([FromBody] ScrollerBoardRequest request)
        {
            if (request == null)
                return BadRequest(new { Status = 0, Message = "Request cannot be null" });
            if (request.PhotoFile != null)
            {
                var sbResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { request.PhotoFile },
                    "ScrollerBoardImage"
                );

                if (!sbResult.Status)
                    return BadRequest(sbResult.Message);

                request.PhotoPath = sbResult.UploadedFiles.FirstOrDefault();
            }


            var result = await _imasterDataRepository.ManageScrollerBoardAsync(request);

            if (result.Status == 1)
                return Ok(new { result.Status, result.Message });

            return BadRequest(new { result.Status, result.Message });
        }

        // SELECT ALL
        [HttpGet("ScrollerBoardlist")]
        public async Task<IActionResult> GetAllScrollerBoard()
        {
            var result = await _imasterDataRepository.GetScrollerBoardsAsync(null);
            return Ok(result);
        }

        // SELECT BY ID
        [HttpGet("getScrollerBoard/{id}")]
        public async Task<IActionResult> GetScrollerBoardById(int id)
        {
            var result = await _imasterDataRepository.GetScrollerBoardsAsync(id);
            return Ok(result);
        }

        // DELETE (SOFT)
        [HttpDelete("deleteScrollerBoard/{id}")]
        public async Task<IActionResult> DeleteScrollerBoard(int id)
        {
            var result = await _imasterDataRepository.DeleteScrollerBoardAsync(id);

            if (result.Status == 1)
                return Ok(new { result.Status, result.Message });

            return BadRequest(new { result.Status, result.Message });
        }


        [Consumes("multipart/form-data")]
        [HttpPost("createbusprinting")]
        public async Task<IActionResult> CreateBusPrinting([FromForm] BusPrintingCreateDTO dto)
        {
            // ✅ RC Upload
            if (dto.RcPhotoFile != null)
            {
                var rcResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.RcPhotoFile },
                    "BusPrintingRC"
                );

                if (!rcResult.Status)
                    return BadRequest(rcResult.Message);

                dto.RcPhotoPath = rcResult.UploadedFiles.FirstOrDefault();
            }

            // ✅ Fitness Upload
            if (dto.FitnessFile != null)
            {
                var fitnessResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.FitnessFile },
                    "BusPrintingFitness"
                );

                if (!fitnessResult.Status)
                    return BadRequest(fitnessResult.Message);

                dto.FitnessPath = fitnessResult.UploadedFiles.FirstOrDefault();
            }

            // ✅ Insurance Upload
            if (dto.InsuranceFile != null)
            {
                var insuranceResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.InsuranceFile },
                    "BusPrintingInsurance"
                );

                if (!insuranceResult.Status)
                    return BadRequest(insuranceResult.Message);

                dto.InsurancePath = insuranceResult.UploadedFiles.FirstOrDefault();
            }

            var id = await _imasterDataRepository.InsertBusPrinting(dto);

            return Ok(new
            {
                status = 200,
                result = id,
                message = "Bus added successfully"
            });
        }


        /* ================= UPDATE ================= */
        [Consumes("multipart/form-data")]
        [HttpPut("updatebusprinting")]
        public async Task<IActionResult> UpdateBusPrinting([FromForm] BusPrintingUpdateDTO dto)
        {
            // ✅ RC Upload
            if (dto.RcPhotoFile != null)
            {
                var rcResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.RcPhotoFile },
                    "BusPrintingRC"
                );

                if (!rcResult.Status)
                    return BadRequest(rcResult.Message);

                dto.RcPhotoPath = rcResult.UploadedFiles.FirstOrDefault();
            }

            // ✅ Fitness Upload
            if (dto.FitnessFile != null)
            {
                var fitnessResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.FitnessFile },
                    "BusPrintingFitness"
                );

                if (!fitnessResult.Status)
                    return BadRequest(fitnessResult.Message);

                dto.FitnessPath = fitnessResult.UploadedFiles.FirstOrDefault();
            }

            // ✅ Insurance Upload
            if (dto.InsuranceFile != null)
            {
                var insuranceResult = await _fileUploadService.UploadLikeNewsClipAsync(
                    new List<IFormFile> { dto.InsuranceFile },
                    "BusPrintingInsurance"
                );

                if (!insuranceResult.Status)
                    return BadRequest(insuranceResult.Message);

                dto.InsurancePath = insuranceResult.UploadedFiles.FirstOrDefault();
            }

            var id = await _imasterDataRepository.UpdateBusPrinting(dto);
            return Ok(new { status = 200, result = id, message = "Vehicle updated successfully" });
        }

        /* ================= GET ALL ================= */
        //[HttpGet("get-all-bus")]
        //public async Task<IActionResult> GetAllBus()
        //{
        //    var list = await _imasterDataRepository.GetAllBuses();   
        //    return Ok(new { status = 200, result = list });
        //}


        [HttpGet("get-bus-types")]
        public async Task<IActionResult> GetAllBusTypes()
        {
            try
            {
                var result = await _imasterDataRepository.GetAllBusTypes();
                return Ok(result);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error fetching bus types");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }


        [HttpGet("get-all-bus")]
        public async Task<IActionResult> GetAllBus()
        {
            try
            {
                var result = await _imasterDataRepository.GetAllBuses();

                if (result == null || !result.Any())
                    return NotFound(new { message = "No Bus records found." });

                return Ok(result);
            }
            catch (SqlException ex)
            {
                // Database specific error
                return StatusCode(500, new
                {
                    message = "Database error occurred.",
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                // General error
                return StatusCode(500, new
                {
                    message = "Something went wrong.",
                    error = ex.Message
                });
            }
        }

        /* ================= GET BY ID ================= */
        [HttpGet("getbus/{id}")]
        public async Task<IActionResult> GetBusById(int id)
        {
            var data = await _imasterDataRepository.GetBusById(id);
            return Ok(new { status = 200, result = data });
        }

    }
}
