using System.ComponentModel.DataAnnotations;

namespace trabalho_producao_leite.Components.Models;

public class Animal
{
    public int IdAnimal { get; set; }

    [Required(ErrorMessage = "Identificação obrigatória...")]
    public string Identificacao { get; set; } = string.Empty;

    public string Raca { get; set; } = string.Empty;
    
    public DateOnly DtNascimento { get; set; }

    public string Status { get; set; } = string.Empty;
    
    public ICollection<AnimalProducao> Producoes { get; set; } =
        new List<AnimalProducao>();
}