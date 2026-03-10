using FinalProject.Dtos;
using AutoMapper;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;
using FinalProject.Repositorys;
namespace FinalProject.Services
{
    public class ArtistService : IArtistService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Artist> _artistRepository;

        public ArtistService(IMapper mapper, IRepository<Artist> artistRepository)
        {
            _mapper = mapper;
            _artistRepository = artistRepository;
        }

        public async Task<ArtistResponseDto> CreateArtistAsync(CreateArtistDto createArtistDto)
        {
            var artist = _mapper.Map<Artist>(createArtistDto);
            await _artistRepository.AddAsync(artist);
            await _artistRepository.SaveChangesAsync();
            return _mapper.Map<ArtistResponseDto>(artist);
        }

        public async Task<bool> DeleteArtistAsync(int id)
        {
            var artist = await _artistRepository.GetByIdAsync(id);
            if (artist == null)
            {
                return false;
            }
            _artistRepository.Delete(artist);
            await _artistRepository.SaveChangesAsync();
            return true;
        }

        public async Task<List<ArtistResponseDto>> GetAllArtistAsync()
        {
            var artists = await _artistRepository.ListAllAsync();
            return _mapper.Map<List<ArtistResponseDto>>(artists);
        }

        public async Task<ArtistResponseDto> GetArtistByIdAsync(int id)
        {
            var artist = await _artistRepository.GetByIdAsync(id);
            if (artist == null)
            {
                return null;
            }
            return _mapper.Map<ArtistResponseDto>(artist);
        }

        public async Task<List<ArtistResponseDto>> GetArtistsByBirthDateAsync(string birthDate)
        {
            var artists = await _artistRepository.Query()
                .Where(x => x.BirthDate == birthDate)
                .ToListAsync();
            return _mapper.Map<List<ArtistResponseDto>>(artists);
        }

        public async Task<List<ArtistResponseDto>> GetArtistsByCountryAsync(string country)
        {
            var artists = await _artistRepository.Query()
                .Where(x => x.Country.ToLower() == country.ToLower())
                .ToListAsync();
            return _mapper.Map<List<ArtistResponseDto>>(artists);
        }

        public async Task<List<ArtistResponseDto>> GetArtistsByLastNameAsync(string lastName)
        {
            var artists = await _artistRepository.Query()
                .Where(x => x.LastName.ToLower().Contains(lastName))
                .ToListAsync();
            return _mapper.Map<List<ArtistResponseDto>>(artists);
        }

        public async Task<List<ArtistResponseDto>> GetArtistsByNameAsync(string name)
        {
            var artists = await _artistRepository.Query()
                .Where(x => x.Name.ToLower().Contains(name))
                .ToListAsync();
            return _mapper.Map<List<ArtistResponseDto>>(artists);
        }

        public async Task<PagedResult<ArtistResponseDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            
            var query = _artistRepository.Query().Include(x => x.Songs);
            var TotalCount = await query.CountAsync();
            var TotalPages = (int)Math.Ceiling(TotalCount / (double)pageSize);
            var artists = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<ArtistResponseDto>
            {
                Items = _mapper.Map<List<ArtistResponseDto>>(artists),
                TotalCount = TotalCount,
                TotalPages = TotalPages
            };
        }

        public async Task<ArtistResponseDto> UpdateArtistAsync(int id, UpdateArtistDto updateArtistDto)
        {
            var artist = await _artistRepository.GetByIdAsync(id);
            if (artist == null)
            {
                return null;
            }
            _mapper.Map(updateArtistDto, artist);
            _artistRepository.Update(artist);
            await _artistRepository.SaveChangesAsync();
            return _mapper.Map<ArtistResponseDto>(artist);
        }

       
    }
}