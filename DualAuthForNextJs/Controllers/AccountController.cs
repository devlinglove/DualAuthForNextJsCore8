
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppIdentity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _siginManger;
        private readonly ITokenService _tokenService;
        private readonly ApplicationStoreContext _context;

        public AccountController(
            UserManager<AppUser> userManager, 
            SignInManager<AppUser> siginManger,
            ITokenService tokenService,
            ApplicationStoreContext context
        )
        {
            _userManager = userManager;
            _siginManger = siginManger;
            _tokenService = tokenService;
            _context = context;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto regisDto)
        {
            var user = new AppUser
            {
                Email = regisDto.Email,
                FirstName = regisDto.FirstName,
                LastName = regisDto.LastName,
                UserName = regisDto.Email
            };

            var result = await _userManager.CreateAsync(user, regisDto.Password);
            if (!result.Succeeded)
            {
                return BadRequest();
            }

            return Ok(new UserDto
            {
                Email = regisDto.Email,
                //Token = _tokenService.CreateToken(user),
                UserName = regisDto.Email
            });

        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null) return Unauthorized();

            var result = await _siginManger.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (result.IsLockedOut)
            {
                return Unauthorized("User is locked out");
            }

            if (!result.Succeeded)
            {
                return Unauthorized();
            }

            var token = _tokenService.CreateToken(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserName),
                new Claim("access_token", token)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                AllowRefresh = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(20),
                IsPersistent = true,
                IssuedUtc = DateTimeOffset.UtcNow,
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return Ok(new UserDto
            {
                Email = user.Email,
                UserName = user.UserName,
                Token = token,
            });
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("me")]
        public async Task<ActionResult> AccountDetails()
        {
            var user = HttpContext.User;
            return Ok();
        }

            //[HttpPost("Login")]
            //public async Task<ActionResult<UserDto>> Login (LoginDto loginDto){

            //        var user = await _userManager.FindByEmailAsync(loginDto.Email);
            //        if(user == null){
            //            return Unauthorized();
            //        }

            //        var result = await _siginManger.CheckPasswordSignInAsync(user, loginDto.Password, true);

            //        if(result.IsLockedOut){
            //            return Unauthorized("user is locked out");
            //        }

            //        if(!result.Succeeded){
            //            return Unauthorized();
            //        }



            //        return new UserDto {
            //            Email = loginDto.Email,
            //            UserName = loginDto.Email,
            //            //Token = _tokenService.CreateToken(user)
            //        };
            //}



        }
}
