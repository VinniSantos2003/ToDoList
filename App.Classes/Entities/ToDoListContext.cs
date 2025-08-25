using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Classes.Entities
{
    public class ToDoListContext : IdentityDbContext<ApplicationUser>
    {
        public ToDoListContext() { }
        public ToDoListContext(DbContextOptions<ToDoListContext> options) : base(options) { }
        public DbSet<Note> Notes { get; set; }
       

    }
}
