using System.ComponentModel.DataAnnotations;

namespace FinalProject.Entities
{
    public class Album
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is Required")]
    [StringLength(100, ErrorMessage = "Title too long")]
    public string Title { get; set; }

    [Required(ErrorMessage = "ReleaseDate is Required")]
    public string ReleaseDate { get; set; }

    public int ArtistId { get; set; }
    public Artist Artist { get; set; }

    public ICollection<Song> Songs { get; set; }
}
    
}
