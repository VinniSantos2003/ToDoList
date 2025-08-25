using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.Contracts
{
    public  class LoginContract
    {
        public LoginContract() { }

        public LoginContract(string email, string password)
        {
            this.Email = email;
            this.Password = password;
        }
        [Required(ErrorMessage ="O email é necessário")]
        [EmailAddress(ErrorMessage = "Formato invádlido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "A senha é necessária")]
        public string Password { get; set; }
    }
}
