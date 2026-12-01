using System.ComponentModel.DataAnnotations;

namespace trabalho_producao_leite.Components.Models;

public class Animal
{
    public int IdAnimal { get; set; }
    
    [Required (ErrorMessage = "É obrigatória a identificação...") ]
    public string Identificacao { get; set; }
    
    public string Raca { get; set; }
    
    public DateOnly DtNascimento { get; set; }
    
    public string Status { get; set; }
    
    public ICollection<AnimalProducao> Producoes { get; set; }
}