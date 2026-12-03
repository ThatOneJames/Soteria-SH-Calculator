using Microsoft.AspNetCore.Mvc;
using SoteriaSecondHandCalculator.Api.Models;
using SoteriaSecondHandCalculator.Api.Services;

namespace SoteriaSecondHandCalculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PremiumController : ControllerBase
{
    private readonly IPremiumCalculationService _calculationService;

    public PremiumController(IPremiumCalculationService calculationService)
    {
        _calculationService = calculationService;
    }

    [HttpPost("calculate")]
    public ActionResult<PremiumResponse> Calculate([FromBody] PremiumRequest request)
    {
        try
        {
            var result = _calculationService.Calculate(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
