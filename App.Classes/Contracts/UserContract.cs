using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.Contracts
{
    public record class UserContract
    {
        public UserContract() { }

        public UserContract(string name,string email,string password)
        {
            this.Name = name; 
            this.Email = email;
            this.Password = password;
        }
        [Required(ErrorMessage = "O nome é necessário")]
        public string Name { get; set; }
        [Required(ErrorMessage = "O email é necessário")]
        [EmailAddress(ErrorMessage ="Formato de email inválido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "A senha é necessária")]
        public string Password { get; set; }
  
    }
   
}
