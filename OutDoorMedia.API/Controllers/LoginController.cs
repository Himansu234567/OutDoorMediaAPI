using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OutDoorMedia.Core;
using OutDoorMedia.Core.Helper;
using OutDoorMedia.Model.Entities.LoginModel;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace OutDoorMedia.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly ILoginRepository _loginRepository;
        private IWebHostEnvironment _hostingEnvironment;

       // private readonly ErrorLog _errorLog;
        public LoginController(IConfiguration configuration, ILoginRepository ILoginRepository,  IWebHostEnvironment hostingEnvironment)
        {
            _configuration = configuration;
            _loginRepository = ILoginRepository;

            _hostingEnvironment = hostingEnvironment;
            //_errorLog = errorLog;
        }


        [AllowAnonymous]
        [HttpPost("cgsamvadlogin")]
        [ProducesResponseType(typeof(APIResponsed<SamvadLoginResponse>), 200)]
        public async Task<IActionResult> CGSamvadUSRLogin([FromBody] SamvadUsrLoginRequest user)
        {
            try
            {
                string pwd = user.usrpassword;
                user.usrpassword = Md5Encryption.Sha256Encryption(pwd);



                SamvadLoginResponse response = await _loginRepository.samvadUsrLogin(user);

                if (response != null)
                {

                    // ✅ Generate JWT token for this user
                    var token = "";//GenerateJwtTokenSamvad(response);


                    var result = new
                    {
                        status = true,
                        userid = response.userid,
                        username = response.loginusername,
                        usertypecode = response.usertypecode,
                        loginusertypecode = response.loginusertypecd,
                        loginusertypeid = response.loginusertypeid,
                        loginusertypename = response.loginusertypename,
                        userstatus = response.userstatus,
                        token = token, // ✅ include token
                        loginpath = response.loginpath,
                        section_cd=response.section_cd,
                        message = "Login successful"
                    };

                    return Ok(new
                    {
                        result = new[] { result },
                        status = 200,
                        message = "Login successfully."
                    });
                }

                // For invalid credentials, still return same structure
                var failure = new
                {
                    status = false,
                    userid = string.Empty,
                    username = string.Empty,
                    usertypecode = string.Empty,
                    loginusertypecode = string.Empty,
                    loginusertypeid = string.Empty,
                    loginusertypename = string.Empty,
                    userstatus = string.Empty,
                    token = string.Empty, // ✅ include token
                    loginpath = string.Empty,
                    message = "Invalid credentials"
                };

                return Ok(new
                {
                    result = new[] { failure },
                    status = 500,
                    message = "Invalid credentials"
                });
            }

            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(USRLogin),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, "An error occurred during login.");
            }

        }


        [AllowAnonymous]
        [HttpPost("masterlogin")]
        [ProducesResponseType(typeof(APIResponsed<SamvadLoginResponse>), 200)]
        public async Task<IActionResult> NPUSRLogin([FromBody] NPUsrLoginRequest user)
        {
            try
            {
                string pwd = user.usrpassword;
                user.usrpassword = Md5Encryption.Sha256Encryption(pwd);



                SamvadLoginResponse response = await _loginRepository.NPUsrLogin(user);

                if (response != null)
                {

                    // ✅ Generate JWT token for this user
                    var token = "";//GenerateJwtTokenSamvad(response);


                    var result = new
                    {
                        status = true,
                        userid = response.userid,
                        username = response.loginusername,
                        usertypecode = response.usertypecode,
                        loginusertypecode = response.loginusertypecd,
                        loginusertypeid = response.loginusertypeid,
                        loginusertypename = response.loginusertypename,
                        userstatus = response.userstatus,
                        token = token, // ✅ include token
                        loginpath = response.loginpath,

                        message = "Login successful"
                    };

                    return Ok(new
                    {
                        result = new[] { result },
                        status = 200,
                        message = "Login successfully."
                    });
                }

                // For invalid credentials, still return same structure
                var failure = new
                {
                    status = false,
                    userid = string.Empty,
                    username = string.Empty,
                    usertypecode = string.Empty,
                    loginusertypecode = string.Empty,
                    loginusertypeid = string.Empty,
                    loginusertypename = string.Empty,
                    userstatus = string.Empty,
                    token = string.Empty, // ✅ include token
                    loginpath = string.Empty,
                    message = "Invalid credentials"
                };

                return Ok(new
                {
                    result = new[] { failure },
                    status = 500,
                    message = "Invalid credentials"
                });
            }

            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(USRLogin),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, "An error occurred during login.");
            }

        }



        //[AllowAnonymous]
        //[HttpPost("cgsamvadlogin")]
        //[ProducesResponseType(typeof(APIResponsed<SamvadLoginResponse>), 200)]
        //public async Task<IActionResult> CGSamvadUSRLogin([FromBody] SamvadUsrLoginRequest user)
        //{
        //    try
        //    {
        //        // Hash password (your existing logic)
        //        string pwd = user.usrpassword;
        //        user.usrpassword = Md5Encryption.Sha256Encryption(pwd);

        //        // Call existing login procedure
        //        SamvadLoginResponse response = await _loginRepository.samvadUsrLogin(user);

        //        if (response != null)
        //        {
        //            // Generate JWT token (your existing method)
        //            var token = "";// GenerateJwtTokenSamvad(response);

        //            // Fetch concatenated menu HTML
        //            string menuHtml = await _loginRepository.GetUserMenuHtmlAsync(response.userid, response.usertypecode);

        //            // Build your exact same response structure + menuHtml
        //            var result = new
        //            {
        //                status = true,
        //                userid = response.userid,
        //                username = response.loginusername,
        //                usertypecode = response.usertypecode,
        //                loginusertypecode = response.loginusertypecd,
        //                loginusertypeid = response.loginusertypeid,
        //                loginusertypename = response.loginusertypename,
        //                userstatus = response.userstatus,
        //                token = token,
        //                loginpath = response.loginpath,
        //                message = "Login successful",
        //               // menuHtml = menuHtml   // ← NEW FIELD ADDED HERE
        //            };

        //            return Ok(new
        //            {
        //                result = new[] { result },
        //                status = 200,
        //                message = "Login successfully."
        //            });
        //        }

        //        // Failure response (keep your structure)
        //        var failure = new
        //        {
        //            status = false,
        //            userid = string.Empty,
        //            username = string.Empty,
        //            usertypecode = string.Empty,
        //            loginusertypecode = string.Empty,
        //            loginusertypeid = string.Empty,
        //            loginusertypename = string.Empty,
        //            userstatus = string.Empty,
        //            token = string.Empty,
        //            loginpath = string.Empty,
        //            message = "Invalid credentials"
        //            //menuHtml = "<ul class=\"menu\"><li>No menu available</li></ul>"  // optional fallback
        //        };

        //        return Ok(new
        //        {
        //            result = new[] { failure },
        //            status = 500,
        //            message = "Invalid credentials"
        //        });


        //    }
        //    //try
        //    //{
        //    //    string pwd = user.usrpassword;
        //    //    user.usrpassword = Md5Encryption.Sha256Encryption(pwd);

        //    //    var (response, menuHtml) = await _loginRepository.samvadUsrLogin(user);

        //    //    if (response != null)
        //    //    {
        //    //        var token = "";//GenerateJwtTokenSamvad(response);

        //    //        var result = new
        //    //        {
        //    //            status = true,
        //    //            userid = response.userid,
        //    //            username = response.loginusername,
        //    //            usertypecode = response.usertypecode,
        //    //            loginusertypecode = response.loginusertypecd,
        //    //            loginusertypeid = response.loginusertypeid,
        //    //            loginusertypename = response.loginusertypename,
        //    //            userstatus = response.userstatus,
        //    //            token = token,
        //    //            loginpath = response.loginpath,
        //    //            message = "Login successful"
        //    //            //menuHtml = menuHtml   // ← concatenated full menu
        //    //        };

        //    //        return Ok(new
        //    //        {
        //    //            result = new[] { result },
        //    //            status = 200,
        //    //            message = "Login successfully."
        //    //        });
        //    //    }

        //    //    // Failure case
        //    //    var failure = new
        //    //    {
        //    //        status = false,
        //    //        userid = string.Empty,
        //    //        username = string.Empty,
        //    //        usertypecode = string.Empty,
        //    //        loginusertypecode = string.Empty,
        //    //        loginusertypeid = string.Empty,
        //    //        loginusertypename = string.Empty,
        //    //        userstatus = string.Empty,
        //    //        token = string.Empty,
        //    //        loginpath = string.Empty,
        //    //        message = "Invalid credentials"
        //    //       // menuHtml = "<ul class=\"menu\"><li>No menu available</li></ul>"
        //    //    };

        //    //    return Ok(new
        //    //    {
        //    //        result = new[] { failure },
        //    //        status = 500,
        //    //        message = "Invalid credentials"
        //    //    });
        //    //}
        //    catch (Exception ex)
        //    {
        //        //_errorLog.WriteError(ex, nameof(CGSamvadUSRLogin), ...);
        //        return StatusCode(500, "An error occurred during login.");
        //    }
        //}

        [HttpPost("agencyloginregistartion")]
        public async Task<IActionResult> SaveAgencyLogin([FromBody] AgencyLoginRequest request)
        {
            if (request == null)
                return BadRequest(new { Status = 0, Message = "Request is null" });

            var result = await _loginRepository.SaveAgencyLogin(request);

            if (result.Status == 1)
                return Ok(result);

            return BadRequest(result);
        }


        private string GenerateJwtTokenSamvad(SamvadLoginResponse response)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, response.loginusername),
        new Claim("userid", response.userid.ToString()),
        new Claim("role", response.loginusertypename ?? ""),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [AllowAnonymous]
        [HttpPost("agencylogin")]
        [ProducesResponseType(typeof(APIResponsed<AgencyLoginResponseOnlyLogin>), 200)]
        public async Task<IActionResult> agencyLogin([FromBody] AgencyLoginRequestonlyLogin user)
        {
            try
            {
                string pwd = user.usrpassword;
                user.usrpassword = Md5Encryption.Sha256Encryption(pwd);



                AgencyLoginResponseOnlyLogin response = await _loginRepository.agencyLogin(user);

                if (response != null)
                {

                    // ✅ Generate JWT token for this user
                    var token = "";//GenerateJwtTokenSamvad(response);


                    var result = new
                    {
                        status = true,
                        userid = response.userid,
                        username = response.loginusername,
                        usertypecode = response.usertypecode,
                       // loginusertypecode = response.loginusertypecd,
                        //loginusertypeid = response.loginusertypeid,
                        loginusertypename = response.loginusertypename,
                        agency_id=response.agency_id,
                        userstatus = response.userstatus,
                        token = token, // ✅ include token
                        //loginpath = response.loginpath,

                        message = "Login successful"
                    };

                    return Ok(new
                    {
                        result = new[] { result },
                        status = 200,
                        message = "Login successfully."
                    });
                }

                // For invalid credentials, still return same structure
                var failure = new
                {
                    status = false,
                    userid = string.Empty,
                    username = string.Empty,
                    usertypecode = string.Empty,
                    loginusertypecode = string.Empty,
                    loginusertypeid = string.Empty,
                    loginusertypename = string.Empty,
                    agency_id = string.Empty,
                    userstatus = string.Empty,
                    token = string.Empty, // ✅ include token
                    loginpath = string.Empty,
                    message = "Invalid credentials"
                };

                return Ok(new
                {
                    result = new[] { failure },
                    status = 500,
                    message = "Invalid credentials"
                });
            }

            catch (Exception ex)
            {
                //_errorLog.WriteError(
                //    ex,
                //    nameof(USRLogin),
                //    $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}"
                //);

                return StatusCode(500, "An error occurred during login.");
            }

        }

        [HttpGet("getagencylogin")]
        public async Task<IActionResult> GetAgencyLogin([FromQuery] int? id)
        {
            var result = await _loginRepository.GetAgencyLogin(id);
            return Ok(result);
        }

        [HttpGet("getusermenu")]
        public async Task<IActionResult> GetUserMenu(string userId, string userTypeCd)
        {
            var result = await _loginRepository.GetUserMenuAsync(userId, userTypeCd);

            if (result == null)
            {
                return NotFound(new { message = "No menu found" });
            }

            return Ok(result);
        }

        [HttpGet("getalllogintype")]
        public async Task<IActionResult> GetAllLoginType()
        {
            try
            {
                var result = await _loginRepository.GetAllLoginTypeAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message
                });
            }
        }
    }
}
