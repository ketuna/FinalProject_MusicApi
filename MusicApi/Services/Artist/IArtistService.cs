using FinalProject.Dtos;
using FinalProject.Entities;


namespace FinalProject.Services
{
    public interface IArtistService
    {
         Task<List<ArtistResponseDto>> GetAllArtistAsync();
        Task<ArtistResponseDto> GetArtistByIdAsync(int id);
        Task<ArtistResponseDto> CreateArtistAsync(CreateArtistDto createArtistDto);
        Task<ArtistResponseDto> UpdateArtistAsync(int id, UpdateArtistDto updateArtisteDto);
        Task<bool> DeleteArtistAsync(int id);




    
        Task<List<ArtistResponseDto>> GetArtistsByNameAsync(string name);
        Task<List<ArtistResponseDto>> GetArtistsByLastNameAsync(string lastName);
        Task<List<ArtistResponseDto>> GetArtistsByCountryAsync(string country);
        Task<List<ArtistResponseDto>> GetArtistsByBirthDateAsync(string birthDate);
        Task<PagedResult<ArtistResponseDto>> GetPagedAsync(int pageNumber, int pageSize);
}


}
