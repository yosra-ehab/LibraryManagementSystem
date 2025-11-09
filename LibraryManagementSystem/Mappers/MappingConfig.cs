using AutoMapper;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Mappers
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            // Create your mappings here
            // Example: CreateMap<Source, Destination>();
            CreateMap<Book, DTOs.BookDTO>().ReverseMap();

        }
    }
}
