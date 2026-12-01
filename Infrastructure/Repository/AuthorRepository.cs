using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class AuthorRepository(Database database):IAuthorRepository
{
    private Database data = database;

    public async Task<bool> AddAuthor(Authors author)
    {
        data.Authors.Add(author);
        var res = await data.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteAuthor(int id)
    {
        var author = await data.Authors.FirstOrDefaultAsync(x=>x.Id==id);
        if (author != null)
        {
            data.Authors.Remove(author);
        }
        var res = await data.SaveChangesAsync();
        return res>0;
    }

    public async Task<Authors> GetAuthor(int id)
    {
        var res = await data.Authors.Include(x=>x.Books).FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }
        return res;
    }

    public async Task<(List<Authors> authors, int TotalCount)> GetAuthors(AuthorFilter filter)
    {
        IQueryable<Authors> author=data.Authors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            author=author.Where(x=>x.Fullname.ToLower().Contains(filter.Fullname.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Country))
        {
            author=author.Where(x=>x.Country.ToLower().Contains(filter.Country.ToLower()));
        }

        if (filter.Birthyear.HasValue)
        {
            author = author.Where(x=>x.Birthyear==filter.Birthyear);
        }

        var totalRecords = await author.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Authors>(), totalRecords);
        }

        var pageAuthors = await author
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageAuthors, totalRecords);
    }

    public async Task<int> GetAuthorsAmount()
    {
        return await data.Authors.CountAsync();
    }

    public async Task<int> GetMaxPublishedYearByAuthor(int authorId)
    {
        return await data.Books.Where(x=>x.AuthorId==authorId).MaxAsync(x=>x.Publishedyear);
    }

    public async Task<int> GetMinPublishedYearByAuthor(int authorId)
    {
        return await data.Books.Where(x=>x.AuthorId==authorId).MinAsync(x=>x.Publishedyear);
    }

    public async Task<bool> UpdateAuthor(int id, Authors author)
    {
        var aut = await data.Authors.FirstOrDefaultAsync(x=>x.Id==id);
        if (aut != null)
        {
            aut.Fullname=author.Fullname;
            aut.Country=author.Country;
            aut.Birthyear=author.Birthyear;
        }

        var res = await data.SaveChangesAsync();
        return res>0;
    }

}
