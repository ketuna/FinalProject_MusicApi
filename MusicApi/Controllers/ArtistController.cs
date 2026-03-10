using Microsoft.AspNetCore.Mvc;
using FinalProject.Dtos;
using FinalProject.Services;

namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistController : ControllerBase
    {
        private readonly IArtistService _artistService;

        public ArtistController(IArtistService artistService)
        {
            _artistService = artistService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<ArtistResponseDto>>> GetAllArtists()
        {
            try
            {
                var artists = await _artistService.GetAllArtistAsync();
                return Ok(ApiResponseExtensions.Success(artists));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving artists.", null));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistResponseDto>> GetArtistById(int id)
        {
            try
            {
                var artist = await _artistService.GetArtistByIdAsync(id);
                if (artist == null)
                    return NotFound(ApiResponseExtensions.Fail("Artist not found.", null));
                
                return Ok(ApiResponseExtensions.Success(artist));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving the artist.", null));
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ArtistResponseDto>> CreateArtist([FromBody] CreateArtistDto createArtistDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));

                var createdArtist = await _artistService.CreateArtistAsync(createArtistDto);
                return Ok(ApiResponseExtensions.Success(createdArtist, "Artist created successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while creating the artist.", null));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistResponseDto>> UpdateArtist(int id, [FromBody] UpdateArtistDto updateArtistDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));

                var updatedArtist = await _artistService.UpdateArtistAsync(id, updateArtistDto);
                if (updatedArtist == null)
                    return NotFound(ApiResponseExtensions.Fail("Artist not found.", null));

                return Ok(ApiResponseExtensions.Success(updatedArtist, "Artist updated successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while updating the artist.", null));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteArtist(int id)
        {
            try
            {
                var deleted = await _artistService.DeleteArtistAsync(id);
                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Artist not found.", null));

                return Ok(ApiResponseExtensions.Success(null, "Artist deleted successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while deleting the artist.", null));
            }
        }

        [HttpGet("search/name/{name}")]
        public async Task<ActionResult<List<ArtistResponseDto>>> GetArtistsByName(string name)
        {
            try
            {
                var artists = await _artistService.GetArtistsByNameAsync(name);
                return Ok(ApiResponseExtensions.Success(artists));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred during search.", null));
            }
        }
    }
}