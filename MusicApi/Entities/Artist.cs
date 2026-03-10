using System.ComponentModel.DataAnnotations;

namespace FinalProject.Entities
{
    public class Artist
{
    public int Id {get;set;}
    [Required(ErrorMessage = "Name is Required")]
    [StringLength(50, ErrorMessage = "Name too long")]

    public string Name {get;set;}
    [Required(ErrorMessage = "LastName is Required")]
    [StringLength(50, ErrorMessage = "LastName too long")]
    public string LastName {get;set;}
    [Required(ErrorMessage = "Country name is Required")]
    [StringLength(50, ErrorMessage = "Country name too long")]
    public string Country {get;set;}
    [Required(ErrorMessage = "BirthDate is Required")]
    public string BirthDate {get;set;}

    public ICollection<Song> Songs { get; set; }
    public ICollection<Album> Albums { get; set; }



}
}

