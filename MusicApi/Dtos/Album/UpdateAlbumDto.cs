using System.ComponentModel.DataAnnotations;

namespace FinalProject.Dtos
{
    public class UpdateAlbumDto
    {
        [Required(ErrorMessage = "Title is Required")]
        [StringLength(100, ErrorMessage = "Title too long")]
        public string Title { get; set; }

        [Required(ErrorMessage = "ReleaseDate is Required")]
        public string ReleaseDate { get; set; }
        public int ArtistId { get; set; }
    }
}