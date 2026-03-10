using FinalProject.Dtos;
using AutoMapper;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;
using FinalProject.Repositorys;

namespace FinalProject.Services
{
    public class SongService : ISongService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Song> _songRepository;

        public SongService(IMapper mapper,IRepository<Song> songRepository)
        {
            _mapper = mapper;
            _songRepository = songRepository;
        }

        public async Task<SongResponseDto> CreateSongAsync(CreateSongDto createSongDto)
        {
            var song = _mapper.Map<Song>(createSongDto);
            await _songRepository.AddAsync(song);
           await _songRepository.SaveChangesAsync();
            return _mapper.Map<SongResponseDto>(song);
        }

        public async Task<bool> DeleteSongAsync(int id)
        {
            var song = await _songRepository.GetByIdAsync(id);
            if (song == null)
            {
                return false;
            }
            _songRepository.Delete(song);
            await _songRepository.SaveChangesAsync();
            return true;
        }

       public async Task<List<SongResponseDto>> GetAllSongsAsync()
        {
            var songs = await _songRepository.Query()
                .Include(x => x.Album)
                .Include(x => x.Artist)
                .Include(x => x.Genre)
                .ToListAsync();
            return _mapper.Map<List<SongResponseDto>>(songs);
        }

        public async Task<PagedResult<SongResponseDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _songRepository.Query().Include(x => x.Album);
            var TotalCount = await query.CountAsync();
            var TotalPages = (int)Math.Ceiling(TotalCount / (double)pageSize);
            var songs = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<SongResponseDto>
            {
                Items = _mapper.Map<List<SongResponseDto>>(songs),
                TotalCount = TotalCount,
                TotalPages = TotalPages
            };

        }

        public async Task<SongResponseDto> GetSongByIdAsync(int id)
        {
            
        var song = await _songRepository.Query()
            .Include(x => x.Album)
            .Include(x => x.Artist)
            .Include(x => x.Genre)
            .FirstOrDefaultAsync(x => x.Id == id);
            
            return _mapper.Map<SongResponseDto>(song);
        }
        

       

        public async Task<List<SongResponseDto>> GetSongsByDurationAsync(string duration)
        {
            var songs = await _songRepository.Query().Where(x => x.Duration == duration).ToListAsync();
            return _mapper.Map<List<SongResponseDto>>(songs);
        }

       

        public async Task<List<SongResponseDto>> GetSongsByReleaseDateAsync(int releaseDate)
        {
            var songs = await _songRepository.Query().Where(x => x.ReleaseDate == releaseDate).ToListAsync();
            return _mapper.Map<List<SongResponseDto>>(songs);
        }

        public async Task<List<SongResponseDto>> GetSongsByTitleAsync(string title)
        {
            var songs = await _songRepository.Query().Where(x => x.Title.Contains(title)).ToListAsync();
            return _mapper.Map<List<SongResponseDto>>(songs);
        }

        public async Task<SongResponseDto> UpdateSongAsync(int id, UpdateSongDto updateSongDto)
        {
            var song = await _songRepository.GetByIdAsync(id);
            if (song == null)
            {
                return null;
            }
            _mapper.Map(updateSongDto, song);
            _songRepository.Update(song);
            await _songRepository.SaveChangesAsync();
            return _mapper.Map<SongResponseDto>(song);
        }
    }
}