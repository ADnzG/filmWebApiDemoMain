
using AutoMapper;
using Entities;
using Entities.DTOs;
using Profile = AutoMapper.Profile;

namespace WebApiDemo2.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
  
            CreateMap<FilmListing, FilmListing>().ForMember(dest => dest.FilmDirector, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


            CreateMap<FilmDirector, FilmDirector>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<FilmListing, FilmListingDTO>()// Optional: prevent circular mapping
                            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<FilmListingDTO, FilmListing>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            
            CreateMap<FilmListingPostDTO, FilmListing>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<FilmDirectorDTO, FilmDirector>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            
            CreateMap<FilmDirectorPostDTO, FilmDirector>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            //CreateMap<FilmDirector, FilmDirectorDTO>()
            //.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<FilmDirector, FilmDirectorDTO>()
                        .ForMember(dest => dest.FilmsDirected, opt => opt.MapFrom(src => src.FilmsDirected))
                        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        }
    }
}
