using Application.UseCases.Products;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateCommand command, [FromServices] CreateCommandHandler handler)
    {
        var id = await handler.Handle(command);
        return CreatedAtAction(nameof(Create), new { id }, id);
    }
}