using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Classes.Enum;
using Microsoft.EntityFrameworkCore;
namespace Classes.Entities
{
    public class Note
    {   //Olhar a ultima conversa do gemini para colocar a migrations e o banco de dados sqlite no App.Classes
        public Note()
        {

        }
        public Note(string UserGuid)
        {
            this.UserGuid = UserGuid;
        }
        public Note(string? Description,string UserGuid, Priority priority)
        {
            this.Description = Description;
            this.UserGuid = UserGuid;
            
        }
 
        
        public Guid NoteId { get; set; }
        public string? Description { get; set; }
        public Priority Priority { get; set; } 
        public string UserGuid { get; set; }
        public ApplicationUser? User { get; set; }
        

    }
}
