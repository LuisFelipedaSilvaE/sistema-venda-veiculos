
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVendaVeiculos.Models;

[Table("cliente")]
public class Cliente
{
  [Key]
  [Display(Name = "Id: ")]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int id { get; set; }

  [Display(Name = "Nome: ")]
  [Required(ErrorMessage = "Nome é obrigatório")]
  public string nome { get; set; }


  [Display(Name = "Tipo de Pessoa: ")]
  [Required(ErrorMessage = "Tipo de Pessoa é obrigatório")]
  public string tipoPessoa { get; set; }

  [Display(Name = "Idade: ")]
  [Required(ErrorMessage = "Idade é obrigatório")]
  [Range(18, 120, ErrorMessage = "Idade deve ser > 18 e < 120")]
  public int idade { get; set; }
}