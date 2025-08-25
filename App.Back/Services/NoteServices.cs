using Classes.Contracts;
using Classes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Back.Services
{   
    public class NoteServices
    {
        private readonly ToDoListContext _dbContext;
        public NoteServices(ToDoListContext dbContext) {
            _dbContext = dbContext;
        }
        // GET
        public async Task<List<Note>>  GetNotes()
        {
            return await _dbContext.Notes.ToListAsync();
        }
        public async Task<List<Note>> GetNotesFromUser(string guid)
        {
            var notesFromUser = _dbContext.Notes.Where(x => x.UserGuid == guid).ToListAsync();
            return await notesFromUser;
        }
        public async Task<Note> GetNote(Guid id)
        {
            return await _dbContext.Notes.FindAsync(id);
        }
        //POST
        public async Task SaveNote(NoteContract noteContract)
        {
            try
            {
                var  note = new Note(noteContract.Description, noteContract.UserGuid, noteContract.Priority);
                note.User = _dbContext.Users.Find(note.UserGuid);

                _dbContext.Notes.Add(note);
                await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex) 
            {
                Console.Write(ex.ToString());   
            }

        } 
        //PUT
        public async Task<bool> EditNote(NoteContract noteContract,Guid id)
        {
            try
            {
                var note = await _dbContext.Notes.FindAsync(id);
                if (note == null) {
                    return false;
                }

                note.Priority = noteContract.Priority;
                note.Description = noteContract.Description; 

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }

        }
        //DELETE
        public async Task DeleteNote(Guid id)
        {
            try
            {
                Note n = new Note { NoteId  = id };
                _dbContext.Entry(n).State = EntityState.Deleted;
                await _dbContext.SaveChangesAsync();

            }catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }
        }
    }
}
