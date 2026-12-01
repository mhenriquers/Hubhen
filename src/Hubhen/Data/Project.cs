using System.ComponentModel.DataAnnotations;

namespace Hubhen.Data;

public class Project
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(80, ErrorMessage = "Máximo de 80 caracteres.")]
    [Display(Name = "Título")]
    public string Title { get; set; } = "";

    [StringLength(200, ErrorMessage = "Máximo de 200 caracteres.")]
    [Display(Name = "Descrição curta")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Informe o link.")]
    [Url(ErrorMessage = "Link inválido (use http:// ou https://).")]
    [StringLength(500)]
    [Display(Name = "Link")]
    public string Url { get; set; } = "";

    [Display(Name = "Visível no site")]
    public bool IsVisible { get; set; } = true;

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
