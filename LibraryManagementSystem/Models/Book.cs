using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Models
{
    //[PrimaryKey(nameof(ISBN))]
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string Author { get; set; }
       
        public string ISBN { get; set; }


    }
}
