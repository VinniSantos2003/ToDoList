using Classes.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Classes.Entities;
using Microsoft.AspNetCore.Identity;

namespace Back.Services
{
    public class ApplicationUserServices
    {
        private readonly ToDoListContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        public ApplicationUserServices(ToDoListContext dbContext,UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }
        //GET
        public async Task<List<ApplicationUser>> GetUsers()
        {
            return await _userManager.Users.ToListAsync();
        }
        public async Task<ApplicationUser> GetUser(string guid)
        {
            return await _userManager.FindByIdAsync(guid);
        }

        //POST
        public async Task SaveUser(UserContract userContract)
        {
            try
            {
                var user = new ApplicationUser
                {
                    UserName = userContract.Name,
                    Email = userContract.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(userContract.Password)
                };
                var res = await _userManager.CreateAsync(user);
                
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
            }
        }
        //PUT
        public async Task<bool> EditUser(UserContract userContract, string guid)
        {
            var user = await _userManager.FindByIdAsync(guid);
            if(user == null)
            {
                var newUser = new ApplicationUser
                {
                    UserName = userContract.Name,
                    Email = userContract.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(userContract.Password) 
                };
                await _userManager.CreateAsync(newUser);
                return false;
            }
            user.UserName = userContract.Name;
            user.Email = userContract.Email;
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userContract.Password);
            return true;
            
        }
        //DELETE
        public async Task DeleteUser(string guid)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(guid);
                await _userManager.DeleteAsync(user);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
            }
        }
    }
}
