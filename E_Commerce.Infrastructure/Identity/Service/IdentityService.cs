using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Identity.Service
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Result<IdentityUserResult>> GetUserByEmailAsync(string email , CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if ( user == null )
                return Result<IdentityUserResult>.Fail(Error.NotFound("User Not Found" , $"User With Email {email} Not Found"));

            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id , user.Email , user.DisplayName , user.UserName));
        }

        public async Task<Result<bool>> CheckPasswordAsync(string email , string password , CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if ( user == null )
                return Result<bool>.Fail(Error.NotFound("User Not Found" , $"User With Email {email} Not Found"));

            return Result<bool>.Ok(await _userManager.CheckPasswordAsync(user , password));
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto , CancellationToken ct = default)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email ,
                DisplayName = registerDto.DisplayName ,
                UserName = registerDto.UserName ,
                PhoneNumber = registerDto.PhoneNumber ,
            };
            var Result = await _userManager.CreateAsync(user , registerDto.Password);
            if ( !Result.Succeeded )
            {
                var errors = Result.Errors.Select(e => new Error(e.Code , e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }

            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id , user.Email , user.DisplayName , user.UserName));
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRoles(string email , CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if ( user == null )
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User Not Found" , $"User With Email {email} Not Found"));

            var Roles = await _userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(Roles.ToList());
        }

        public async Task<Result<bool>> CheckUserEmailExistsAsync(string email , CancellationToken ct = default)
        {
            return Result<bool>.Ok(await _userManager.FindByEmailAsync(email) is not null);
        }

        public async Task<Result<AddressDto>> GetUserAdressByEmailAsync(string email , CancellationToken ct = default)
        {
            // Users => Contain All Info About User Its Act As Dbset Of ApplicationUser
            // So It Contaion Navigation Prop Of Address That I Need 
            var userResult = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(e => e.Email == email , ct);
            if ( userResult?.Address == null )
                return Result<AddressDto>.Fail(Error.NotFound("Address Not Found" , $"Can Not Find Address To User With Email {email}"));

            var Address = userResult.Address;
            return Result<AddressDto>.Ok(new AddressDto()
            {
                City = Address.City ,
                Country = Address.Country ,
                Street = Address.Street ,
                FirstName = Address.FirstName ,
                LastName = Address.LastName
            });
        }

        public async Task<Result<AddressDto>> UpdateOrInsertUserAddress(string email , AddressDto address , CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(e => e.Address).FirstOrDefaultAsync(e => e.Email == email , ct);
            if ( user?.Address == null )
            {
                user.Address = new Address()
                {
                    FirstName = address.FirstName ,
                    LastName = address.LastName ,
                    City = address.City ,
                    Country = address.Country ,
                    Street = address.Street ,
                };
            }
            else
            {
                user.Address.FirstName = address.FirstName;
                user.Address.LastName = address.LastName;
                user.Address.City = address.City;
                user.Address.Country = address.Country;
                user.Address.Street = address.Street;
            }

            var result = await _userManager.UpdateAsync(user);
            if ( result.Succeeded )
                return Result<AddressDto>.Ok(address);
            else
                return Result<AddressDto>.Fail(Error.Failure("Failure" , string.Join(';' , result.Errors.Select(e => e.Description))));
        }

    }
}
