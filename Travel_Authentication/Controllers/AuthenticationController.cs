using MailKit.Net.Smtp;
using MailKit.Security;
using Mails_App;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using MimeKit.Cryptography;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Travel_Authentication.Models;
using Travel_Authentication.Services;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Travel_Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : Controller
    {
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly RoleManager<IdentityRole>? _roleManager;
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        IMailService Mail_Service = null;
        public AuthenticationController(IStringLocalizer<Messages> localizer, RoleManager<IdentityRole>? roleManager, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, IMailService _MailService, IConfiguration configuration, ILogger<AuthenticationController> logger)
        {
            _localizer = localizer;
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _logger = logger;
            Mail_Service = _MailService;

        }

        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole([FromBody] RoleModel? roleModel)
        {
            if (roleModel == null)
            {
                return BadRequest($"{nameof(roleModel)} cannot be null.");
            }

            var role = new IdentityRole();
            role.Name = roleModel.role;

            IdentityResult result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                return BadRequest("Unable to create a role.");
            }

            return Ok();
        }


        //register Guest 
        //used to save guest data, Guest mean not have profile easy to client to save booking , not have to login or register
        [HttpPost("RegisterGuest")]
        public async Task<IActionResult> RegisterGuest([FromBody] GuestModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ResponseCls { isSuccessed = false, message = "Invalid data" });


            try
            {
                var email = model.Email.Trim();

                // 1. Check existing user
                var user = await _userManager.FindByEmailAsync(email);

                // 2. Create user only if not exists
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = $"guest_{Guid.NewGuid()}",
                        Email = model.Email,
                        TwoFactorEnabled = true,
                        sendOffers = false,
                        isGuest = true,
                        EmailConfirmed = true,
                    };

                    var result = await _userManager.CreateAsync(user);
                    if (!result.Succeeded)
                        return HandleIdentityErrors(result);
                    await _userManager.AddToRoleAsync(user, "Guest");

                    //// Guest: issue token immediately
                    //return await HandleGuestRegistration(user, "Guest");
                }
               
                else if (user != null && user.isGuest == false)
                {
                    // Existing Registered User
                    // Handle normal login / OTP verification
                    return Unauthorized(BuildRedirectGuestError(_localizer["LoginAccountRedirect"]));
                }


                // Guest: issue token immediately
                return await HandleGuestRegistration(user, "Guest");
               
            }
            catch (Exception ex)
            {


                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ResponseCls
                    {
                        isSuccessed = false,
                        message = _localizer["CheckAdmin"]
                    });
            }
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ResponseCls { isSuccessed = false, message = "Invalid data" });

            try
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    TwoFactorEnabled = true,
                    sendOffers = model.sendOffers,
                    isGuest=false
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                    return HandleIdentityErrors(result);

                await _userManager.AddToRoleAsync(user, model.Role);

                // Admin: issue token immediately
                //if (model.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                //    return await HandleAdminRegistration(user, model.Role);
                if (model.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                      model.Role.Equals("POS", StringComparison.OrdinalIgnoreCase))
                {
                    return await HandleAdminRegistration(user, model.Role);
                }
                // Normal user → Send OTP
                return await HandleUnverifiedEmailLogin(user, model.lang, _localizer["SuccessRegister"]);
            }
            catch (Exception ex)
            {

               // string filePath = "C:\\inetpub\\wwwroot\\vhost\\expand-horizons.de\\Auth\\Logs\\error.txt";
                // Ideally log ex
                //var json = ExportException(ex);
                //System.IO.File.WriteAllText(filePath, json);


                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ResponseCls
                    {
                        isSuccessed = false,
                        message = _localizer["CheckAdmin"]
                    });
            }
        }

        public static string ExportException(Exception ex)
        {
            var exceptionData = new
            {
                Type = ex.GetType().Name,
                Message = ex.Message,
                StackTrace = ex.StackTrace,
                Time = DateTime.UtcNow,
                InnerException = ex.InnerException != null ? ExportException(ex.InnerException) : null
            };

            return JsonSerializer.Serialize(exceptionData, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        //used for normal login (email & password)
        [HttpPost("LoginUser")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {

            //check first if email exist in db or not
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(BuildErrorResponse(_localizer["MailPasswordIncorrect"]));

            try
            {
                //googleId ==1 mean user register before with gmail so normal login wrong redirect with info msg to client
                if (!string.IsNullOrWhiteSpace(user.GoogleId) && user.GoogleId == "1")
                   return Unauthorized(BuildRedirectLoginError(_localizer["GoogleAccountRedirect"]));
                
                //check if password correct or not
                if (!await _userManager.CheckPasswordAsync(user, model.Password))
                    return Unauthorized(BuildErrorResponse(_localizer["MailPasswordIncorrect"]));

                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault();

                //if (await _userManager.IsInRoleAsync(user, "Admin"))
                //    return await HandleAdminRegistration(user, role);

                //check the user role , in case Admin & POS no need to check mail verfication
                if (await _userManager.IsInRoleAsync(user, "Admin") ||
                    await _userManager.IsInRoleAsync(user, "POS"))
                {
                    return await HandleAdminRegistration(user, role);
                }
                // mail Not confirmed → send OTP to client mail
                if (!user.EmailConfirmed)
                    return await HandleUnverifiedEmailLogin(user, model.lang, $"{_localizer["OTPMSG"]} {user.Email}");

                return await HandleVerifiedUserLogin(user, role);
            }
            catch (Exception ex)
            {
                // Ideally log the exception here
                return StatusCode(StatusCodes.Status500InternalServerError,
                    BuildErrorResponse(_localizer["UnexpectedError"] ?? "Unexpected error occurred."));
            }
        }

        //used to change User's password
        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] PasswordCls model)
        {
            //check first if user found or not
            if (string.IsNullOrWhiteSpace(model.userId))
                return BadRequest(BuildErrorResponse(_localizer["UserNotFound"]));

            try
            {
                //check first if user found in db or not
                var user = await _userManager.FindByIdAsync(model.userId);
                if (user == null)
                    return Unauthorized(BuildErrorResponse(_localizer["UserNotFound"]));

                var result = await ChangeUserPasswordAsync(user, model);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogWarning($"Password change failed for user {model.userId}: {errors}");
                    return BadRequest(BuildErrorResponse(errors));
                }

                // Update refresh token and generate JWT
                var roles = await _userManager.GetRolesAsync(user);
                var token = await GenerateJwtTokenAsync(user);
                var refreshToken = GenerateRefreshToken();

                await UpdateRefreshToken(user, refreshToken);

                return Ok(new ResponseCls
                {
                    isSuccessed = true,
                    message = _localizer["SuccessPassChange"],
                    user = CreateUserResponse(user, roles.FirstOrDefault(), token)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while changing password for user {UserId}", model.userId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    BuildErrorResponse(_localizer["CheckAdmin"] ?? "Internal server error"));
            }
        }
   
        //used in gmail register
        [HttpPost("ExternalRegister")]
        public async Task<IActionResult> ExternalRegister([FromBody] AppsRegisterModel model)
        {

            if (!ModelState.IsValid)
                return BadRequest(new ResponseCls { isSuccessed = false, message = "Invalid data" });

            try
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    TwoFactorEnabled = true,
                    sendOffers = model.sendOffers,
                    GoogleId="1",
                    isGuest = false

                };
                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded)
                    return HandleIdentityErrors(result);

                await _userManager.AddToRoleAsync(user, model.Role);
                return await HandleUnverifiedEmailLogin(user, model.lang, _localizer["SuccessRegister"]);
            }
            catch (Exception ex)
            {
                // Ideally log ex
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ResponseCls
                    {
                        isSuccessed = false,
                        message = _localizer["CheckAdmin"]
                    });
            }

        }

        //used in login user with gmail, different than normal login, not check for password
        [HttpPost("LoginGmail")]
        public async Task<IActionResult> LoginGmail([FromBody] AppsLoginModel model)
        {
            try
            {
                //check first if user exist or not
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                    return Unauthorized(BuildErrorResponse(_localizer["UserNotFound"]));

                var roles = await _userManager.GetRolesAsync(user);

                //check if email confirmed or not
                if (!user.EmailConfirmed)
                    return await HandleUnverifiedEmailLogin(user, model.lang, roles.FirstOrDefault());

                return await HandleVerifiedUserLogin(user, roles.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Gmail login for {Email}", model.Email);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    BuildErrorResponse(_localizer["CheckAdmin"] ?? "Internal server error"));
            }
        }

        //used to check OTP is valid or not
        [HttpPost("ConfirmOTP")]
        public async Task<IActionResult> ConfirmOTP([FromBody] OTPConfirmCls model)
        {
            try
            {
                //check first if user exist or not
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                    return Unauthorized(BuildErrorResponse(_localizer["UserNotFound"]));

                var roles = await _userManager.GetRolesAsync(user);
                var isCodeValid = await _userManager.VerifyTwoFactorTokenAsync(user, "Email", model.otp);

                
                if (!isCodeValid)
                    return Ok(BuildErrorResponse(_localizer["InvalidCode"]));

                // Mark email as confirmed and issue tokens
                user.EmailConfirmed = true;
                var token = await GenerateJwtTokenAsync(user);
                var refreshToken = GenerateRefreshToken();

                await UpdateRefreshToken(user, refreshToken);
                SetRefreshTokenCookie(refreshToken);

                return Ok(new ResponseCls
                {
                    isSuccessed = true,
                    message = _localizer["SuccessLogin"],
                    user = CreateUserResponse(user, roles.FirstOrDefault(), token)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming OTP for {Email}", model.Email);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    BuildErrorResponse(_localizer["CheckAdmin"]));
            }
        }

        //used to make refresh token

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(TokenModel model)
        {
            try
            {
                //var refreshToken = Request.Cookies["refreshToken"];
                var refreshToken = model.RefreshToken;
                if (refreshToken == null)
                    return Unauthorized();

                var user = _userManager.Users.SingleOrDefault(u => u.RefreshToken == refreshToken);
                if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                    return Unauthorized();

                // var user = await _userManager.FindByEmailAsync(model.email);

                //if (user == null || user.RefreshToken != model.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                //    return Unauthorized();

                var newAccessToken = await GenerateJwtTokenAsync(user);
                var newRefreshToken = GenerateRefreshToken();

                user.RefreshToken = newRefreshToken;
                // await _userManager.UpdateAsync(user);
                await UpdateRefreshToken(user, newRefreshToken);
                var roles = await _userManager.GetRolesAsync(user);
                SetRefreshTokenCookie(newRefreshToken);

                return Ok(new ResponseCls
                {
                    isSuccessed = true,
                    message = _localizer["SuccessLogin"],
                    errors = null,
                    user = CreateUserResponse(user, roles.FirstOrDefault(), newAccessToken)

                });
            }
            catch (Exception ex)
            {
                return Unauthorized();
            }

            //return Ok(new { AccessToken = newAccessToken });
        }

        //used to get all users' roles
        [HttpPost("GetRoles")]
        public IActionResult GetRoles()
        {
            try
            {
                var roles = _roleManager.Roles
                .Select(r => new { r.Id, r.Name })
                .ToList();
                return Ok(roles);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                     BuildErrorResponse(e.Message));
            }
        }

        //get all users list
        [HttpPost("GetUsers")]
        public async Task<IActionResult> GetUsers([FromQuery] string? userId = null)
        {
            try
            {
                var query = _userManager.Users.AsQueryable();

                // If userId provided, get specific user
                if (!string.IsNullOrEmpty(userId))
                {
                    query = query.Where(u => u.Id == userId);
                }

                var userList = await query.ToListAsync();
                var users = new List<UsersWithRoles>();

                foreach (var c in userList)
                {
                    users.Add(new UsersWithRoles
                    {
                        completeprofile = c.completeprofile,
                        EmailConfirmed = c.EmailConfirmed,
                        Email = c.Email,
                        Roles = await GetUserRoles(c),
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Id = c.Id,
                        PhoneNumber = c.PhoneNumber,
                        UserName = c.UserName,
                        GoogleId = c.GoogleId,
                        isGuest = c.isGuest,
                        sendOffers = c.sendOffers
                    });
                }

                if (!string.IsNullOrEmpty(userId) && !users.Any())
                    return NotFound(new { success = false, message = "User not found" });

                return Ok(new UsersCls
                {
                    success = true,
                    users = users
                });
                //var users = _userManager.Users.ToList().Select(c => new UsersWithRoles
                //{
                //    completeprofile = c.completeprofile,
                //    EmailConfirmed = c.EmailConfirmed,
                //    Email = c.Email,
                //    Roles = GetUserRoles(c).Result,
                //    FirstName = c.FirstName,
                //    LastName = c.LastName,
                //    Id = c.Id,
                //    PhoneNumber = c.PhoneNumber,
                //    UserName = c.UserName,
                //    GoogleId = c.GoogleId,
                //    isGuest = c.isGuest,
                //    sendOffers = c.sendOffers,

                //}).ToList();
                //return Ok(new UsersCls { success = true, users = users });
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                     BuildErrorResponse(e.Message));
            }
        }

        //get users list grouping by role
        [HttpPost("GetUsersGrp")]
        public async Task<IActionResult> GetUsersGrp()
        {
            try
            {
                var roles = _roleManager.Roles.ToList();
                var result = new List<UsersWithRolesGrp>();
                foreach (var role in roles)
                {
                    UsersWithRolesGrp UserRole = new UsersWithRolesGrp();
                    var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                    UserRole.Roles = role.Name;
                    UserRole.users = usersInRole.ToList();
                    UserRole.count = usersInRole.Count();
                    result.Add(UserRole);
                }
                return Ok(new UsersResponse { success = true, result = result });
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    BuildErrorResponse(e.Message));
            }
        }


        //used to delete specific user 
        // DELETE api/users/{id}
        //[HttpDelete("{id}")]
        [HttpPost("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return Unauthorized(BuildErrorResponse(_localizer["UserNotFound"]));

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
                return BadRequest(new ResponseCls { errors = string.Join(", ", result.Errors.Select(e => e.Description)), isSuccessed = false, message = "error" });

            return Ok(new ResponseCls { message = "User deleted successfully.", isSuccessed = true });
        }

        //used in Admin dashbord to create user , this also not check again mail verfication
        // as once admin create user . mail verify automatic
        [HttpPost("CreateUserByAdmin")]
        public async Task<IActionResult> CreateUserByAdmin([FromBody] RegisterModel model)
        {
            try
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FirstName = model.FirstName, LastName = model.LastName, TwoFactorEnabled = true, EmailConfirmed = true,isGuest=false };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    //add rule to user
                    await _userManager.AddToRoleAsync(user, model.Role);
                    await _signInManager.SignOutAsync();
                    await _signInManager.PasswordSignInAsync(user, model.Password, false, true);
                    return Ok(new ResponseCls { isSuccessed = true, message = "User Created successfully.", errors = null });
                }
                else
                {
                    List<IdentityError> errorList = result.Errors.ToList();
                    var errors = string.Join(", ", errorList.Select(e => e.Description));
                    return BadRequest(new ResponseCls { isSuccessed = false, message = errors, errors = errors });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    BuildErrorResponse(ex.Message));
            }


        }
        #region "helper methods"
        private async Task<string> GetUserRoles(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            return string.Join(",", roles.ToArray());
        }
        private async Task<IdentityResult> ChangeUserPasswordAsync(ApplicationUser user, PasswordCls model)
        {
            var hasPassword = await _userManager.HasPasswordAsync(user);

            return hasPassword
                // Regular flow (old password required)
                ? await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword)
                :
                // External login user (no password yet) → set new password directly
                await _userManager.AddPasswordAsync(user, model.NewPassword);
        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
      
        //new generate JWT FUNC depend on role
        private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
        {
            var timestamp = DateTime.UtcNow;
            var fullName = $"{user.FirstName} {user.LastName}";

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Get expiry minutes based on role
            var expirationTime = timestamp;
            if (roles.Contains("POS"))
            {
                 expirationTime = timestamp.AddDays(7);
            }
            else
            {
                 expirationTime = timestamp.AddMinutes(15);
            }
                

            var authClaims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
        new Claim("ClientId", user.Id.ToString()),
        new Claim("FullName", fullName),
        new Claim("Email", user.Email ?? string.Empty),
        new Claim("TimeStamp", timestamp.ToString()),
        new Claim("ActivationTokenExpiredAt", expirationTime.ToString()),
       
    };

            AddRolesToClaims(authClaims, roles);

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: authClaims,
                expires: expirationTime,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
        //{
        //    DateTime timestamp = DateTime.Now;
        //    string fullName = user.FirstName + " " + user.LastName;
        //    // Get User roles and add them to claims
        //    var roles = await _userManager.GetRolesAsync(user);

        //    var authClaims = new List<Claim>
        //            {
        //                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        //                new Claim(ClaimTypes.Name, user.UserName),
        //                new Claim("ClientId", user.Id.ToString()),
        //                new Claim("FullName", fullName),
        //                new Claim("Email", user.Email),
        //                //new Claim("ClientId", user.Id.ToString()),
        //                new Claim("TimeStamp",timestamp.ToString()),
        //                new Claim("ActivtationTokenExpiredAt",timestamp.AddMinutes(5).ToString()),
        //            };
        //    AddRolesToClaims(authClaims, roles);
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //    var token = new JwtSecurityToken(
        //        issuer: _configuration["Jwt:Issuer"],
        //        audience: _configuration["Jwt:Audience"],
        //        claims: authClaims,
        //        expires: DateTime.Now.AddMinutes(5),
        //        signingCredentials: creds);
        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}
        private void AddRolesToClaims(List<Claim> claims, IEnumerable<string> roles)
        {
            foreach (var role in roles)
            {
                var roleClaim = new Claim(ClaimTypes.Role, role);
                claims.Add(roleClaim);
            }
        }

        private void SetRefreshTokenCookie(string refreshToken)
        {
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                //SameSite = SameSiteMode.Strict,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });
        }
        private User CreateUserResponse(ApplicationUser user, string role, string token)
        {
            return new User
            {
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                GoogleId = user.GoogleId,
                AccessToken = token,
                Id = user.Id,
                EmailConfirmed = user.EmailConfirmed,
                TwoFactorEnabled = user.TwoFactorEnabled,
                role = role,
                completeprofile = user.completeprofile,
                RefreshToken=user.RefreshToken,
                sendOffers=user.sendOffers,
                RefreshTokenExpiryTime = user.RefreshTokenExpiryTime,
                isGuest=user.isGuest
            };
        }

        private IActionResult HandleIdentityErrors(IdentityResult result)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Ok(new ResponseCls
            {
                isSuccessed = false,
                message = errors,
                errors = errors
            });
        }
        private async Task<IActionResult> HandleAdminRegistration(ApplicationUser user, string role)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);

            var token = await GenerateJwtTokenAsync(user);
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.EmailConfirmed = true;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);
            SetRefreshTokenCookie(refreshToken);
            return Ok(new ResponseCls
            {
                isSuccessed = true,
                message = _localizer["SuccessLogin"],
                user = CreateUserResponse(user, role, token)
            });
        }

        private async Task<IActionResult> HandleGuestRegistration(ApplicationUser user, string role)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);

            var token = await GenerateJwtTokenAsync(user);
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.EmailConfirmed = true;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(15);
            await _userManager.UpdateAsync(user);
            SetRefreshTokenCookie(refreshToken);
            return Ok(new ResponseCls
            {
                isSuccessed = true,
                message = _localizer["SuccessLogin"],
                user = CreateUserResponse(user, role, token),
                 isGuestAcc=true
            });
        }

        private ResponseCls BuildErrorResponse(string message)
        {
            return new ResponseCls
            {
                isSuccessed = false,
                message = message
            };
        }
        private ResponseCls BuildRedirectLoginError(string message)
        {
            return new ResponseCls
            {
                isSuccessed = false,
                message = message,
                isGoogleAcc = true
            };
        }
        private ResponseCls BuildRedirectGuestError(string message)
        {
            return new ResponseCls
            {
                isSuccessed = false,
                message = message,
                isGuestAcc = false
            };
        }
        private async Task<IActionResult> HandleUnverifiedEmailLogin(ApplicationUser user, string lang,string message)
        {
            var otp = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");
            var mailData = Utils.GetOTPMailData(lang, $"{user.FirstName} {user.LastName}", otp, user.Email);
            var mailResult = Mail_Service.SendMail(mailData,_logger);
            _logger.LogWarning($"Send Mail Result : {mailResult}");
            return Ok(new ResponseCls
            {
                isSuccessed = true,
                message = message,
                user = CreateUserResponse(user, "User", null)
            });
        }
        private async Task<IActionResult> HandleVerifiedUserLogin(ApplicationUser user, string role)
        {
            await _signInManager.SignInAsync(user, false);

            var token = await GenerateJwtTokenAsync(user);
            var refreshToken = GenerateRefreshToken();

            await UpdateRefreshToken(user, refreshToken);
            SetRefreshTokenCookie(refreshToken);

            return Ok(new ResponseCls
            {
                isSuccessed = true,
                message = _localizer["SuccessLogin"],
                user = CreateUserResponse(user, role, token)
            });
        }
        private async Task UpdateRefreshToken(ApplicationUser user, string refreshToken)
        {
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);
        }
  
        #endregion


    }
}
