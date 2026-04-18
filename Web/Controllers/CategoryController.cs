using Application.UseCases.Categories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetAll([FromServices] GetAllCategoriesQueryHandler handler)
    {
        var categories = await handler.Handle(new GetAllCategoriesQuery());
        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateCategoryCommand categoryCommand, [FromServices] CreateCategoryCommandHandler handler)
    {
        var id = await handler.Handle(categoryCommand);
        return CreatedAtAction(nameof(Create), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateCategoryCommand categoryCommand, [FromServices] UpdateCategoryCommandHandler handler)
    {
        categoryCommand = categoryCommand with { Id = id };
        await handler.Handle(categoryCommand);
        return NoContent();
    }
}