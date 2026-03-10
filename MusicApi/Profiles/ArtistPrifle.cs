using AutoMapper;
using FinalProject.Dtos;
using FinalProject.Entities;
namespace FinalProject.Profiles
{
    public class ArtistProfile : Profile
    {
        public ArtistProfile()
        {
            CreateMap<CreateArtistDto, Artist>();
            CreateMap<UpdateArtistDto, Artist>();
            
            CreateMap<Artist, ArtistResponseDto>();
        }
    }
}