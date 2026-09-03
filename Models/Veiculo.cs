
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVendaVeiculos.Models;

[Table("veiculo")]
public class Veiculo
{
  [Key]
  [Display(Name = "Id: ")]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int id { get; set; }

  [Display(Name = "Modelo: ")]
  [Required(ErrorMessage = "Modelo é obrigatório")]
  public string modelo { get; set; }

  [Display(Name = "Marca: ")]
  public int marcaid { get; set; }

  [Display(Name = "Marca")]
  [ForeignKey("marcaid")]
  public virtual Marca Marca { get; set; }

  [Display(Name = "Área: ")]
  [Required(ErrorMessage = "Área é obrigatório")]
  public string area { get; set; }

  [Display(Name = "Ano: ")]
  [Required(ErrorMessage = "Ano é obrigatório")]
  public int ano { get; set; }

  [Display(Name = "Cor: ")]
  [Required(ErrorMessage = "Cor é obrigatório")]
  public string cor { get; set; }

  [Display(Name = "Valor: ")]
  [Required(ErrorMessage = "Valor é obrigatório")]
  [DisplayFormat(DataFormatString = "{0:N2}")]
  public float valor { get; set; }

  [Display(Name = "Situação: ")]
  [Required(ErrorMessage = "Situação é obrigatório")]
  public bool statusVendido { get; set; }

}