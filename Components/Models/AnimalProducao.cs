namespace trabalho_producao_leite.Components.Models;

public class AnimalProducao
{
    public int IdAnimal { get; set; }
    public Animal Animal { get; set; } = null!;
    public int IdProducao { get; set; }
    public ProducaoDiaria Producao { get; set; } = null!;
    public decimal Quantidade { get; set; }
}