using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using {{Namespace}}.Application.Interfaces;
using {{Namespace}}.Application.DTOs.Requests;
using {{Namespace}}.Application.DTOs.Responses;

namespace {{Namespace}}.Api.Controllers;

/// <summary>
/// Controller quản lý {{EntityName}}
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class {{EntityName}}Controller : ControllerBase
{
    private readonly I{{EntityName}}Service _service;
    private readonly ILogger<{{EntityName}}Controller> _logger;

    public {{EntityName}}Controller(
        I{{EntityName}}Service service,
        ILogger<{{EntityName}}Controller> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Lấy danh sách {{EntityName}} có phân trang
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<{{EntityName}}Response>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Lấy danh sách {{EntityName}}, trang {Page}, kích thước {PageSize}", page, pageSize);
        var result = await _service.GetAllAsync(page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lấy {{EntityName}} theo ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof({{EntityName}}Response), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Lấy {{EntityName}} theo ID: {Id}", id);
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Tạo mới {{EntityName}}
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof({{EntityName}}Response), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] Create{{EntityName}}Request request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Tạo mới {{EntityName}}");
        var result = await _service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Cập nhật {{EntityName}}
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof({{EntityName}}Response), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] Update{{EntityName}}Request request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cập nhật {{EntityName}} ID: {Id}", id);
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Xóa {{EntityName}}
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Xóa {{EntityName}} ID: {Id}", id);
        await _service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
