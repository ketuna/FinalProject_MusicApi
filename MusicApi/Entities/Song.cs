using System;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.Entities
{
    public class Song
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Title is Required")]
        [StringLength(100, ErrorMessage = "Title too long")]
        public string Title { get; set; }
        
        [Required(ErrorMessage = "Release Date is Required")]
        public int ReleaseDate { get; set; }
        
        [Required(ErrorMessage = "Duration is Required")]
        public string Duration { get; set; } 


        public int ArtistId { get; set; }
        public Artist Artist { get; set; }
        
        public int? AlbumId { get; set; }
        public Album Album { get; set; }
        
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
        
    
        public bool IsAvailable { get; set; }
    }
}