using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class GenreRepository(Database database):IGenreRepository
{
    private Database data = database;

    public async Task<bool> AddGenre(Genres genre)
    {
        data.Genres.Add(genre);
        var res = await data.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteGenre(int id)
    {
        var res = await data.Genres.FirstOrDefaultAsync(x=>x.Id==id);
        if (res != null)
        {
            data.Genres.Remove(res);
        }

        var re = await data.SaveChangesAsync();
        return re>0;
    }

    public async Task<int> GetAmountByGenre(int genreId)
    {
        return await data.Books.CountAsync(x=>x.GenreId==genreId);
    }

    public async Task<Genres> GetGenre(int id)
    {
        var res = await data.Genres.Include(x=>x.Books).FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }

        return res;
    }

    public async Task<(List<Genres> genres, int TotalCount)> GetGenres(GenreFilter filter)
    {
        IQueryable<Genres> genre = data.Genres.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            genre=genre.Where(x=>x.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        var totalRecords = await genre.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Genres>(), totalRecords);
        }

        var pageBooks = await genre
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageBooks, totalRecords);
    }

    public async Task<int> GetGenresAmount()
    {
        return await data.Genres.CountAsync();
    }

    public async Task<int> GetMaxPublishedYearByGenre(int genreId)
    {
        return await data.Books.Where(x=>x.GenreId==genreId).MaxAsync(x=>x.Publishedyear);
    }

    public async Task<int> GetMinPublishedYearByGenre(int genreId)
    {
        return await data.Books.Where(x=>x.GenreId==genreId).MinAsync(x=>x.Publishedyear);
    }

    public async Task<bool> UpdateGenre(int id, Genres genre)
    {
        var gen = await data.Genres.FirstOrDefaultAsync(x=>x.Id==id);
        if (gen != null)
        {
            gen.Name=genre.Name;
        }

        var res = await data.SaveChangesAsync();
        return res>0;
    }

}
