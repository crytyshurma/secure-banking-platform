using BankingApp.Api.Dtos;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = "Customer")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationService _applicationService;

    public ProductsController(ApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    // GET /api/products
    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetProducts()
    {
        return Ok(await _applicationService.GetProductsAsync());
    }
}
