using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Models
{
    public class LibraryContext: DbContext
    {
        public virtual DbSet<Book> Books { get; set; }
        public LibraryContext(DbContextOptions<LibraryContext> options): base(options)
        {
            
        }

    }
}
