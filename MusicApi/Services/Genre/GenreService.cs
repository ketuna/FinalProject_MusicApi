using FinalProject.Dtos;
using AutoMapper;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;
using FinalProject.Repositorys;

namespace FinalProject.Services
{
    public class GenreService : IGenreService
    {
        private readonly IRepository<Genre> _genreRepository;
        private readonly IMapper _mapper;

        public GenreService(IRepository<Genre> genreRepository, IMapper mapper)
        {
            _genreRepository = genreRepository;
            _mapper = mapper;
        }

        public async Task<GenreResponseDto> CreateGenreAsync(CreateGenreDto createGenreDto)
        {
            var genre = _mapper.Map<Genre>(createGenreDto);
            await _genreRepository.AddAsync(genre);
            await _genreRepository.SaveChangesAsync();
            return _mapper.Map<GenreResponseDto>(genre);
        }

        public async Task<bool> DeleteGenreAsync(int id)
        {
           var genre = await _genreRepository.GetByIdAsync(id);
            if (genre == null)
            {
                return false;
            }
            _genreRepository.Delete(genre);
            await _genreRepository.SaveChangesAsync();
            return true;
        }

        public async Task<List<GenreResponseDto>> GetAllGenresAsync()
        {
            var genres = await _genreRepository.ListAllAsync();
            return _mapper.Map<List<GenreResponseDto>>(genres);
        }

        public async Task<GenreResponseDto> GetGenreByIdAsync(int id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if(genre == null)
            {
                return null;
            }
            return _mapper.Map<GenreResponseDto>(genre);
        }

        public async Task<List<GenreResponseDto>> GetGenresByNameAsync(string name)
        {
            var genre = await _genreRepository.Query().Where(x => x.Name.Contains(name)).ToListAsync();
            return _mapper.Map<List<GenreResponseDto>>(genre);
        }

        public async Task<PagedResult<GenreResponseDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _genreRepository.Query();
            var TotalCount = await query.CountAsync();
            var TotalPages = (int)Math.Ceiling(TotalCount / (double)pageSize);
            var genres = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<GenreResponseDto>
            {
                Items = _mapper.Map<List<GenreResponseDto>>(genres),
                TotalCount = TotalCount,
                TotalPages = TotalPages
            };
        }

        public async Task<GenreResponseDto> UpdateGenreAsync(int id, UpdateGenreDto updateGenreDto)
        {
            var genres = await _genreRepository.GetByIdAsync(id);
            if(genres == null)
            {
                return null;
            }
            _mapper.Map(updateGenreDto,genres);
            _genreRepository.Update(genres);
            await _genreRepository.SaveChangesAsync();
            return _mapper.Map<GenreResponseDto>(genres);

        }
    }
}