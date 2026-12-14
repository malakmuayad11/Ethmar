using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using Ethmar.Infrastructure.DTOs.UserDTOs;
using Ethmar.Services.Interfaces;

namespace Ethmar.API.Controllers
{
    [Route("api/ethmar/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IHashService _hashService;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        private readonly IUserTokenService _userTokenService;

        public AuthController(IUserService userService, IHashService _hashService,
            ITokenService _tokenService, IConfiguration _configuration, IUserTokenService userTokenService  )
        {
            _userService = userService;
            this._hashService = _hashService;
            this._tokenService = _tokenService;
            this._configuration = _configuration;
            _userTokenService = userTokenService;
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            LoginUserDto? loginUserDto = await _userService.FindUserByTelegramUsernameAsync(request.TelegramUsername);

            if (loginUserDto == null)
            {
                //_logger.LogWarning(
                //    "Failed login attempt for email {Email} from IP address {ip}",
                //    request.Email,
                //    ip);
                return Unauthorized("Invalid credentials");
            }

            if (!_hashService.VerifyPassword(request.Password, loginUserDto.PasswordHash))
            {
                //_logger.LogWarning(
                //    "Failed login attempt for email {Email} from IP address {ip}",
                //    request.Email,
                //    ip);
                return Unauthorized("Invalid credentials");
            }

            var token = _tokenService.GenerateJwtToken(loginUserDto, _configuration);

            if (token is null)
                return StatusCode(500, "JWT key missing from Key Vault");

            string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            string refreshToken = _tokenService.GenerateRefreshToken();

            bool? loginResult = await _userTokenService.LoginAsync(loginUserDto.UserId, refreshToken, DateTime.UtcNow.AddDays(7));

            if (loginResult is null)
            {
                //_logger.LogError(
                //    "JWT generation failed for user {UserId}.",
                //    loginUserDto.UserId);
                return Unauthorized("Invalid credentials");
            }

            if (loginResult == false)
                return StatusCode(500, "An error occurred while logging in");

            return Ok(new LoginResponseDto
            {
                UserId = loginUserDto.UserId,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }
    }
}
