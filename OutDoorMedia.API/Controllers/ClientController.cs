using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutDoorMedia.Model.Entities.ClientModel;
using OutDoorMedia.Repository.Repositories.Interfaces;
using OutDoorMedia.Repository.Repositories.Repository;

namespace OutDoorMedia.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        public IConfiguration _configuration;
        private IClientRepository _iclientRepository;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly CommonFileUploadService _fileUploadService;
        public ClientController(IClientRepository iclientRepository, IConfiguration configuration, IWebHostEnvironment hostingEnvironment, CommonFileUploadService fileUploadService)
        {
            _iclientRepository = iclientRepository;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _fileUploadService = fileUploadService;
        }

        [HttpGet("getclientnotices")]
        public async Task<IActionResult> GetClientNotices()
        {
            try
            {
                var notices = await _iclientRepository.GetClientNoticesAsync();

                var response = new
                {
                    success = true,
                    data = notices,
                    message = "Client notices fetched successfully"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // _errorLog.WriteError(ex, nameof(GetClientNotices), ...);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching client notices",
                    error = ex.Message
                });
            }
        }

        [HttpGet("getavakcategories")]
        public async Task<IActionResult> GetCreateNewRequest()
        {
            try
            {
                var categories = await _iclientRepository.GetAvakCategoriesAsync();

                var response = new
                {
                    success = true,
                    data = categories,
                    message = "Avak categories fetched successfully"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // _errorLog.WriteError(ex, nameof(GetCreateNewRequest), ...);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching avak categories",
                    error = ex.Message
                });
            }
        }


        [HttpPost("insertclientadvtrequest")]
        public async Task<IActionResult> InsertClientAdvtRequest([FromBody] ClientAdvtRequestDto dto)
        {
            try
            {
               

                var response = await _iclientRepository.ExecuteClientAdvtRequestAsync(dto, "post");

                return Ok(new
                {
                    status = response.Status,
                    message = response.Message,
                    ref_id = response.RefId,
                    ip_used = response.IpUsed
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", details = ex.Message });
            }
        }

        [HttpGet("getclientadvtrequests")]
        public async Task<IActionResult> GetClientAdvtRequests(
            [FromQuery] string user_id,
            [FromQuery] string financial_year,
            [FromQuery] string category = "")
        {
            try
            {
                var data = await _iclientRepository.GetClientAdvtRequestsAsync(user_id, financial_year, category);

                return Ok(new
                {
                    message = "Success",
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", details = ex.Message });
            }
        }

        [HttpGet("getclientadvtrequest/{ref_id}")]
        public async Task<IActionResult> GetClientAdvtRequestById(
            string ref_id,
            [FromQuery] string user_id,
            [FromQuery] string financial_year)
        {
            try
            {
                var record = await _iclientRepository.GetClientAdvtRequestByIdAsync(ref_id, user_id, financial_year);

                return Ok(record ?? new ClientAdvtRequestDto());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", details = ex.Message });
            }
        }

        [HttpPut("updateclientadvtrequest")]
        public async Task<IActionResult> UpdateClientAdvtRequest([FromBody] ClientAdvtRequestDto dto)
        {
            try
            {
               

                var response = await _iclientRepository.ExecuteClientAdvtRequestAsync(dto, "update");

                return Ok(new
                {
                    status = response.Status,
                    message = response.Message,
                    ip_used = response.IpUsed
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", details = ex.Message });
            }
        }

        [HttpDelete("deleteclientadvtrequest/{ref_id}")]
        public async Task<IActionResult> DeleteClientAdvtRequest(
            string ref_id,
            [FromBody] DeleteRequestBody body)
        {
            try
            {
                //var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var dto = new ClientAdvtRequestDto
                {
                    RefId = ref_id,
                    FinancialYear = body.FinancialYear,
                    UserId = body.UserId,
                    DeleteStatus = "Y",
                    IpAddress = body.UserIp
                };

                var response = await _iclientRepository.ExecuteClientAdvtRequestAsync(dto, "delete");

                return Ok(new
                {
                    status = response.Status,
                    ref_id,
                    ip_used = response.IpUsed,
                    message = response.Status == 1 ? $"Deleted successfully (Ref ID: {ref_id})" : "Delete failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", details = ex.Message });
            }
        }


        [HttpGet("getnewspaperswithrates")]
        public async Task<IActionResult> GetNewsPaperWithRates()
        {
            try
            {
                var data = await _iclientRepository.GetNewsPaperWithRatesAsync();

                var response = new
                {
                    success = true,
                    data,
                    message = "News papers with rates fetched successfully"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // _errorLog.WriteError(ex, nameof(GetNewsPaperWithRates), ...);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error fetching news papers with rates",
                    error = ex.Message
                });
            }
        }

        [HttpGet("get-upload-categories")]
        public async Task<IActionResult> GetUploadCategories(
        [FromQuery] string ref_id,
        [FromQuery] string financial_year)
        {
            try
            {
                var categories = await _iclientRepository.GetUploadCategoriesAsync(ref_id, financial_year);

                return Ok(new
                {
                    status = 1,
                    data = categories
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error" });
            }
        }

        // GET Files (action = 'get')
        [HttpGet("get-files/{ref_id}/{financial_year}/{categary_cd}")]
        public async Task<IActionResult> GetFiles(
            string ref_id,
            string financial_year,
            string categary_cd)
        {
            try
            {
                var files = await _iclientRepository.GetFilesAsync(ref_id, financial_year, categary_cd);

                return Ok(new
                {
                    ref_id,
                    financial_year,
                    status = files.Any() ? 1 : 0,
                    data = files
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error" });
            }
        }

        // GET Files by Ref & Category
        [HttpGet("getfilesrefcat/{ref_id}/{categary_cd}")]
        public async Task<IActionResult> GetFilesByRefAndCategory(
            string ref_id,
            string categary_cd)
        {
            try
            {
                var files = await _iclientRepository.GetFilesByRefAndCategoryAsync(ref_id, categary_cd);

                return Ok(files);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error" });
            }
        }

        // UPLOAD FILE (POST with IFormFile)
        [HttpPost("uploadfile")]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        [RequestSizeLimit(52428800)]
        public async Task<IActionResult> UploadFile([FromForm] List<IFormFile> file)
        {
            try
            {
                if (file == null || file.Count == 0)
                    return BadRequest(new { message = "File missing" });

                var form = Request.Form;
                var refId = form["ref_id"];
                var financialYear = form["financial_year"];
                var categoryCd = form["categary_cd"];
                var userId = form["user_id"];
                var userName = form["user_name"] ;

                if (string.IsNullOrEmpty(refId) || string.IsNullOrEmpty(financialYear) ||
                    string.IsNullOrEmpty(categoryCd) || string.IsNullOrEmpty(userId))
                    return BadRequest(new { message = "Missing required fields" });

                var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                // Save file (implement your storage logic)
                var uploadResult =  await _fileUploadService.UploadLikeNewsClipAsync(file, "Client");
                if (!uploadResult.Status)
                    return BadRequest(uploadResult.Message);
               

                var dto = new ClientFileDto
                {
                    RefId = refId,
                    FinancialYear = financialYear,
                    CategoryCd = categoryCd,
                    Sno = 0,
                    LinkName = uploadResult.UploadedFiles.Any()
                                        ? string.Join(",", uploadResult.UploadedFiles)
                                        : null,
                    ContentType = file.FirstOrDefault()?.ContentType,
                    FileSizeInBytes = file.Sum(f => f.Length),
                    UserId = userId,
                    UserName = userName,
                    UserIp = userIp,
                    EntryDate = DateTime.Now,
                    EntryTime = DateTime.Now.ToString("HH:mm:ss")
                };

                var response = await _iclientRepository.ExecuteFileCrudAsync(dto, "post");

                return Ok(new
                {
                    status = response.Status,
                    link_name = response.LinkName,
                    message = "Uploaded successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // UPDATE FILE
        [HttpPut("updatefile")]
        public async Task<IActionResult> UpdateFile(List<IFormFile> file)
        {
            try
            {
                if (file == null || file.Count == 0)
                    return BadRequest(new { error = "File required" });

                var form = Request.Form;
                var refId = form["ref_id"];
                var financialYear = form["financial_year"];
                var snoStr = form["sno"];
                var userId = form["user_id"];
                var userName = form["user_name"];
                var userIp = form["user_ip"];

                if (!int.TryParse(snoStr, out int sno))
                    return BadRequest(new { error = "Invalid sno" });

                // var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var uploadResult = await _fileUploadService.UploadLikeNewsClipAsync(file, "Client");
                if (!uploadResult.Status)
                    return BadRequest(uploadResult.Message);

                var dto = new ClientFileDto
                {
                    RefId = refId,
                    FinancialYear = financialYear,
                    Sno = sno,
                    LinkName = uploadResult.UploadedFiles.Any()
                                        ? string.Join(",", uploadResult.UploadedFiles)
                                        : null,
                    ContentType = file.FirstOrDefault()?.ContentType,
                    FileSizeInBytes = file.Sum(f => f.Length),
                    UserId = userId,
                    UserName = userName,
                    UserIp = userIp
                };

                var response = await _iclientRepository.ExecuteFileCrudAsync(dto, "update");

                return Ok(new
                {
                    status = response.Status,
                    link_name = response.LinkName,
                    message = "Updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // DELETE FILE
        [HttpDelete("deletefile/{ref_id}/{financial_year}/{sno}")]
        public async Task<IActionResult> DeleteFile(string ref_id, string financial_year, int sno,
            [FromBody] DeleteFileBody body)
        {
            try
            {
                //var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var dto = new ClientFileDto
                {
                    RefId = ref_id,
                    FinancialYear = financial_year,
                    Sno = sno,
                    UserId = body.UserId,
                    UserName = body.UserName ?? "",
                    UserIp = body.UserIp
                };

                var response = await _iclientRepository.ExecuteFileCrudAsync(dto, "delete");

                return Ok(new
                {
                    status = response.Status,
                    message = response.Status == 1 ? "Deleted successfully" : "Delete failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }
}
