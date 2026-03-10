using System.ComponentModel.DataAnnotations;

namespace FinalProject.Entities
{
    public class Genre
{
    public int Id {get;set;}
    [Required(ErrorMessage = "Name is Required")]
    [StringLength(50, ErrorMessage = "Name too long")]
    public string Name {get;set;}
    public ICollection<Song> Songs {get;set;}
}
}
