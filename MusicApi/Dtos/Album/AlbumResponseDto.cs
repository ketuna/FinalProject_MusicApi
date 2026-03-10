namespace FinalProject.Dtos
{
    public class AlbumResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ReleaseDate { get; set; }
        public int ArtistId { get; set; }
        public string ArtistName { get; set; } 
    }
}