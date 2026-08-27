
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVendaVeiculos.Models;

[Table("marca")]
public class Marca
{
  [Key]
  [Display(Name = "Id: ")]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int id { get; set; }

  [Display(Name = "Nome: ")]
  [Required(ErrorMessage = "Nome é obrigatório")]
  public string nome { get; set; }


  [Display(Name = "Sigla: ")]
  [Required(ErrorMessage = "Sigla é obrigatório")]
  public string sigla { get; set; }

}