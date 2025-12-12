using Avaliacao.Siemens.API.Dtos.Books;
using Avaliacao.Siemens.API.Services.Interfaces;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Avaliacao.Siemens.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/books")]
public class BooksController : ApiBaseController
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BookViewModel>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<BookViewModel>>>> GetAll()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<BookViewModel>>.Ok(books));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BookViewModel>>> GetById(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound(ApiResponse<BookViewModel>.Fail("Livro não encontrado."));
        }

        return Ok(ApiResponse<BookViewModel>.Ok(book));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<BookViewModel>>> Create([FromBody] BookCreateDto dto)
    {
        var result = await _bookService.CreateAsync(dto);
        if (!result.Success)
        {
            return FromServiceResult(result);
        }

        var version = HttpContext.GetRequestedApiVersion()?.ToString() ?? "1.0";
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id, version },
            ApiResponse<BookViewModel>.Created(result.Data, "Livro criado com sucesso."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<BookViewModel>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BookViewModel>>> Update(Guid id, [FromBody] BookUpdateDto dto)
    {
        var result = await _bookService.UpdateAsync(id, dto);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
    {
        var result = await _bookService.DeleteAsync(id);
        if (!result.Success)
        {
            return FromServiceResult(result);
        }

        return NoContent();
    }
}
