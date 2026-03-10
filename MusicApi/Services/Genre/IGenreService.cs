using FinalProject.Dtos;


namespace FinalProject.Services
{
    public interface IGenreService
    {
         Task<List<GenreResponseDto>> GetAllGenresAsync();
        Task<GenreResponseDto> GetGenreByIdAsync(int id);
        Task<GenreResponseDto> CreateGenreAsync(CreateGenreDto createGenreDto);
        Task<GenreResponseDto> UpdateGenreAsync(int id, UpdateGenreDto updateGenreDto);
        Task<bool> DeleteGenreAsync(int id);


        Task<List<GenreResponseDto>> GetGenresByNameAsync(string name);
        Task<PagedResult<GenreResponseDto>> GetPagedAsync(int pageNumber, int pageSize);
       
    }
}