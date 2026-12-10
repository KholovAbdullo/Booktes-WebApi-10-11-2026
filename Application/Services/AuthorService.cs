using System.Net;
using System.Text.Json;
using Application.DTOs;
using Application.DTOs.Authors;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class AuthorService(IAuthorRepository authorRepository, IMemoryCache cache):IAuthorService
{
    private IAuthorRepository authors = authorRepository;
    private IMemoryCache _cache = cache;

    public async Task<ApiResponse<bool>> AddAuthor(CreateAuthorDto authorDto)
    {
        var author = new Authors()
        {
            Fullname=authorDto.Fullname,
            Country=authorDto.Country,
            Birthyear=authorDto.Birthyear
        };

        var res = await authors.AddAuthor(author);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Added!", res);
    }

    public async Task<ApiResponse<bool>> DeleteAuthor(int id)
    {
        var res = await authors.DeleteAuthor(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Delete!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Delete!", res);
    }

    public async Task<ApiResponse<AuthorDto>> GetAuthor(int id)
    {
        var res = await authors.GetAuthor(id);

        if (res == null)
        {
            return new ApiResponse<AuthorDto>(HttpStatusCode.NotFound, "Author not faund!", null!);
        }
        var author = new AuthorDto()
        {
            Id=res.Id,
            Fullname=res.Fullname,
            Country=res.Country,
            Birthyear=res.Birthyear
        };

        return new ApiResponse<AuthorDto>(HttpStatusCode.OK, "Author!", author);
    }

    public async Task<PagedResponse<List<AuthorDto>>> GetAuthors(AuthorFilter? filter)
    {
        filter ??= new AuthorFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        string cacheKey = $"authors_{JsonSerializer.Serialize(filter)}";

        if (_cache.TryGetValue(cacheKey, out PagedResponse<List<AuthorDto>>? cached))
        {
            return cached!;
        }

        var (authorss, totalRecords) = await authors.GetAuthors(filter);
        var author = authorss.Select(a => new AuthorDto
        {
            Id = a.Id,
            Fullname = a.Fullname,
            Country = a.Country,
            Birthyear = a.Birthyear
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        var response = new PagedResponse<List<AuthorDto>>(HttpStatusCode.OK,"List Authors!",author,totalRecords,filter.Page,filter.PageSize,totalPages);
        _cache.Set(cacheKey, response, TimeSpan.FromMinutes(30));
        return response;
    }

    public async Task<ApiResponse<AuthorStatisticDto>> GetAuthorStatistic(int authorId)
    {
        var re = await authors.GetAuthor(authorId);
        if (re == null)
        {
            return new ApiResponse<AuthorStatisticDto>(HttpStatusCode.NotFound, "Author not found!",null!);
        }
        var res = new AuthorStatisticDto();
        res.AuthorsAmount=await authors.GetAuthorsAmount();
        res.MaxPublishedYear=await authors.GetMaxPublishedYearByAuthor(authorId);
        res.MinPublishedYear=await authors.GetMinPublishedYearByAuthor(authorId);
        return new ApiResponse<AuthorStatisticDto>(HttpStatusCode.OK, "Authro statistic!", res);
    }

    public async Task<ApiResponse<bool>> UpdateAuthor(int id,UpdateAuthorDto authorDto)
    {
        var author = new Authors()
        {
            Fullname=authorDto.Fullname,
            Country=authorDto.Country,
            Birthyear=authorDto.Birthyear
        };

        var res = await authors.UpdateAuthor(id,author);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Update!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Update!", res);
    }
}
