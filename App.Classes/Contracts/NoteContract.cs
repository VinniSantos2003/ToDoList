using Classes.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.Contracts
{
    public record class NoteContract(
        [Required] string Description,
        [Required] string UserGuid,
        [Required] Priority Priority
        );
     
}
