using Back.Services;
using Classes.Contracts;
using Classes.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace Back.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _config;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> register(UserContract userContract)
        {
            var user = new ApplicationUser
            {
                Email = userContract.Email,
                UserName = userContract.Name,
            };
            //Deixar o próprio aspnet realizar o hash da senha, não realizar utilizando terceiros
            var result = await _userManager.CreateAsync(user,userContract.Password);

            //Melhorar respostas http, por exemplo, retornar o resultado de forma formatada
            if (result.Succeeded)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }

        }
        [HttpPost("login")]
        public async Task<IActionResult> login(LoginContract loginContract)
        {
            var user = await _userManager.FindByEmailAsync(loginContract.Email);

            if (user == null)
            {
                return NotFound("Usuário não encontrado");
            }

            var result = await _signInManager.PasswordSignInAsync(
                 user,
                 loginContract.Password,
                 false,
                 false
                 );

            if (result.Succeeded)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest("Algo deu errado");
            }
        }
        [HttpPost("logout")]
        public async Task<IActionResult> logout()
        {
            await _signInManager.SignOutAsync();
            return Ok();
        }
        [HttpPost("forgotpassword")]
        public async Task<IActionResult> forgotPassword(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            
            if(user == null)
            {
                return NotFound("Email inexistente");
                //Verificar forma apropriada de respostas HTTP para rotas de "esquecer senha"
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            
            /*
             Preciso de uma página no front end para qual será enviado através do email um link com
            userID + token na URL
             */

            return Ok("Email enviado com sucesso");
        }
        [HttpPost("resetpassword")]
        public async Task<IActionResult> resetPassword(ResetPasswordContract passwordContract)
        {
            //Insert reset logic here
            var user = await _userManager.FindByIdAsync(passwordContract.UserId.ToString());
            var result = await _userManager.ResetPasswordAsync(user,passwordContract.Token,passwordContract.newPassword);

            if (result.Succeeded) 
            {
                return Ok();
            }
            else
            {
                return BadRequest(result.Errors);
            }

        }
    }
}
