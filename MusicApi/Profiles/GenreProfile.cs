using AutoMapper;
using FinalProject.Dtos;
using FinalProject.Entities;


namespace FinalProject.Profiles
{
    public class GenreProfile : Profile
    {
       public GenreProfile()
        {
            CreateMap<Genre, GenreResponseDto>();
            CreateMap<CreateGenreDto,Genre>();
            CreateMap<UpdateGenreDto, Genre>();
           
        }
    }
}