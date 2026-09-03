using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemaVendaVeiculos.Data;
using SistemaVendaVeiculos.Models;

namespace SistemaVendaVeiculos.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalVeiculos = _context.Veiculos.Count();
        ViewBag.TotalClientes = _context.Clientes.Count();
        ViewBag.TotalMarcas = _context.Marcas.Count();
        ViewBag.TotalVendas = _context.Vendas.Count();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
