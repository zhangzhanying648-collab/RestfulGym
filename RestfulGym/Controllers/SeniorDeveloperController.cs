using Microsoft.AspNetCore.Mvc;
using RestfulGym.Application;

namespace RestfulGym.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeniorDeveloperController : ControllerBase
{
    private readonly CreateDeveloperUseCase _useCase;

    public SeniorDeveloperController(CreateDeveloperUseCase useCase)
    {
        _useCase = useCase;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDevRequest request)
    {
        try
        {
            // Controller 极度轻量，不包含任何业务逻辑，只负责转发给 UseCase
            var result = await _useCase.ExecuteAsync(request.Name, request.Language);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public record CreateDevRequest(string Name, string Language);