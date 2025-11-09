using LibraryManagementSystem.DTOs;

namespace LibraryManagementSystem.Services
{
    public interface IBookServices
       
        
    {
        Task<bool> AddBookAsync(BookDTO bookDTO);
        Task<IEnumerable<BookDTO>> GetAllBooksAsync();
        Task<BookDTO> GetBookByTitleAsync(string title);
        Task<bool> UpdateBookAsync(string title, BookDTO bookDTO);
        Task<bool> DeleteBookByTitleAsync(string title);

    }
}
