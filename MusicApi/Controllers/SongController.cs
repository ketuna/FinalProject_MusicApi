using Microsoft.AspNetCore.Mvc;
using FinalProject.Dtos;
using FinalProject.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SongController : ControllerBase
    {
        private readonly ISongService _songService;

        public SongController(ISongService songService)
        {
            _songService = songService;
        }
        [Authorize]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<SongResponseDto>>> GetAllSongs()
        {
            try
            {
                var songs = await _songService.GetAllSongsAsync();
                return Ok(ApiResponseExtensions.Success(songs));
            }
            catch
            {
              return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving songs.",null));  
            }
        }
        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SongResponseDto>> GetSongById(int id)
        {
            try
            {
                var song = await _songService.GetSongByIdAsync(id);
                if (song == null)
                    return NotFound(ApiResponseExtensions.Fail("Song not found.", null));
                return Ok(ApiResponseExtensions.Success(song));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving the song.", null));
            }
        }
        [Authorize]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SongResponseDto>> CreateSong([FromBody]CreateSongDto createSongDto)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));
                }
                var createdSong = await _songService.CreateSongAsync(createSongDto);
                return Ok(ApiResponseExtensions.Success(createdSong, "Song created successfully."));
                
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while creating the song.", null));
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SongResponseDto>> UpdateSong(int id, UpdateSongDto updateSongDto)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));
                }
                var updatedSong = await _songService.UpdateSongAsync(id, updateSongDto);
                if (updatedSong == null)
                    return NotFound(ApiResponseExtensions.Fail("Song not found.", null));
                return Ok(ApiResponseExtensions.Success(updatedSong, "Song updated successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while updating the song.", null));
            }
        }
        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSong(int id)
        {
            try
            {
                var deleted = await _songService.DeleteSongAsync(id);
                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Song not found.", null));
                return Ok(ApiResponseExtensions.Success(null, "Song deleted successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while deleting the song.", null));
            }
            
        } 
        [Authorize]
        [HttpGet("byReleaseDate/{releaseDate}")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SongResponseDto>>> GetSongsByReleaseDate(int releaseDate)
        {
            try
            {  
                var songs = await _songService.GetSongsByReleaseDateAsync(releaseDate);
                return Ok(ApiResponseExtensions.Success(songs));
            }
            catch
            {       
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving songs by release date.", null));
            }       
        }
        [Authorize]
        [HttpGet("byDuration/{duration}")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SongResponseDto>>> GetSongsByDuration(string duration)
        {
            try
            {
                var songs = await _songService.GetSongsByDurationAsync(duration);
                return Ok(ApiResponseExtensions.Success(songs));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving songs by duration.", null));
            }
        }
        [Authorize]
        [HttpGet("byTitle/{title}")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SongResponseDto>>> GetSongsByTitle(string title)
        {
            try
            {
                var songs = await _songService.GetSongsByTitleAsync(title);
                return Ok(ApiResponseExtensions.Success(songs));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving songs by title.", null));
            }
        }
        [Authorize]
        [HttpGet("paged")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            try
            {
                if(page <= 0 || pageSize <= 0)
                {
                    return BadRequest(ApiResponseExtensions.Fail("Page number and page size must be greater than zero.", null));
                }
                var pagedResult = await _songService.GetPagedAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(pagedResult));
                
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving paged songs.", null));
            }
        }
    }
}