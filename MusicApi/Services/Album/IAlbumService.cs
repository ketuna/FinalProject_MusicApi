using FinalProject.Dtos;

namespace FinalProject.Interfaces
{
    public interface IAlbumService
    {
        
        Task<List<AlbumResponseDto>> GetAllAlbumsAsync();
        Task<AlbumResponseDto> GetAlbumByIdAsync(int id);
        Task<AlbumResponseDto> CreateAlbumAsync(CreateAlbumDto createAlbumDto);
        Task<AlbumResponseDto> UpdateAlbumAsync(int id, UpdateAlbumDto updateAlbumDto);
        Task<bool> DeleteAlbumAsync(int id);

       
        Task<List<AlbumResponseDto>> GetAlbumsByTitleAsync(string title);
        Task<List<AlbumResponseDto>> GetAlbumsByArtistIdAsync(int artistId);
        Task<List<AlbumResponseDto>> GetAlbumsByReleaseDateAsync(string releaseDate);

        
        Task<PagedResult<AlbumResponseDto>> GetPagedAlbumsAsync(int pageNumber, int pageSize);
    }
}