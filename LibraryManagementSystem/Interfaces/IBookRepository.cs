using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repository
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        //public Task AddAsync(Book book);


        public Task DeleteAsync(string title);



        public Task UpdateAsync(string title, Book book);



        public Task<Book> GetByNameAsync(string title);
       
    }
}
