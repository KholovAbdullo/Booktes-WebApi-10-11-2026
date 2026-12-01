using Application.DTOs;
using Application.DTOs.Authors;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AuthorController(IAuthorService authorService) : ControllerBase
{
    private IAuthorService service = authorService;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddAuthor(CreateAuthorDto authorDto)
    {
        return await service.AddAuthor(authorDto);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateAuthor(int id,UpdateAuthorDto authorDto)
    {
        return await service.UpdateAuthor(id,authorDto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteAuthor(int id)
    {
        return await service.DeleteAuthor(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<AuthorDto>> GetAuthor(int id)
    {
        return await service.GetAuthor(id);
    }

    [HttpGet]
    public async Task<PagedResponse<List<AuthorDto>>> GetAuthors([FromQuery]AuthorFilter filter)
    {
        return await service.GetAuthors(filter);
    }

    [HttpGet("statistic/{authorId}")]
    public async Task<ApiResponse<AuthorStatisticDto>> GetAuthorStatistic(int authorId)
    {
        return await service.GetAuthorStatistic(authorId);
    }
}
