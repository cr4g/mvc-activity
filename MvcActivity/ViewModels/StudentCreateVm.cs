using System.ComponentModel.DataAnnotations;

namespace MvcActivity.ViewModels;

public class StudentCreateVm
{
    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Range(1.0, 5.0, ErrorMessage = "Grade must be between 1.00 and 5.00.")]
    public decimal? Grade { get; set; }
}
