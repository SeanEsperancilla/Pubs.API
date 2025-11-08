using AutoMapper;
using Pubs.API.Models;
using Pubs.API.Dto;

namespace Pubs.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity -> DTO
            CreateMap<Author, AuthorDto>();
            CreateMap<Title, TitleDto>();
            CreateMap<Publisher, PublisherDto>();
            CreateMap<Store, StoreDto>();
            CreateMap<Sale, SaleDto>();
            CreateMap<Discount, DiscountDto>();
            CreateMap<Job, JobDto>();
            CreateMap<PubInfo, PubInfoDto>();
            CreateMap<Employee, EmployeeDto>();
            CreateMap<Titleauthor, TitleauthorDto>();
            CreateMap<Roysched, RoyschedDto>();

            // DTO -> Entity (if you accept DTOs for create/update)
            CreateMap<AuthorDto, Author>();
            CreateMap<TitleDto, Title>();
            // add others as needed
        }
    }
}
