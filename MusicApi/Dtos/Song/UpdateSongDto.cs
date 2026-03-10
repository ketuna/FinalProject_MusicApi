using System;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.Dtos
{
    public class UpdateSongDto
    {
        [Required(ErrorMessage = "Title is Required")]
        [StringLength(100, ErrorMessage = "Title too long")]
        public string Title { get; set; }
        
        [Required(ErrorMessage = "Release Date is Required")]
        public int ReleaseDate { get; set; } 
        
        [Required(ErrorMessage = "Duration is Required")]
        public string Duration { get; set; } 
        

        [Required(ErrorMessage = "Album is Required")]
        public int? AlbumId { get; set; }

        [Required(ErrorMessage = "Artist is Required")]
        public int ArtistId { get; set; }

        [Required(ErrorMessage = "Genre is Required")]
        public int GenreId { get; set; }
    }
}