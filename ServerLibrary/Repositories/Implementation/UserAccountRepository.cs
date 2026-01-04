using BaseLibrary.Dto;
using BaseLibrary.Entities;
using BaseLibrary.Reponse;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ServerLibrary.Data;
using ServerLibrary.Helpers;
using ServerLibrary.Repositories.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ServerLibrary.Repositories.Implementation
{
    internal class UserAccountRepository (IOptions<JwtSection> config, AppDbContext appDbContext) : IUserAccount
    {
        public async Task<GeneralResponse> CreateAsync(Register user)
        {
            if(user is null) return new GeneralResponse(false, "Model is empty");

            var checkuser = await FindUserByEmail(user.Email!);
            if(checkuser != null) return new GeneralResponse(false, "User Registered Already");

            //Save User
            var applicationuser = await AddToDatabase(new ApplicationUser()
            {
                FullName = user.FullName,
                Email = user.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(user.Password)

            });

            //Check, Create and Assign roles

            var checkAdminRole = await appDbContext.SystemRoles.FirstOrDefaultAsync(_ => _.Name!.Equals(Constants.Admin));
            if (checkAdminRole is null)
            {
                var CreateAdminRole = await AddToDatabase(new SystemRole() { Name = Constants.Admin });
                await AddToDatabase(new UserRole()
                {
                    RoleId = CreateAdminRole.Id,
                    UserId = applicationuser.Id
                });
                return new GeneralResponse(true, "Account Created Successfully"); 
                
            }
        }

        public Task<LoginResponse> SignInAsync(Login user)
        {
            throw new NotImplementedException();
        }

        private async Task<ApplicationUser> FindUserByEmail(string email) =>
            await appDbContext.ApplicationUsers.FirstOrDefaultAsync(_ => _.Email!.ToLower()!.Equals(email!.ToLower()));

        private async Task<T> AddToDatabase<T>(T Model) where T : class
        {
            var result = appDbContext.Add(Model!);
            await appDbContext.SaveChangesAsync();
            return (T)result.Entity;
        }

    }
}
