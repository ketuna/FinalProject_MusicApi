using AutoMapper;
using FinalProject.Dtos;
using FinalProject.Entities;

namespace FinalProject.Profiles
{
    public class AlbumProfile : Profile
    {
        public AlbumProfile()
        {
            CreateMap<CreateAlbumDto, Album>();
            CreateMap<UpdateAlbumDto, Album>();
            
            CreateMap<Album, AlbumResponseDto>()
                .ForMember(dest => dest.ArtistName, 
                opt => opt.MapFrom(src => src.Artist.Name));
        }
    }
}