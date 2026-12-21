using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService , ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExist(string email , CancellationToken ct = default)
        => await _identityService.CheckUserEmailExistsAsync(email , ct);

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email , CancellationToken ct = default)
        {
            var userResult = await _identityService.GetUserByEmailAsync(email , ct);

            var user = userResult.data;
            var Roles = await _identityService.GetUserRoles(email , ct);
            var token = _tokenService.CreateToken(user.Id , user.Email , user.UserName , Roles.data);
            return Result<UserDto>.Ok(new UserDto()
            {
                DisplayName = user.DisplayName ,
                Email = email ,
                Token = token
            });


        }

        public async Task<Result<AddressDto>> GetUserAddressAsync(string email , CancellationToken ct = default)
        {
            return await _identityService.GetUserAdressByEmailAsync(email , ct);
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto , CancellationToken ct = default)
        {
            var userResult = await _identityService.GetUserByEmailAsync(loginDto.Email , ct);
            if ( !userResult.IsSuccess )
                return Result<UserDto>.Fail(userResult.Errors);

            var passwordResult = await _identityService.CheckPasswordAsync(loginDto.Email , loginDto.Password , ct);
            if ( !passwordResult.IsSuccess )
                return Result<UserDto>.Fail(passwordResult.Errors);
            if ( !passwordResult.data )
                return Result<UserDto>.Fail(Error.Unauthorize("Invalid Email Or Password"));

            var user = userResult.data;
            var result = await _identityService.GetUserRoles(user.Email);
            var roles = result.data;
            var token = _tokenService.CreateToken(user.Id , user.Email , user.UserName , roles);

            return Result<UserDto>.Ok(new UserDto()
            {
                Email = loginDto.Email ,
                DisplayName = userResult.data.DisplayName ,
                Token = token
            });
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto , CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateUserAsync(registerDto , ct);
            if ( !userResult.IsSuccess )
                return Result<UserDto>.Fail(userResult.Errors);

            var user = userResult.data;
            var result = await _identityService.GetUserRoles(user.Email);
            var roles = result.data;
            var token = _tokenService.CreateToken(user.Id , user.Email , user.UserName , roles);

            return Result<UserDto>.Ok(new UserDto()
            {
                Email = user.Email ,
                DisplayName = user.DisplayName ,
                Token = token
            });

        }

        public async Task<Result<AddressDto>> UpSertAddressAsync(string email , AddressDto addressDto , CancellationToken ct = default)
        {
            return await _identityService.UpdateOrInsertUserAddress(email , addressDto , ct);
        }
    }
}
