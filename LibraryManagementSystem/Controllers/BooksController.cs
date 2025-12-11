using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        IBookServices _bookServices;
        public BooksController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _bookServices.GetAllBooksAsync();
            return Ok(books);
        }
        [HttpGet("{title}")]
        public async Task<IActionResult> GetBookByTitle(string title)
        {
            var book = await _bookServices.GetBookByTitleAsync(title);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook( BookDTO bookDTO)
        {
            var result = await _bookServices.AddBookAsync(bookDTO);
            if (!result)
            {
                return BadRequest("This Book already exists!");
            }
            return Ok("Book added successfully.");
        }
        [HttpPut("{title}")]
        public async Task<IActionResult> UpdateBook(string title, BookDTO bookDTO)
        {
            var result = await _bookServices.UpdateBookAsync(title, bookDTO);
            if (!result)
            {
                return NotFound("Book not found.");
            }
            return Ok("Book updated successfully.");
        }
        [HttpDelete("{title}")]
        public async Task<IActionResult> DeleteBook(string title)
        {
            var result = await _bookServices.DeleteBookByTitleAsync(title);
            if (!result)
            {
                return NotFound("Book not found.");
            }
            return Ok("Book deleted successfully.");
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] UploadFileDTO uploadFileDTO)
        {
            if (uploadFileDTO.File == null)
                return BadRequest("No File Selected!");

            var uploadsFolder = Path.Combine("wwwroot", "Uploads");

            Directory.CreateDirectory(uploadsFolder);

            var file = uploadFileDTO.File;

            var path = Path.Combine(uploadsFolder,file.FileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await uploadFileDTO.File.CopyToAsync(stream);
            }

            return Ok("File Uploaded");


        }

    }
}
