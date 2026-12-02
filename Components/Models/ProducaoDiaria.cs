using System.ComponentModel.DataAnnotations;

namespace trabalho_producao_leite.Components.Models;

public class ProducaoDiaria
{
   public int  IdProducao { get; set; }
   
   [Required (ErrorMessage = "É obrigatória a descrição...")]
   public string Descricao  { get; set; } = string.Empty;
   
   public DateTime DtProducao { get; set; }

   public ICollection<AnimalProducao> Producoes { get; set; } = 
      new List<AnimalProducao>();
}