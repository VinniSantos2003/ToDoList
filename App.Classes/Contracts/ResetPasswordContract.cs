using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.Contracts
{
    public class ResetPasswordContract
    {

        public ResetPasswordContract(Guid userId, string token, string newPassword)
        {
            UserId = userId;
            Token = token;
            this.newPassword = newPassword;
        }

        public Guid UserId { get; set; }
        [Required]
        public string Token { get; set; }
        [Required]
        public string newPassword { get; set; }
    }
}
