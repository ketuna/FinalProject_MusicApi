using System.ComponentModel.DataAnnotations;

namespace FinalProject.Dtos
{
    public class CreateGenreDto
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, ErrorMessage = "Name too long")]
        public string Name {get;set;}
    }
}