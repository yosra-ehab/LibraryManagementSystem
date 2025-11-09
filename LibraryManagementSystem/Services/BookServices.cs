using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Mappers;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repository;
using AutoMapper;

namespace LibraryManagementSystem.Services
{
    public class BookServices : IBookServices
    {
        private readonly IBookRepository _bookRepository;
         private readonly IMapper map;
        public BookServices(IBookRepository bookRepository , IMapper _map)
        {

            _bookRepository = bookRepository;
            map = _map;
        }

        public async Task<bool> AddBookAsync(BookDTO bookDTO)
        {
            var existingBook = await _bookRepository.GetByNameAsync(bookDTO.Title);
            if (existingBook != null)
            
                return false;
            
            else
            {
                var book = map.Map<Book>(bookDTO);
                
                await _bookRepository.AddAsync(book);
                return true;
            }
        }

        public async Task<bool> DeleteBookByTitleAsync(string title)
        {
            var existingBook = await  _bookRepository.GetByNameAsync(title);
            if(existingBook == null)
            
                return false;
            
            else
            {
               await _bookRepository.DeleteAsync(title);
                return true;
            }
        }

        public async Task<IEnumerable<BookDTO>> GetAllBooksAsync()
        {
            var books = await  _bookRepository.GetAllAsync();
            var bookDTOs = books.Select(b => map.Map<BookDTO>(b));
            return bookDTOs.ToList();
        }

        public async Task<BookDTO> GetBookByTitleAsync(string title)
        {
            var book = await _bookRepository.GetByNameAsync(title);
            if (book == null)
            
                return null;

            
            var bookDTO = map.Map<BookDTO>(book);
            return bookDTO;
        }

        public async Task<bool> UpdateBookAsync(string title, BookDTO bookDTO)
        {
            var existingBook = await _bookRepository.GetByNameAsync(title);
            if (existingBook == null)
            
                return false;
            
            else
            {
               existingBook.Title = bookDTO.Title;
                existingBook.Author = bookDTO.Author;
                existingBook.ISBN = bookDTO.ISBN;

                await _bookRepository.UpdateAsync(title, existingBook);
                return true;
            }
        }
    }
}
