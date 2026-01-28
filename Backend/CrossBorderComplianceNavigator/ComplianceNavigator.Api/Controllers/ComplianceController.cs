using ComplianceNavigator.Api.Data;
using ComplianceNavigator.Api.Models;
using ComplianceNavigator.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComplianceNavigator.Api.Controllers
{
    [ApiController]
    [Route("api/compliance")]
    public class ComplianceController : ControllerBase
    {
        private readonly ComplianceService _service;
        private readonly ComplianceDbContext _context;

        public ComplianceController(
            ComplianceService service,
            ComplianceDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpPost("action")]
        public IActionResult CreateAction([FromBody] BusinessAction action)
        {
            var result = _service.CheckCompliance(action);

            if (!result.IsCompliant)
            {
                return BadRequest(new
                {
                    message = result.Message,
                    rule = result.Rule
                });
            }

            _context.BusinessActions.Add(action);
            _context.SaveChanges();

            return Ok(new
            {
                message = "✅ Action compliant & saved successfully"
            });
        }
    }
}
