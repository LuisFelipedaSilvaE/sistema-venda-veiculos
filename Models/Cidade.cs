
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVendaVeiculos.Models;

[Table("cidade")]
public class Cidade
{
  [Key]
  [Display(Name = "Id: ")]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int id { get; set; }

  [Display(Name = "Descrição: ")]
  [Required(ErrorMessage = "Descrição é obrigatório")]
  public string descricao { get; set; }


  [Display(Name = "Sigla: ")]
  [Required(ErrorMessage = "Sigla é obrigatório")]
  [Length(2, 2, ErrorMessage = "Sigla deve possuir apenas 2 letras")]
  public string sigla { get; set; }

}