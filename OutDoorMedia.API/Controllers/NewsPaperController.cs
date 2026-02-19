using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutDoorMedia.Model.Entities.NewsPaperModel;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System.Text.RegularExpressions;

namespace OutDoorMedia.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsPaperController : ControllerBase
    {
        public IConfiguration _configuration;
        private INewsPaperRepository _inewspaperRepository;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly CommonFileUploadService _fileUploadService;
        public NewsPaperController(INewsPaperRepository inewspaperRepository, IConfiguration configuration, IWebHostEnvironment hostingEnvironment, CommonFileUploadService fileUploadService)
        {
            _inewspaperRepository = inewspaperRepository;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _fileUploadService = fileUploadService;
        }


        [HttpGet("getnewspapers")]
        public async Task<IActionResult> GetNewspapers()
        {
            try
            {
                var newspapers = await _inewspaperRepository.GetNewspapersAsync();

                return Ok(new
                {
                    success = true,
                    count = newspapers.Count,
                    data = newspapers
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false });
            }
        }

        [HttpGet("get-np-user-with-newspaper/{user_id}")]
        public async Task<IActionResult> GetNpUserWithNewspaper(string user_id)
        {
            try
            {
                var data = await _inewspaperRepository.GetNpUserWithNewspaperAsync(user_id);

                if (data == null)
                {
                    return NotFound(new { success = false, message = "User not found" });
                }

                return Ok(new
                {
                    success = true,
                    data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false });
            }
        }

        [HttpPost("npprofilehandler")]
        public async Task<IActionResult> NpProfileHandler([FromBody] NpProfileRequestDto dto)
        {
            try
            {
                var action = Request.Query["action"].ToString(); // or from body if you prefer
                if (string.IsNullOrEmpty(action))
                    return BadRequest(new { status = -1, error = "Action is required" });

                var response = await _inewspaperRepository.NpProfileHandlerAsync(dto, action);

                return Ok(new
                {
                    status = response.Status,
                    data = new object[] { }, // empty array like your Node code
                    message = response.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = -1, error = ex.Message });
            }
        }

        private static readonly List<NoticeDto> FakeNotices = new()
    {
        new NoticeDto
        {
            Sno = 101,
            Information = "System maintenance scheduled on Sunday.",
            NoticeForUserType = "NPUsers",
            IsActive = "Y",
            FromDate = DateTime.Parse("2026-01-05"),
            ToDate = DateTime.Parse("2026-01-06"),
            EntryDate = "05/01/2026"
        },
        new NoticeDto
        {
            Sno = 102,
            Information = "New dashboard feature released.",
            NoticeForUserType = "NPUsers",
            IsActive = "Y",
            FromDate = DateTime.Parse("2026-01-03"),
            ToDate = DateTime.Parse("2026-01-10"),
            EntryDate = "03/01/2026"
        },
        new NoticeDto
        {
            Sno = 103,
            Information = "Office closed on Republic Day.",
            NoticeForUserType = "NPUsers",
            IsActive = "Y",
            FromDate = DateTime.Parse("2026-01-26"),
            ToDate = DateTime.Parse("2026-01-26"),
            EntryDate = "26/01/2026"
        }
    };

        // Real Notice Board (from DB)
        [HttpGet("noticeboard")]
        public async Task<IActionResult> NoticeBoard()
        {
            try
            {
                var notices = await _inewspaperRepository.GetActiveNoticesAsync("NPUsers");

                // Clean HTML (your stripHtml logic)
                var cleanedNotices = notices.Select(n => new NoticeDto
                {
                    Sno = n.Sno,
                    Information = StripHtml(n.Information),
                    NoticeForUserType = n.NoticeForUserType,
                    IsActive = n.IsActive,
                    FromDate = n.FromDate,
                    ToDate = n.ToDate,
                    EntryDate = n.EntryDate
                }).ToList();

                return Ok(new ApiResponse<List<NoticeDto>>
                {
                    Success = true,
                    Count = cleanedNotices.Count,
                    Data = cleanedNotices,
                    Message = "Notice board fetched successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<NoticeDto>>
                {
                    Success = false,
                    Message = "Server error while fetching notice board data"
                    //Error = ex.Message
                });
            }
        }

        // Fake Notice Board (no DB call)
        [HttpGet("fakenoticeboard")]
        public IActionResult FakeNoticeBoard()
        {
            try
            {
                // Clean HTML (your stripHtml logic)
                var cleanedFake = FakeNotices.Select(n => new NoticeDto
                {
                    Sno = n.Sno,
                    Information = StripHtml(n.Information),
                    NoticeForUserType = n.NoticeForUserType,
                    IsActive = n.IsActive,
                    FromDate = n.FromDate,
                    ToDate = n.ToDate,
                    EntryDate = n.EntryDate
                }).ToList();

                return Ok(new ApiResponse<List<NoticeDto>>
                {
                    Success = true,
                    Fake = true,
                    Count = cleanedFake.Count,
                    Data = cleanedFake,
                    Message = "Fake notice board data"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<NoticeDto>>
                {
                    Success = false,
                    Message = "Error while fetching fake notice board data"
                });
            }
        }

        // HTML stripping helper (your stripHtml logic)
        private string StripHtml(string? html)
        {
            if (string.IsNullOrEmpty(html)) return "";

            // Simple HTML stripping (you can use HtmlAgilityPack or AngleSharp for better results)
            // This is a basic version using regex - replace with your html-to-text library if needed
            var stripped = Regex.Replace(html, "<.*?>", string.Empty);
            return Regex.Replace(stripped, @"\s+", " ").Trim();
        }

        [HttpGet("npbankdetails/{user_id}/{np_cd}")]
        public async Task<IActionResult> GetNpBankDetails(string user_id, string np_cd)
        {
            try
            {
                var bankDetails = await _inewspaperRepository.GetNpBankDetailsAsync(user_id, np_cd);

                return Ok(new
                {
                    status = bankDetails.Any() ? 1 : 0,
                    data = bankDetails,
                    message = "Bank details fetched successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = -1,
                    error = ex.Message
                });
            }
        }

        // POST / EDIT NP Bank Details (action = 'post' | 'edit' | 'is_verified')
        [HttpPost("postoreditnpbankdetails")]
        public async Task<IActionResult> PostOrEditNpBankDetails([FromBody] NpBankDetailDto dto)
        {
            try
            {
                //var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                // Action comes from body/query — adjust as needed
                var action = Request.Query["action"].ToString();
                if (string.IsNullOrEmpty(action))
                    action = "post"; // default to insert

                var response = await _inewspaperRepository.ExecuteNpBankDetailCrudAsync(dto, action);

                return Ok(new
                {
                    status = response.Status,
                    data = new object[] { }, // empty array like your Node code
                    message = response.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = -1,
                    error = ex.Message
                });
            }
        }


        [HttpPost("npbanksubdetails")]
        public async Task<IActionResult> GetNpBankSubDetails([FromBody] NpBankSubDetailRequest request)
        {
            try
            {
                var response = await _inewspaperRepository.GetNpBankSubDetailsAsync(
                    request.UserId,
                    request.NpCd,
                    request.CateCd,
                    request.TaxNo,
                    request.MaxSno,
                    request.IpAddress ,
                    request.Action
                );

                if (!response.Success==true)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = response.Message
                    });
                }

                return Ok(new
                {
                    success = true,
                    action = response.Action,
                    data = response.Data,
                    message = response.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal Server Error",
                    error = ex.Message
                });
            }
        }


        // GET GST Details
        [HttpGet("npgstdetails/{user_id}")]
        public async Task<IActionResult> GetGstDetails(string user_id)
        {
            try
            {
                var detail = await _inewspaperRepository.GetGstDetailsAsync(user_id);

                if (detail == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid user_id"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = detail,
                    message = "GST details fetched successfully"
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

        // CHECK GST Exists
        [HttpGet("checkgstexists/{user_id}")]
        public async Task<IActionResult> CheckGstExists(string user_id)
        {
            try
            {
                var exists = await _inewspaperRepository.CheckGstExistsAsync(user_id);

                return Ok(new
                {
                    success = true,
                    exists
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

        // UPDATE GST Details
        [HttpPost("updatenpgstdetails")]
        public async Task<IActionResult> UpdateGstDetails([FromBody] GstDetailDto dto)
        {
            try
            {
                //var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var response = await _inewspaperRepository.UpdateGstDetailsAsync(dto);

                if (!response.Success)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = response.Message
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = response.Message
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

        // GET RO List (with pagination)
        [HttpGet("getrolist")]
        public async Task<IActionResult> GetRoList(
            [FromQuery] string user_id = "00020",
            [FromQuery] string fin_year = "2024-2025",
            [FromQuery] string np_cd = "000019",
            [FromQuery] int page = 1,
            [FromQuery] int limit = 20)
        {
            try
            {
                var list = await _inewspaperRepository.GetRoListAsync(user_id, fin_year, np_cd);

                var startIndex = (page - 1) * limit;
                var endIndex = page * limit;

                return Ok(new
                {
                    success = true,
                    total = list.Count,
                    page,
                    limit,
                    data = list.Skip(startIndex).Take(limit).ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // GET Action Status List
        [HttpGet("getactionstatus")]
        public async Task<IActionResult> GetActionStatus()
        {
            try
            {
                var statuses = await _inewspaperRepository.GetActionStatusAsync();

                return Ok(new
                {
                    success = true,
                    data = statuses
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal Server Error" });
            }
        }

        // REJECT RO
        [HttpPost("rejectro")]
        public async Task<IActionResult> RejectRo([FromBody] RejectRoRequest request)
        {
            try
            {
                var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var response = await _inewspaperRepository.RejectRoAsync(
                    request.AdvtNo,
                    request.AvakRefId,
                    request.FinancialYear,
                    request.Remark,
                    request.NpNewsCd,
                    request.RejectByUserId,
                    userIp
                );

                return Ok(new
                {
                    success = response.Success,
                    message = response.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // UPLOAD PUBLISH PROOF (POST with IFormFile)
        [HttpPost("uploadpublishproof")]
        public async Task<IActionResult> UploadPublishProof(List<IFormFile> file)
        {
            try
            {
                if (file == null || file.Count == 0)
                    return BadRequest(new { success = false, message = "File missing" });

                var form = Request.Form;
                var advtNo = form["advt_no"];
                var finYear = form["fin_year"];
                var roNoStr = form["ro_no"];
                var ipAddress = form["ip_address"] ;

                if (string.IsNullOrEmpty(advtNo) || string.IsNullOrEmpty(finYear) || string.IsNullOrEmpty(roNoStr))
                    return BadRequest(new { success = false, message = "Missing required fields" });

                if (!int.TryParse(roNoStr, out int roNo))
                    return BadRequest(new { success = false, message = "Invalid ro_no" });

                // Save file (implement your storage logic)
                var uploadResult = await _fileUploadService.UploadLikeNewsClipAsync(file, "publish_proof");
                if (!uploadResult.Status)
                    return BadRequest(uploadResult.Message);
                var filePath = uploadResult.UploadedFiles.Any()
                                        ? string.Join(",", uploadResult.UploadedFiles)
                                        : null;
              //  var filePath = $"/uploads/publish_proof/{fileName}";
                var fileUrl = $"{Request.Scheme}://{Request.Host}{filePath}";

                var response = await _inewspaperRepository.UploadPublishProofAsync(
                    advtNo,
                    finYear,
                    roNo,
                    file.FirstOrDefault() ? .ContentType,
                    file.Sum(f => f.Length),
                    file.FirstOrDefault() ? .FileName,
                    filePath,
                    fileUrl,
                    "Y",
                    ipAddress 
                );

                return Ok(new
                {
                    success = response.Success,
                    message = response.Message,
                    file_url = response.FileUrl
                });
            }
            catch (Exception ex)
            {
                // Cleanup file if saved
                // if (file?.Path != null && File.Exists(file.Path)) File.Delete(file.Path);
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }

}
