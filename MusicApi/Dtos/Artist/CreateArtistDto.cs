using System.ComponentModel.DataAnnotations;

namespace FinalProject.Dtos
{
    public class CreateArtistDto
    {
    [Required(ErrorMessage = "Name is Required")]
    [StringLength(50, ErrorMessage = "Name too long")]
    public string Name { get; set; }
    [Required(ErrorMessage = "LastName is Required")]
    [StringLength(50, ErrorMessage = "LastName too long")]
    public string LastName { get; set; }
    [Required(ErrorMessage = "Country name is Required")]
    [StringLength(50, ErrorMessage = "Country name too long")]

    public string Country { get; set; }
    [Required(ErrorMessage = "Birth date is required")]
    public string BirthDate { get; set; }
    }
}
