using CMM.Domain.Models.Requests;
using CMM.Domain.Models.Responses;
using CMM.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContentMetadataManager.Api.Controllers;


/// </summary>
[ApiController]
[Route("api/content-items")]
public class ContentItemsController : ControllerBase
{
    private readonly IContentItemService contentItemService;

    public ContentItemsController(IContentItemService contentItemService)
    {
        this.contentItemService = contentItemService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ContentItemResponse>>> GetAll([FromQuery] string? language, [FromQuery] string? status)
    {
        var result = await contentItemService.GetAllAsync(language, status);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ContentItemResponse>> GetById(Guid id)
    {
        var result = await contentItemService.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ContentItemResponse>> Create([FromBody] CreateContentItemRequest request)
    {
        var result = await contentItemService.CreateAsync(request);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ContentItemResponse>> Update(Guid id, [FromBody] UpdateContentItemRequest request)
    {
        var updated = await contentItemService.UpdateAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await contentItemService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
