using System;

namespace FinalProject.Dtos
{
    public class SongResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ReleaseDate { get; set; }
        public string Duration { get; set; }
        

        public int AlbumId { get; set; }
        public int ArtistId { get; set; }
        public int GenreId { get; set; }

 
        public string AlbumTitle { get; set; }
        public string ArtistName { get; set; }
        public string GenreName { get; set; }
    }
}