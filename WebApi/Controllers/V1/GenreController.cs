using Application.DTOs.Genres;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class GenreController(IGenreService genreService) : ControllerBase
{
    private IGenreService service = genreService;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddGenre(CreateGenreDto genreDto)
    {
        return await service.AddGenre(genreDto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateGenre(int id,UpdateGenreDto genreDto)
    {
        return await service.UpdateGenre(id,genreDto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteGenre(int id)
    {
        return await service.DeleteGenre(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GenreDto>> GetGenre(int id)
    {
        return await service.GetGenre(id);
    }

    [HttpGet]
    public async Task<PagedResponse<List<GenreDto>>> GetGenres([FromQuery]GenreFilter filter)
    {
        return await service.GetGenres(filter);
    }

    [HttpGet("statistic/{genreId}")]
    public async Task<ApiResponse<GenreStatisticDto>> GetGenreStatistic(int genreId)
    {
        return await service.GetGenreStatistic(genreId);
    }
}