using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OutDoorMedia.Model.Entities.ClientModel;
using OutDoorMedia.Repository.Repositories.Interfaces;
using OutDoorMedia.Repository.Repositories.Repository;
using System.Net;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        [HttpGet("getClientNotices")]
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
                    ip_used = response.ip_used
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
             [FromQuery] string action = "get",
             [FromQuery] string ref_id = "",
            [FromQuery] string category = ""

           
            )
        {
            try
            {
                var data = await _iclientRepository.GetClientAdvtRequestsAsync(user_id, financial_year, action, ref_id, category);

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
                    ip_used = response.ip_used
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
                    ip_address = body.ip_address,
                    //EntryDate=body.date,
                    //EntryTime=body.time,
                    RefCategoryId=body.ref_Category_id

                };

                var response = await _iclientRepository.DeleteClientAdvtRequestAsync(dto, "delete");

                return Ok(new
                {
                    status = response.Status,
                    ref_id,
                    ip_used = response.ip_used,
                    message = response.Status == 1 ? $"Deleted successfully (Ref ID: {ref_id})" : "Delete failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", details = ex.Message });
            }
        }


        //[HttpGet("getnewspaperswithrates")]
        //public async Task<IActionResult> GetNewsPaperWithRates()
        //{
        //    try
        //    {
        //        var data = await _iclientRepository.GetNewsPaperWithRatesAsync();

        //        var response = new
        //        {
        //            success = true,
        //            data,
        //            message = "News papers with rates fetched successfully"
        //        };

        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        // _errorLog.WriteError(ex, nameof(GetNewsPaperWithRates), ...);
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "Error fetching news papers with rates",
        //            error = ex.Message
        //        });
        //    }
        //}

        [HttpGet("get-upload-categories")]
        public async Task<IActionResult> GetUploadCategories(
        [FromQuery] string? ref_id = null,
        [FromQuery] string? financial_year = null)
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
        [HttpGet("get-files/{ref_id}/{financial_year}")]
        public async Task<IActionResult> GetFiles(
            string ref_id,
            string financial_year,
            string? categary_cd)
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
        //[HttpPost("uploadfile")]
        //[RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        //[RequestSizeLimit(52428800)]
        //public async Task<IActionResult> UploadFile([FromForm] IFormFile file)
        //{
        //    try
        //    {
        //        if (file == null || file.Length == 0)
        //            return BadRequest(new { message = "File missing" });

        //        var form = Request.Form;
        //        var refId = form["savedRefId"];
        //        var financialYear = form["financialYear"];
        //        var categoryCd = form["categary_cd"];
        //        var userId = form["user_id"];
        //        var userName = form["user_name"];
        //        var nextCount = form["nextCount"];

        //        if (string.IsNullOrEmpty(refId) || string.IsNullOrEmpty(financialYear) ||
        //            string.IsNullOrEmpty(categoryCd) || string.IsNullOrEmpty(userId))
        //            return BadRequest(new { message = "Missing required fields" });

        //        if (file == null)
        //            return BadRequest("File missing");

        //        if (string.IsNullOrEmpty(refId) ||
        //            string.IsNullOrEmpty(categoryCd) ||
        //            string.IsNullOrEmpty(nextCount))
        //            return BadRequest("Missing filename parameters");

        //        // ===== SAME FILENAME LOGIC =====
        //        var ext = Path.GetExtension(file.FileName);
        //        var finalFileName = $"{refId}_{categoryCd}_{nextCount}{ext}";

        //        // ===== SAME FILE VALIDATION =====
        //        var allowed = new[] { ".jpeg", ".jpg", ".png", ".pdf", ".doc", ".docx" };
        //        if (!allowed.Contains(ext.ToLower()))
        //            return BadRequest("Only JPG, PNG, PDF and DOC files allowed");

        //        // ===== CREATE uploads FOLDER IF NOT EXISTS =====
        //        var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        //        if (!Directory.Exists(uploadDir))
        //        {
        //            Directory.CreateDirectory(uploadDir);
        //        }

        //        // ===== SAVE FILE TO LOCAL FOLDER (LIKE MULTER) =====
        //        var filePath = Path.Combine(uploadDir, finalFileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        // ===== ALSO STORE IN DATABASE (same as Node) =====
        //        byte[] fileBytes;
        //        using (var ms = new MemoryStream())
        //        {
        //            await file.CopyToAsync(ms);
        //            fileBytes = ms.ToArray();
        //        }

        //        var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        //        // Save file (implement your storage logic)
        //        //var uploadResult = await _fileUploadService.UploadLikeNewsClipAsync(file, "Client");
        //        //if (!uploadResult.Status)
        //        //    return BadRequest(uploadResult.Message);


        //        var dto = new ClientFileDto
        //        {
        //            RefId = refId,
        //            FinancialYear = financialYear,
        //            CategoryCd = categoryCd,
        //            Sno = 0,
        //            LinkName = finalFileName,
        //            ContentType = file.ContentType,
        //            FileSizeInBytes = file.Length,
        //            //link_name = finalFileName,
        //             file_data = fileBytes,
        //            //            content_type = file.ContentType,
        //            //            file_size_in_bytes = file.Length,
        //            //            user_id = user_id,
        //            //            user_name = user_name,

        //            UserId = userId,
        //            UserName = userName,
        //            UserIp = userIp,
        //            EntryDate = DateTime.Now,
        //            EntryTime = DateTime.Now.ToString("HH:mm:ss")
        //        };

        //        var response = await _iclientRepository.ExecuteFileCrudAsync(dto, "post");

        //        return Ok(new
        //        {
        //            status = response.Status,
        //            link_name = response.LinkName,
        //            message = "Uploaded successfully"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = ex.Message });
        //    }
        //}


        [HttpPost("uploadfile")]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        [RequestSizeLimit(52428800)]
        public async Task<IActionResult> UploadFile([FromForm] ClientFileUploadRequest request)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                    return BadRequest(new { message = "File missing" });

                if (string.IsNullOrEmpty(request.savedRefId) ||
                    string.IsNullOrEmpty(request.financialYear) ||
                    string.IsNullOrEmpty(request.categary_cd) ||
                    string.IsNullOrEmpty(request.user_id) ||
                    string.IsNullOrEmpty(request.nextCount))
                {
                    return BadRequest(new { message = "Missing required fields" });
                }

                var file = request.File;
                var ext = Path.GetExtension(file.FileName).ToLower();

                // ===== FILE NAME CREATION LOGIC =====
                var finalFileName = $"{request.savedRefId}_{request.categary_cd}_{request.nextCount}{ext}";

                // ===== FILE VALIDATION =====
                var allowed = new[] { ".jpeg", ".jpg", ".png", ".pdf", ".doc", ".docx" };
                if (!allowed.Contains(ext))
                    return BadRequest("Only JPG, PNG, PDF and DOC files allowed");

                #region PDF Malware Check
                if (ext == ".pdf")
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    using var pdfReader = new PdfReader(ms);
                    using var pdfDoc = new PdfDocument(pdfReader);

                    var sb = new StringBuilder();
                    for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                    {
                        var strategy = new SimpleTextExtractionStrategy();
                        sb.Append(PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy));
                    }

                    string lowerText = sb.ToString().ToLower();
                    string[] dangerousKeywords = { "script", "javascript", "eval(", "onerror", "onload" };

                    if (dangerousKeywords.Any(k => lowerText.Contains(k)))
                        return BadRequest(new { message = "PDF contains malicious content." });

                    ms.Position = 0; // reset stream for saving
                }
                #endregion


                // ===== CREATE uploads FOLDER =====
                //var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                //if (!Directory.Exists(uploadDir))
                //    Directory.CreateDirectory(uploadDir);

                //var filePath = Path.Combine(uploadDir, finalFileName);

                // ===== READ FILE ONCE =====
                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms);
                    fileBytes = ms.ToArray();
                }

                // ===== SAVE TO LOCAL =====
               // await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);
                string folderName = "Client";
                string finalFolderPath = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads", folderName);
                if (!Directory.Exists(finalFolderPath))
                    Directory.CreateDirectory(finalFolderPath);

                string filePathSave = Path.Combine(finalFolderPath, finalFileName);

                using (var stream = new FileStream(filePathSave, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                string relativePath = Path.Combine("Uploads", folderName, finalFileName).Replace("\\", "/");
                //var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var dto = new ClientFileDto
                {
                    RefId = request.savedRefId,
                    FinancialYear = request.financialYear,
                    CategoryCd = request.categary_cd,
                    Sno = 0,
                    LinkName = finalFileName,
                    ContentType = file.ContentType,
                    FileSizeInBytes = file.Length,
                    file_data = fileBytes,
                    file_path = relativePath,
                    UserId = request.user_id,
                    UserName = request.user_name,
                    UserIp = request.UserIp,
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
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }

        //// UPDATE FILE
        //[HttpPut("updatefile")]
        //public async Task<IActionResult> UpdateFile(List<IFormFile> file)
        //{
        //    try
        //    {
        //        if (file == null || file.Count == 0)
        //            return BadRequest(new { error = "File required" });

        //        var form = Request.Form;
        //        var refId = form["ref_id"];
        //        var financialYear = form["financial_year"];
        //        var snoStr = form["sno"];
        //        var userId = form["user_id"];
        //        var userName = form["user_name"];
        //        var userIp = form["user_ip"];

        //        if (!int.TryParse(snoStr, out int sno))
        //            return BadRequest(new { error = "Invalid sno" });

        //        // var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        //        var uploadResult = await _fileUploadService.UploadLikeNewsClipAsync(file, "Client");
        //        if (!uploadResult.Status)
        //            return BadRequest(uploadResult.Message);

        //        var dto = new ClientFileDto
        //        {
        //            RefId = refId,
        //            FinancialYear = financialYear,
        //            Sno = sno,
        //            LinkName = uploadResult.UploadedFiles.Any()
        //                                ? string.Join(",", uploadResult.UploadedFiles)
        //                                : null,
        //            ContentType = file.FirstOrDefault()?.ContentType,
        //            FileSizeInBytes = file.Sum(f => f.Length),
        //            UserId = userId,
        //            UserName = userName,
        //            UserIp = userIp
        //        };

        //        var response = await _iclientRepository.ExecuteFileCrudAsync(dto, "update");

        //        return Ok(new
        //        {
        //            status = response.Status,
        //            link_name = response.LinkName,
        //            message = "Updated successfully"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = ex.Message });
        //    }
        //}



        [HttpPut("updatefile")]
        [RequestFormLimits(MultipartBodyLengthLimit = 52428800)]
        [RequestSizeLimit(52428800)]
        public async Task<IActionResult> UpdateFile([FromForm] ClientFileUploadRequest request)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                    return BadRequest(new { message = "File missing" });

                if (string.IsNullOrEmpty(request.savedRefId) ||
                    string.IsNullOrEmpty(request.financialYear) ||
                    string.IsNullOrEmpty(request.categary_cd) ||
                    string.IsNullOrEmpty(request.user_id) ||
                    string.IsNullOrEmpty(request.nextCount))
                {
                    return BadRequest(new { message = "Missing required fields" });
                }

                var file = request.File;
                var ext = Path.GetExtension(file.FileName).ToLower();

                // ===== SAME FILE NAME LOGIC =====
                var finalFileName = $"{request.savedRefId}_{request.categary_cd}_{request.nextCount}{ext}";

                // ===== FILE VALIDATION =====
                var allowed = new[] { ".jpeg", ".jpg", ".png", ".pdf", ".doc", ".docx" };
                if (!allowed.Contains(ext))
                    return BadRequest("Only JPG, PNG, PDF and DOC files allowed");

                #region PDF Malware Check
                if (ext == ".pdf")
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    using var pdfReader = new PdfReader(ms);
                    using var pdfDoc = new PdfDocument(pdfReader);

                    var sb = new StringBuilder();
                    for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                    {
                        var strategy = new SimpleTextExtractionStrategy();
                        sb.Append(PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy));
                    }

                    string lowerText = sb.ToString().ToLower();
                    string[] dangerousKeywords = { "script", "javascript", "eval(", "onerror", "onload" };

                    if (dangerousKeywords.Any(k => lowerText.Contains(k)))
                        return BadRequest(new { message = "PDF contains malicious content." });

                    ms.Position = 0;
                }
                #endregion

                // ===== READ FILE TO BYTE[] =====
                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms);
                    fileBytes = ms.ToArray();
                }

                // ===== SAVE TO wwwroot/Uploads/Client =====
                string folderName = "Client";
                string finalFolderPath = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads", folderName);

                if (!Directory.Exists(finalFolderPath))
                    Directory.CreateDirectory(finalFolderPath);

                string filePathSave = Path.Combine(finalFolderPath, finalFileName);

                // FileMode.Create → overwrites existing file
                using (var stream = new FileStream(filePathSave, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // ===== PREPARE DTO =====
                var dto = new ClientFileDto
                {
                    RefId = request.savedRefId,
                    FinancialYear = request.financialYear,
                    CategoryCd = request.categary_cd,
                    Sno = request.Sno, // make sure Sno is included in request model
                    LinkName = finalFileName,
                    ContentType = file.ContentType,
                    FileSizeInBytes = file.Length,
                    file_data = fileBytes,
                    UserId = request.user_id,
                    UserName = request.user_name,
                    UserIp = request.UserIp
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
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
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





        // ===================== GET FILES =====================

        // ================= GET UPLOAD CATEGORIES =================
        //    [HttpGet("getUploadCategories")]
        //    public async Task<IActionResult> GetUploadCategories(
        //        [FromQuery] string? ref_id = null,
        //        [FromQuery] string? financial_year = null)
        //    {
        //        var data = await _iclientRepository.GetUploadCategories(ref_id, financial_year);

        //        return Ok(new
        //        {
        //            status = 1,
        //            data
        //        });
        //    }
        //    // ================= GET FILES BY REF & CATEGORY =================
        //    [HttpGet("getFilesRef_Catcd/{ref_id}/{financial_year}/{categary_cd}")]
        //    public async Task<IActionResult> GetFilesRef_Catcd(
        //        string ref_id,
        //        string financial_year,
        //        string categary_cd)
        //    {
        //        var data = await _iclientRepository.GetFilesRef_Catcd(
        //            ref_id,
        //            financial_year,
        //            categary_cd);

        //        return Ok(data);
        //    }
        //    // ================= GET FILES =================
        //    [HttpGet("get-files/{ref_id}/{financial_year}/{categary_cd}")]
        //    public async Task<IActionResult> GetFiles(
        //        string ref_id,
        //        string financial_year,
        //        string categary_cd)
        //    {
        //        var result = await _iclientRepository.GetFiles(ref_id, financial_year, categary_cd);

        //        return Ok(new
        //        {
        //            ref_id,
        //            financial_year,
        //            status = result.status,
        //            data = result.data
        //        });
        //    }

        //    // ===================== UPLOAD =====================
        //    [HttpPost("upload")]
        //    public async Task<IActionResult> UploadFile(
        //IFormFile file,
        //[FromForm] string ref_id,
        //[FromForm] string financial_year,
        //[FromForm] string categary_cd,
        //[FromForm] string nextCount,
        //[FromForm] string user_id,
        //[FromForm] string user_name = "")
        //    {
        //        if (file == null)
        //            return BadRequest("File missing");

        //        if (string.IsNullOrEmpty(ref_id) ||
        //            string.IsNullOrEmpty(categary_cd) ||
        //            string.IsNullOrEmpty(nextCount))
        //            return BadRequest("Missing filename parameters");

        //        // ===== SAME FILENAME LOGIC =====
        //        var ext = Path.GetExtension(file.FileName);
        //        var finalFileName = $"{ref_id}_{categary_cd}_{nextCount}{ext}";

        //        // ===== SAME FILE VALIDATION =====
        //        var allowed = new[] { ".jpeg", ".jpg", ".png", ".pdf", ".doc", ".docx" };
        //        if (!allowed.Contains(ext.ToLower()))
        //            return BadRequest("Only JPG, PNG, PDF and DOC files allowed");

        //        // ===== CREATE uploads FOLDER IF NOT EXISTS =====
        //        var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        //        if (!Directory.Exists(uploadDir))
        //        {
        //            Directory.CreateDirectory(uploadDir);
        //        }

        //        // ===== SAVE FILE TO LOCAL FOLDER (LIKE MULTER) =====
        //        var filePath = Path.Combine(uploadDir, finalFileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        // ===== ALSO STORE IN DATABASE (same as Node) =====
        //        byte[] fileBytes;
        //        using (var ms = new MemoryStream())
        //        {
        //            await file.CopyToAsync(ms);
        //            fileBytes = ms.ToArray();
        //        }

        //        var model = new ClientFileUploadModel
        //        {
        //            ref_id = ref_id,
        //            financial_year = financial_year,
        //            categary_cd = categary_cd,
        //            sno = 0,
        //            link_name = finalFileName,
        //            file_data = fileBytes,
        //            content_type = file.ContentType,
        //            file_size_in_bytes = file.Length,
        //            user_id = user_id,
        //            user_name = user_name,
        //            user_ip = HttpContext.Connection.RemoteIpAddress?.ToString(),
        //            action = "post"
        //        };

        //        var status = await _iclientRepository.UploadFile(model);

        //        return Ok(new
        //        {
        //            status,
        //            link_name = finalFileName,
        //            message = "Uploaded successfully"
        //        });
        //    }

        //    // ===================== UPDATE =====================
        //    [HttpPut("update")]
        //    public async Task<IActionResult> UpdateFile(
        //IFormFile file,
        //[FromForm] string ref_id,
        //[FromForm] string financial_year,
        //[FromForm] int sno,
        //[FromForm] string categary_cd,
        //[FromForm] string nextCount,
        //[FromForm] string user_id,
        //[FromForm] string user_name = "")
        //    {
        //        if (file == null)
        //            return BadRequest("File required");

        //        if (string.IsNullOrEmpty(ref_id) ||
        //            string.IsNullOrEmpty(financial_year) ||
        //            sno == 0 ||
        //            string.IsNullOrEmpty(user_id))
        //            return BadRequest("Missing fields");

        //        // ===== SAME FILENAME LOGIC AS MULTER =====
        //        var ext = Path.GetExtension(file.FileName);
        //        var finalFileName = $"{ref_id}_{categary_cd}_{nextCount}{ext}";

        //        // ===== SAME FILE VALIDATION =====
        //        var allowed = new[] { ".jpeg", ".jpg", ".png", ".pdf", ".doc", ".docx" };
        //        if (!allowed.Contains(ext.ToLower()))
        //            return BadRequest("Only JPG, PNG, PDF and DOC files allowed");

        //        // ===== LOCAL FOLDER PATH =====
        //        var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        //        if (!Directory.Exists(uploadDir))
        //        {
        //            Directory.CreateDirectory(uploadDir);
        //        }

        //        var filePath = Path.Combine(uploadDir, finalFileName);

        //        // ===== DELETE OLD FILE IF EXISTS (OPTIONAL BUT SAFE) =====
        //        if (System.IO.File.Exists(filePath))
        //        {
        //            System.IO.File.Delete(filePath);
        //        }

        //        // ===== SAVE NEW FILE TO LOCAL FOLDER =====
        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        // ===== CONVERT TO BYTE ARRAY FOR DB =====
        //        byte[] fileBytes;
        //        using (var ms = new MemoryStream())
        //        {
        //            await file.CopyToAsync(ms);
        //            fileBytes = ms.ToArray();
        //        }

        //        var model = new ClientFileUploadModel
        //        {
        //            ref_id = ref_id,
        //            financial_year = financial_year,
        //            categary_cd = categary_cd,
        //            sno = sno,
        //            link_name = finalFileName,
        //            file_data = fileBytes,
        //            content_type = file.ContentType,
        //            file_size_in_bytes = file.Length,
        //            user_id = user_id,
        //            user_name = user_name,
        //            user_ip = HttpContext.Connection.RemoteIpAddress?.ToString(),
        //            action = "update"
        //        };

        //        var status = await _iclientRepository.UpdateFile(model);

        //        return Ok(new
        //        {
        //            status,
        //            link_name = finalFileName,
        //            message = "Updated successfully"
        //        });
        //    }

        //    // ================= DELETE FILE =================
        //    [HttpDelete("delete/{ref_id}/{financial_year}/{sno}")]
        //    public async Task<IActionResult> DeleteFile(
        //string ref_id,
        //string financial_year,
        //int sno,
        //[FromBody] DeleteFileModel model)
        //    {
        //        if (string.IsNullOrEmpty(model.user_id))
        //            return BadRequest("user_id required");

        //        var userIp = HttpContext.Connection.RemoteIpAddress?.ToString();

        //        var status = await _iclientRepository.DeleteFile(
        //            ref_id,
        //            financial_year,
        //            sno,
        //            model.user_id,
        //            model.user_name,
        //            userIp
        //        );

        //        return Ok(new
        //        {
        //            status,
        //            message = "Deleted successfully"
        //        });
        //    }


        //}
        //public class DeleteFileModel
        //{
        //    public string? user_id { get; set; }
        //    public string? user_name { get; set; }
        //}


        [HttpPost("C_Client_Advt_Forward")]
        public async Task<IActionResult> C_Client_Advt_Forward(
    [FromBody] C_Client_Advt_Forward_Model model)
        {
            try
            {
                if (model == null)
                    return BadRequest("Invalid request");

                var status = await _iclientRepository.C_Client_Advt_Forward(model);

                return Ok(new
                {
                    status = status,
                    message = status == 1 ? "Forwarded successfully" : "Forward failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Server error",
                    error = ex.Message
                });
            }
        }

        [HttpGet("getNewsPaperWithRates")]
        public async Task<IActionResult> getNewsPaperWithRates()
        {
            try
            {
                var data = await _iclientRepository.getNewsPaperWithRates();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.Message
                });
            }
        }
        [HttpGet("client-published-record")]
        public async Task<IActionResult> GetClientPublishedRecord(
    [FromQuery] string user_id,
    [FromQuery] string fin_year,
    [FromQuery] string? ref_id,
    [FromQuery] string record_type = "parent")
        {
            try
            {
                var data = await _iclientRepository.GetClientPublishedRecordAsync(
                    user_id,
                    fin_year,
                    ref_id,
                    record_type
                );

                return Ok(new
                {
                    status = 1,
                    record_type,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = -1,
                    message = "Server error",
                    details = ex.Message
                });
            }
        }

        [HttpGet("get-client-Avak-requests")]
        public async Task<IActionResult> GetClientRequests(string finYear)
        {
            try
            {
                var result = await _iclientRepository.AvakCrud(finYear, "get_client_request");
                return Ok(result);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in AvakCrud");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }
        [HttpPost("reject-client-request")]
        public async Task<IActionResult> RejectClientRequest(
    [FromBody] A_RejectClientRequest_Remark_Model model)
        {
            try
            {
                var result = await _iclientRepository.RejectClientRequest(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in RejectClientRequest");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }

        [HttpPost("create-update-avak")]
        public async Task<IActionResult> CreateUpdateAvak(
    [FromBody] A_CreateUpdate_Avak_Model model)
        {
            try
            {
                var result = await _iclientRepository.CreateUpdateAvak(model);
                return Ok(result);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in CreateUpdateAvak");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }
        [HttpPost("get-avak-record")]
        public async Task<IActionResult> A_Avak_getRecord(
    [FromBody] A_Avak_getRecord_Model model)
        {
            try
            {
                var result = await _iclientRepository.A_Avak_getRecord(model);

                if (result == null)
                {
                    return NotFound(new { message = "Record not found" });
                }

                return Ok(result);  // dynamic response
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in A_Avak_getRecord");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }
        [HttpPost("get-client-request-record")]
        public async Task<IActionResult> Get_ClientRequest_Record(
    [FromBody] Get_ClientRequest_Record_Model model)
        {
            try
            {
                var result = await _iclientRepository.Get_ClientRequest_Record(model);

                if (result == null)
                {
                    return NotFound(new { message = "Record not found" });
                }

                return Ok(result); // dynamic response
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error in Get_ClientRequest_Record");

                return StatusCode(500, new
                {
                    message = "Internal Server Error"
                });
            }
        }

        
        [HttpGet("avak-list")]
        public async Task<IActionResult> GetAvakList(
    string? finYear = null,
    string? userId = null,
    string? sectionCd = null,
    string? avakRefId = null,
    string? dataType = null)
        {
            var result = await _iclientRepository
                .GetAvakList(finYear, userId, sectionCd, avakRefId, dataType);

            return Ok(result);
        }

        [HttpGet("getForwardUsers")]
        public async Task<IActionResult> GetForwardUsers(string forward_by_user_id)
        {
            var result = await _iclientRepository.GetForwardUsers(forward_by_user_id);
            return Ok(result);
        }

        // API 2
        [HttpGet("getActionList")]
        public async Task<IActionResult> GetActionList(
            string fin_year,
            string section_ref_id,
            string user_id,
            string section_cd)
        {
            var result = await _iclientRepository.GetActionList(
                fin_year,
                section_ref_id,
                user_id,
                section_cd
            );

            return Ok(result);
        }

        [HttpGet("get-client-detail_by_sno/{sno}")]
        public async Task<IActionResult> Get_Client_Detail(int sno)
        {
            try
            {
                var result = await _iclientRepository.Get_Client_Detail_BYSno(sno);

                return Ok(new
                {
                    status = true,
                    message = "Record fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("avak-forward")]
        public async Task<IActionResult> A_Avak_Forward([FromBody] A_Avak_Forward_Model model)
        {
            try
            {
                var result = await _iclientRepository.A_Avak_Forward(model);

                return Ok(new
                {
                    status = true,
                    message = "Forward action completed",
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("avak-action")]
        public async Task<IActionResult> A_Avak_Action([FromBody] A_Avak_Action_Model model)
        {
            try
            {
                var result = await _iclientRepository.A_Avak_Action(model);

                return Ok(new
                {
                    status = true,
                    message = "Action completed successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("ForwardFromClassified")]
        public async Task<IActionResult> ForwardAdvt([FromBody] A_ForwardAdvt_Model model)
        {
            try
            {
                var result = await _iclientRepository.ForwardFromClassified(model);

                return Ok(new
                {
                    status = true,
                    message = "Advertisement forwarded successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPost("mark-classified-file")]
        public async Task<IActionResult> MarkClassifiedFile([FromBody] MarkFileModel model)
        {
            try
            {
                var result = await _iclientRepository.MarkClassifiedFile(model);

                return Ok(new
                {
                    result = result,
                    status = 200,
                    message = "File marked successfully"
                });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    message = "Database error occurred",
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }

        [HttpGet("GetClientName")]
        public async Task<IActionResult> GetClientNamePrarupwise(
            [FromQuery] string client_cd,
            [FromQuery] string base_dept_code,
            [FromQuery] string office_code,
            [FromQuery] string office_level_code,
            [FromQuery] string district_code,
            [FromQuery] string section_code)
        {
            var result = await _iclientRepository.GetClientNamePrarupwise(
                client_cd, base_dept_code, office_code, office_level_code, district_code, section_code);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        [HttpGet]
        [Route("get-single-action/{action_cd}")]
        public async Task<IActionResult> GetSingleAction(string action_cd)
        {
            try
            {
                var result = await _iclientRepository.GetSingleAction(action_cd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        

        [HttpGet("getavakfiles")]
        public async Task<IActionResult> GetAvakFiles(
        [FromQuery] string financial_year,
        [FromQuery] string avak_ref_id)
        {
            var data = await _iclientRepository.GetAvakFiles(financial_year, avak_ref_id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }
    }
}
