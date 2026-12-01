
using Application.Responses;
using Application.DTOs.Genres;
using Domain.Filters;
namespace Application.Interfaces;

public interface IGenreService
{
    Task<ApiResponse<bool>> AddGenre(CreateGenreDto genreDto);
    Task<ApiResponse<bool>> UpdateGenre(int id,UpdateGenreDto genreDto);
    Task<ApiResponse<bool>> DeleteGenre(int id);
    Task<ApiResponse<GenreDto>> GetGenre(int id);
    Task<PagedResponse<List<GenreDto>>> GetGenres(GenreFilter? filter);
    Task<ApiResponse<GenreStatisticDto>> GetGenreStatistic(int genreId);
}
