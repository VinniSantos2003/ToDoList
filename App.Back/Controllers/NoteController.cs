using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Classes.Contracts;
using Classes.Entities;
using Back.Services;
namespace Back.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly NoteServices _noteServices;
        public NoteController(NoteServices noteServices)
        {
            _noteServices = noteServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<Note>>> Get()
        {
            var notes = await _noteServices.GetNotes();

            return Ok(notes);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Note>> Get(Guid id, ToDoListContext _dbContext)
        {
            var note = await _noteServices.GetNote(id);
            return Ok(note);
        }
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<Note>>> GetNotesFromUser(string userGuid)
        {
            var notes = await _noteServices.GetNotesFromUser(userGuid);
            return notes is null ? NoContent() : Ok(notes);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] NoteContract noteContract, ToDoListContext _dbContext)
        {
            await _noteServices.SaveNote(noteContract);
            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(NoteContract noteContract, Guid id, ToDoListContext _dbContext)
        {
            //Consertar isso depois, tipo de retorno incompatível com o endpoint
            var edited = _noteServices.EditNote(noteContract, id);
            if (edited.Result)
            {
                return NoContent();
            }
            return NotFound(); 
            
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _noteServices.DeleteNote(id); 
            return Ok();
        }
    }
}
