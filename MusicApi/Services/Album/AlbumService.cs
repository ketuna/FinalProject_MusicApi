using FinalProject.Dtos;
using AutoMapper;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;
using FinalProject.Repositorys;
using FinalProject.Interfaces;

namespace FinalProject.Services
{
    public class AlbumService : IAlbumService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Album> _albumRepository;

        public AlbumService(IMapper mapper, IRepository<Album> albumRepository)
        {
            _mapper = mapper;
            _albumRepository = albumRepository;
        }

       
        public async Task<AlbumResponseDto> CreateAlbumAsync(CreateAlbumDto createAlbumDto)
        {
            var album = _mapper.Map<Album>(createAlbumDto);
            await _albumRepository.AddAsync(album);
            await _albumRepository.SaveChangesAsync();

            
            var result = await _albumRepository.Query()
                .Include(x => x.Artist)
                .FirstOrDefaultAsync(x => x.Id == album.Id);

            return _mapper.Map<AlbumResponseDto>(result);
        }

        
        public async Task<bool> DeleteAlbumAsync(int id)
        {
            var album = await _albumRepository.GetByIdAsync(id);
            if (album == null) return false;

            _albumRepository.Delete(album);
            await _albumRepository.SaveChangesAsync();
            return true;
        }

        
        public async Task<List<AlbumResponseDto>> GetAllAlbumsAsync()
        {
            var albums = await _albumRepository.Query()
                .Include(x => x.Artist)
                .ToListAsync();

            return _mapper.Map<List<AlbumResponseDto>>(albums);
        }

       
        public async Task<AlbumResponseDto> GetAlbumByIdAsync(int id)
        {
            var album = await _albumRepository.Query()
                .Include(x => x.Artist)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (album == null) return null;

            return _mapper.Map<AlbumResponseDto>(album);
        }

        
        public async Task<List<AlbumResponseDto>> GetAlbumsByTitleAsync(string title)
        {
            var albums = await _albumRepository.Query()
                .Include(x => x.Artist)
                .Where(x => x.Title.Contains(title))
                .ToListAsync();

            return _mapper.Map<List<AlbumResponseDto>>(albums);
        }

        
        public async Task<List<AlbumResponseDto>> GetAlbumsByArtistIdAsync(int artistId)
        {
            var albums = await _albumRepository.Query()
                .Include(x => x.Artist)
                .Where(x => x.ArtistId == artistId)
                .ToListAsync();

            return _mapper.Map<List<AlbumResponseDto>>(albums);
        }

        
        public async Task<PagedResult<AlbumResponseDto>> GetPagedAlbumsAsync(int pageNumber, int pageSize)
        {
            var query = _albumRepository.Query().Include(x => x.Artist);
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var albums = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<AlbumResponseDto>
            {
                Items = _mapper.Map<List<AlbumResponseDto>>(albums),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }

        
        public async Task<AlbumResponseDto> UpdateAlbumAsync(int id, UpdateAlbumDto updateAlbumDto)
        {
            var album = await _albumRepository.GetByIdAsync(id);
            if (album == null) return null;

            _mapper.Map(updateAlbumDto, album);
            _albumRepository.Update(album);
            await _albumRepository.SaveChangesAsync();

            var updatedAlbum = await _albumRepository.Query()
                .Include(x => x.Artist)
                .FirstOrDefaultAsync(x => x.Id == id);

            return _mapper.Map<AlbumResponseDto>(updatedAlbum);
        }

    public async Task<List<AlbumResponseDto>> GetAlbumsByReleaseDateAsync(string releaseDate)
        {
            var albums = await _albumRepository.Query()
            .Include(x => x.Artist) 
            .Where(x => x.ReleaseDate == releaseDate)
            .ToListAsync();

            return _mapper.Map<List<AlbumResponseDto>>(albums);
        }
    }
}