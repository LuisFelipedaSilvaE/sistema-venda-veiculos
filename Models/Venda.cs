
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVendaVeiculos.Models;

[Table("venda")]
public class Venda
{
  [Key]
  [Display(Name = "Id: ")]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int id { get; set; }

  [Display(Name = "Cliente: ")]
  public int clienteid { get; set; }

  [Display(Name = "Cliente")]
  [ForeignKey("clienteid")]
  public virtual Cliente Cliente { get; set; }

  [Display(Name = "Veículo: ")]
  public int veiculoid { get; set; }

  [Display(Name = "Veiculo")]
  [ForeignKey("veiculoid")]
  public virtual Veiculo Veiculo { get; set; }

  [Display(Name = "Data de Venda: ")]
  [Required(ErrorMessage = "Data de Venda é obrigatório")]
  public DateTime dataVenda { get; set; }

  [Display(Name = "Valor de Venda: ")]
  [Required(ErrorMessage = "Valor de Venda é obrigatório")]
  public float valorVenda { get; set; }

  [Display(Name = "Valor de Comissão: ")]
  [Required(ErrorMessage = "Valor de Comissão é obrigatório")]
  public float valorComissao { get; set; }

  [Display(Name = "Vendedor: ")]
  [Required(ErrorMessage = "Vendedor é obrigatório")]
  public string vendedor { get; set; }
}