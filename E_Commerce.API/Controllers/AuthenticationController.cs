using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("Login")]
        [ProducesResponseType(typeof(UserDto) , StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto , CancellationToken ct)
        => ToActionResult(await _authenticationService.LoginAsync(loginDto , ct));


        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto registerDto , CancellationToken ct)
        => ToActionResult(await _authenticationService.RegisterAsync(registerDto , ct));

        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> EmailExists([FromQuery] string email , CancellationToken ct)
        => ToActionResult(await _authenticationService.CheckEmailExist(email , ct));


        [Authorize]
        [HttpGet("currentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct)
        => ToActionResult(await _authenticationService.GetCurrentUserAsync(GetEmailFromToken() , ct));


        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetUserAddress(CancellationToken ct)
        => ToActionResult(await _authenticationService.GetUserAddressAsync(GetEmailFromToken() , ct));


        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpsertAddress(AddressDto address , CancellationToken ct)
        => ToActionResult(await _authenticationService.UpSertAddressAsync(GetEmailFromToken() , address , ct));
    }
}
