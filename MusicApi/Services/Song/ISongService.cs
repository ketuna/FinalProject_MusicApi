using FinalProject.Dtos;
namespace FinalProject.Services
{
    public interface ISongService
    {
        Task<List<SongResponseDto>> GetAllSongsAsync();
        Task<SongResponseDto> GetSongByIdAsync(int id);
        Task<SongResponseDto> CreateSongAsync(CreateSongDto createSongDto);
        Task<SongResponseDto> UpdateSongAsync(int id, UpdateSongDto updateSongDto);
        Task<bool> DeleteSongAsync(int id);
       
        Task<List<SongResponseDto>> GetSongsByReleaseDateAsync(int releaseDate);
        Task<List<SongResponseDto>> GetSongsByDurationAsync(string duration);
        Task<List<SongResponseDto>> GetSongsByTitleAsync(string title);
        Task<PagedResult<SongResponseDto>> GetPagedAsync(int pageNumber, int pageSize);
        
    }
}