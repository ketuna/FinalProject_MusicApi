using Microsoft.AspNetCore.Mvc;
using FinalProject.Dtos;
using FinalProject.Interfaces;

namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlbumController : ControllerBase
    {
        private readonly IAlbumService _albumService;

        public AlbumController(IAlbumService albumService)
        {
            _albumService = albumService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<AlbumResponseDto>>> GetAllAlbums()
        {
            try
            {
                var albums = await _albumService.GetAllAlbumsAsync();
                return Ok(ApiResponseExtensions.Success(albums));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving albums.", null));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AlbumResponseDto>> GetAlbumById(int id)
        {
            try
            {
                var album = await _albumService.GetAlbumByIdAsync(id);
                if (album == null)
                    return NotFound(ApiResponseExtensions.Fail("Album not found.", null));

                return Ok(ApiResponseExtensions.Success(album));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving the album.", null));
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AlbumResponseDto>> CreateAlbum([FromBody] CreateAlbumDto createAlbumDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));

                var createdAlbum = await _albumService.CreateAlbumAsync(createAlbumDto);
                return Ok(ApiResponseExtensions.Success(createdAlbum, "Album created successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while creating the album.", null));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AlbumResponseDto>> UpdateAlbum(int id, [FromBody] UpdateAlbumDto updateAlbumDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));

                var updatedAlbum = await _albumService.UpdateAlbumAsync(id, updateAlbumDto);
                if (updatedAlbum == null)
                    return NotFound(ApiResponseExtensions.Fail("Album not found.", null));

                return Ok(ApiResponseExtensions.Success(updatedAlbum, "Album updated successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while updating the album.", null));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAlbum(int id)
        {
            try
            {
                var deleted = await _albumService.DeleteAlbumAsync(id);
                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Album not found.", null));

                return Ok(ApiResponseExtensions.Success(null, "Album deleted successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while deleting the album.", null));
            }
        }

        [HttpGet("byTitle/{title}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AlbumResponseDto>>> GetAlbumsByTitle(string title)
        {
            try
            {
                var albums = await _albumService.GetAlbumsByTitleAsync(title);
                return Ok(ApiResponseExtensions.Success(albums));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred during title search.", null));
            }
        }

        [HttpGet("byArtist/{artistId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AlbumResponseDto>>> GetAlbumsByArtist(int artistId)
        {
            try
            {
                var albums = await _albumService.GetAlbumsByArtistIdAsync(artistId);
                return Ok(ApiResponseExtensions.Success(albums));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred during artist search.", null));
            }
        }

        [HttpGet("paged")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            try
            {
                if (page <= 0 || pageSize <= 0)
                    return BadRequest(ApiResponseExtensions.Fail("Invalid page parameters.", null));

                var result = await _albumService.GetPagedAlbumsAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving paged albums.", null));
            }
        }
    }
}