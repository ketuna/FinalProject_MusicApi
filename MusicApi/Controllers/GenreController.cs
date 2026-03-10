
using Microsoft.AspNetCore.Mvc;
using FinalProject.Dtos;
using FinalProject.Services;
namespace FinalProject.Controllerss
{
     [Route("api/[controller]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService _genreService;
        public GenreController (IGenreService genreService)
        {
            _genreService = genreService;
        }
    

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<List<GenreResponseDto>>> GetAllGenres()
            {
                try
                {
                    var genres = await _genreService.GetAllGenresAsync();
                    return Ok(ApiResponseExtensions.Success(genres));
                }
                catch
                {
                    return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving genres.", null));
                }
            }


        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreResponseDto>> GetGenreById(int id)
        {
            try
            {
                var genre = await _genreService.GetGenreByIdAsync(id);
                if (genre == null)
                    return NotFound(ApiResponseExtensions.Fail("Genre not found.", null));
                
                return Ok(ApiResponseExtensions.Success(genre));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while retrieving the genre.", null));
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<GenreResponseDto>> CreateGenre([FromBody] CreateGenreDto createGenreDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseExtensions.Fail("Validation failed.", null));
                }

                var createdGenre = await _genreService.CreateGenreAsync(createGenreDto);
                return Ok(ApiResponseExtensions.Success(createdGenre, "Genre created successfully."));
            }
            catch (Exception ex)
            {

                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while creating the genre.", null));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            try
            {
                var deleted = await _genreService.DeleteGenreAsync(id);
                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Genre not found.", null));

                return Ok(ApiResponseExtensions.Success(null, "Genre deleted successfully."));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("An error occurred while deleting the genre.", null));
            }
        }
    }
}
