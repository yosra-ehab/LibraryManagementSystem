using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repository
{
    public class BookRepository : IBookRepository
        
    {
        LibraryContext LibraryContext;
        public BookRepository(LibraryContext libraryContext)
        {
            LibraryContext = libraryContext;

        }
        public async Task AddAsync(Book book)
        {
            
          await LibraryContext.Books.AddAsync(book);
          await LibraryContext.SaveChangesAsync();



        }

        public async Task DeleteAsync(string title)
        {
            var deletedBook =await LibraryContext.Books.Where(n=>n.Title==title).FirstOrDefaultAsync();
            if (deletedBook != null)
            {
                LibraryContext.Books.Remove(deletedBook);
                await LibraryContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var foundBook = await LibraryContext.Books.FindAsync(id);
            if (foundBook != null)
            {
                LibraryContext.Books.Remove(foundBook);
                await LibraryContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await LibraryContext.Books.ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await LibraryContext.Books.FindAsync(id);
        }

        public async Task<Book> GetByNameAsync(string title)
        {
            return await LibraryContext.Books.Where(n=>n.Title==title).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(string title,Book book)
        {
           var foundBook=await LibraryContext.Books.Where(n=> n.Title==title).FirstOrDefaultAsync();
            if (foundBook != null)
                {
                 foundBook.Title = book.Title;
                 foundBook.Author = book.Author;
                 foundBook.ISBN = book.ISBN;
                await LibraryContext.SaveChangesAsync();
                }
               
        }

        public async Task UpdateAsync(Book entity)
        {
           var foundBook= await LibraryContext.Books.FindAsync(entity.Id);
            if (foundBook != null)
            {
                foundBook.Title = entity.Title;
                foundBook.Author = entity.Author;
                foundBook.ISBN = entity.ISBN;
                await LibraryContext.SaveChangesAsync();
            }
        }
    }
}
