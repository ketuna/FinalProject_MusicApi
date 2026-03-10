using AutoMapper;
using FinalProject.Dtos;
using FinalProject.Entities;

namespace FinalProject.Profiles
{
    public class SongProfile : Profile
    {
        public SongProfile()
        {
            CreateMap<CreateSongDto, Song>();
            CreateMap<UpdateSongDto, Song>();

            CreateMap<Song, SongResponseDto>()
               
                .ForMember(dest => dest.AlbumTitle, 
                           opt => opt.MapFrom(src => src.Album.Title))
                           
                
                .ForMember(dest => dest.ArtistName, 
                           opt => opt.MapFrom(src => src.Artist.Name))
                           
                .ForMember(dest => dest.GenreName, 
                           opt => opt.MapFrom(src => src.Genre.Name));
        }
    }
}