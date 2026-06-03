using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OutDoorMedia.API.Service;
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


        [HttpGet("getROList")]
        public async Task<IActionResult> getROList(
           [FromQuery] string user_id,
           [FromQuery] string fin_year,
           [FromQuery] string np_cd,
           [FromQuery] string action,
           [FromQuery] int page = 1,
           [FromQuery] int limit = 20)
        {
            try
            {
                int startIndex = (page - 1) * limit;
                int endIndex = page * limit;

                var result = await _inewspaperRepository.getROList(user_id, fin_year, np_cd, action);

                if (result.returnval == -1)
                {
                    return StatusCode(400, new
                    {
                        success = false,
                        message = "Invalid input parameters"
                    });
                }

                var data = result.recordset?.ToList() ?? new List<dynamic>();

                var slicedData = data.Skip(startIndex).Take(endIndex - startIndex).ToList();

                return StatusCode(200, new
                {
                    success = true,
                    total = data.Count,
                    page = page,
                    limit = limit,
                    data = slicedData
                });
            }
            catch (Exception err)
            {
                Console.WriteLine("GET RO LIST ERROR: " + err);

                return StatusCode(500, new
                {
                    success = false,
                    message = err.Message
                });
            }
        }

        [HttpGet("print-ro")]
        public async Task<IActionResult> GetPrintRO(
        string userId,
        DateTime roDate,
        string advt_no,
        string finYear)
        {
            var result = await _inewspaperRepository.GetPrintROAsync(userId, roDate, advt_no,finYear);

            if (result == null || string.IsNullOrEmpty(result.WorkOrder))
                return NotFound("No data found");

            return Ok(new
            {
                success = true,
                data = result.WorkOrder
            });
        }

        [HttpPost("send-ro-notification")]
        public IActionResult SendRo([FromBody] BulkRoNotificationRequest request)
        {
            BackgroundJob.Enqueue<JobRunner>(x => x.ProcessRo(
               
                request.npCdList,
                request.title,
                request.body
               
            ));

            return Ok("Job started");
        }

    }

}
