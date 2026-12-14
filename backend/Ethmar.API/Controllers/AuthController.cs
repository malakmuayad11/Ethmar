using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using Ethmar.Infrastructure.DTOs.UserDTOs;
using Ethmar.Services.Interfaces;
using Ethmar.Infrastructure.DTOs.AuthDTOs;
using Microsoft.AspNetCore.RateLimiting;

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

        [EnableRateLimiting("AuthLimiter")]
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


        [EnableRateLimiting("AuthLimiter")]
        [HttpPost("refresh")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto request)
        {
            LoginUserDto loginUserDto = await _userService.FindUserByIdAsync(request.UserID);

            if (loginUserDto == null)
                return Unauthorized("Invalid refresh request");

            TokenDto tokenData
                = await _userTokenService.GetTokenDataForUserAsync(request.UserID);

            if (tokenData is null)
            {
                //_logger.LogWarning(
                //    "Failed refresh attempt for unknown user {UserId}.",
                //    request.UserID);
                return Unauthorized("Invalid refresh request");
            }

            if (tokenData.RevokedAt is not null)
            {
                //_logger.LogWarning(
                //    "Attempt to use revoked refresh token by user {UserId}.",
                //    request.UserID);
                return Unauthorized("Refresh token is revoked");
            }

            if (tokenData.ExpiresAt is null || tokenData.ExpiresAt <= DateTime.UtcNow)
            {
                //_logger.LogWarning(
                //    "Attempt to use expired refresh token by user {UserId}.",
                //    request.UserID);
                return Unauthorized("Refresh token expired");
            }

            bool refreshValid = _hashService.VerifyPassword(request.RefreshToken, tokenData.Hash);

            if (!refreshValid)
            {
                //_logger.LogWarning(
                //    "Invalid refresh token attempt by user {UserId}.",
                //    request.UserID);
                return Unauthorized("Invalid refresh token");
            }

            JwtSecurityToken token = _tokenService.GenerateJwtToken(loginUserDto, _configuration);
            string newAccessToken = new JwtSecurityTokenHandler().WriteToken(token);

            // Rotation: replace refresh token
            string newRefreshToken = _tokenService.GenerateRefreshToken();

            bool? refreshResult = await _userTokenService.RefreshAsync(loginUserDto.UserId, newRefreshToken, DateTime.UtcNow.AddDays(7));

            if (refreshResult is null)
                return Unauthorized("Invalid refresh request");

            if (refreshResult == false)
                return StatusCode(500, "An error occurred during refresh");

            return Ok(new TokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }

        [EnableRateLimiting("AuthLimiter")]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
        {
            LoginUserDto loginUserDto = await _userService.FindUserByTelegramUsernameAsync(request.TelegramUsername);

            if (loginUserDto is null)
                return Ok(); // Do not reveal if user exists

            var storedHash = await _userTokenService.GetRefreshTokenHashForUserAsync(loginUserDto.UserId);

            if (string.IsNullOrEmpty(storedHash) ||
                !_hashService.VerifyPassword(request.RefreshToken, storedHash))
                return Ok();

            bool? logoutResult = await _userTokenService.LogoutAsync(loginUserDto.UserId, DateTime.UtcNow);

            if (logoutResult is null)
                return Unauthorized();

            if (logoutResult == false)
                return StatusCode(500, "An error occurred while logging out");

            return Ok(true);
        }
    }
}
