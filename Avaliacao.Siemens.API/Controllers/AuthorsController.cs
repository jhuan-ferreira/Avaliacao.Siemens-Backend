using Avaliacao.Siemens.API.Dtos.Authors;
using Avaliacao.Siemens.API.Services.Interfaces;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Avaliacao.Siemens.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/authors")]
public class AuthorsController : ApiBaseController
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AuthorViewModel>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<AuthorViewModel>>>> GetAll()
    {
        var authors = await _authorService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<AuthorViewModel>>.Ok(authors));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AuthorViewModel>>> GetById(Guid id)
    {
        var author = await _authorService.GetByIdAsync(id);
        if (author is null)
        {
            return NotFound(ApiResponse<AuthorViewModel>.Fail("Autor não encontrado."));
        }

        return Ok(ApiResponse<AuthorViewModel>.Ok(author));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<AuthorViewModel>>> Create([FromBody] AuthorCreateDto dto)
    {
        var result = await _authorService.CreateAsync(dto);
        if (!result.Success)
        {
            return FromServiceResult(result);
        }

        var version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0";
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id, version },
            ApiResponse<AuthorViewModel>.Created(result.Data, "Autor criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<AuthorViewModel>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<AuthorViewModel>>> Update(Guid id, [FromBody] AuthorUpdateDto dto)
    {
        var result = await _authorService.UpdateAsync(id, dto);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
    {
        var result = await _authorService.DeleteAsync(id);
        if (!result.Success)
        {
            return FromServiceResult(result);
        }

        return NoContent();
    }
}
