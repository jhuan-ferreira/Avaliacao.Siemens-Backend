using Avaliacao.Siemens.API.Dtos.Genres;
using Avaliacao.Siemens.API.Services.Interfaces;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Avaliacao.Siemens.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/genres")]
public class GenresController : ApiBaseController
{
    private readonly IGenreService _genreService;

    public GenresController(IGenreService genreService)
    {
        _genreService = genreService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GenreViewModel>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<GenreViewModel>>>> GetAll()
    {
        var genres = await _genreService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<GenreViewModel>>.Ok(genres));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<GenreViewModel>>> GetById(Guid id)
    {
        var genre = await _genreService.GetByIdAsync(id);
        if (genre is null)
        {
            return NotFound(ApiResponse<GenreViewModel>.Fail("Gênero não encontrado."));
        }

        return Ok(ApiResponse<GenreViewModel>.Ok(genre));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<GenreViewModel>>> Create([FromBody] GenreCreateDto dto)
    {
        var result = await _genreService.CreateAsync(dto);
        if (!result.Success)
        {
            return FromServiceResult(result);
        }

        var version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0";
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id, version },
            ApiResponse<GenreViewModel>.Created(result.Data, "Gênero criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<GenreViewModel>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<GenreViewModel>>> Update(Guid id, [FromBody] GenreUpdateDto dto)
    {
        var result = await _genreService.UpdateAsync(id, dto);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
    {
        var result = await _genreService.DeleteAsync(id);
        if (!result.Success)
        {
            return FromServiceResult(result);
        }

        return NoContent();
    }
}
