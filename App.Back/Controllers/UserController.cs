using Classes.Contracts;
using Classes.Entities;
using Back.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Back.Controllers
{
   
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ApplicationUserServices _userServices;
        public UserController(ApplicationUserServices userServices)
        {
            _userServices = userServices;
        }

        [HttpGet]
        public async Task<ActionResult> GetUsers()
        {
            var users = await _userServices.GetUsers();
            return users.Count is > 0 ? Ok(users) : NoContent();
        }
        [HttpGet("{guid}")]
        public async Task<ActionResult> GetUser(string guid)
        {
            var user = await _userServices.GetUser(guid);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult> Post(UserContract userContract)
        {
            await _userServices.SaveUser(userContract);
            return Created();
        }

        [HttpPut("{guid}")]
        public async Task<ActionResult> Put(UserContract userContract,string guid)
        {
            var edited = await _userServices.EditUser(userContract, guid);
            if (edited)
            {
                return NoContent();
            }
            return Created();
        }
        [HttpDelete("{guid}")]
        public async Task<ActionResult> Delete(string guid)
        {
            await _userServices.DeleteUser(guid);
            return NoContent();
        }
    }
}
