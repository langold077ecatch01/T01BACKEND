// src/T01Api.Api/Controllers/T01Controller.cs
using Microsoft.AspNetCore.Mvc;
using T01Api.Application.Services;

namespace T01Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class T01Controller : ControllerBase
{
    private readonly T01Service _service;

    public T01Controller(T01Service service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateT01Request request)
    {
        var entity = await _service.CreateAsync(request.Name);
        return CreatedAtAction(nameof(Create), new { id = entity.Id }, entity);
    }
}

public class CreateT01Request
{
    public string Name { get; set; } = null!;
}
