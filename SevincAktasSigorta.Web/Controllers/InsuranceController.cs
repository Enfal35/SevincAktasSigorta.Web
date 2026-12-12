using Microsoft.AspNetCore.Mvc;
using SevincAktasSigorta.Web.Services;

namespace SevincAktasSigorta.Web.Controllers;

public class InsuranceController : Controller
{
    private readonly IInsuranceProductService _productService;

    public InsuranceController(
        IInsuranceProductService productService)
    {
        _productService = productService;
    }

    public IActionResult Index()
    {
        var products = _productService.GetAll();

        return View(products);
    }

    [HttpGet("Insurance/Details/{slug}")]
    public IActionResult Details(string slug)
    {
        var product = _productService.GetBySlug(slug);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}