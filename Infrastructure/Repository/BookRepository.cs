using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class BookRepository(Database database):IBookRepository
{
    private Database data = database;

    public async Task<bool> AddBook(Books book)
    {
        data.Books.Add(book);
        var res = await data.SaveChangesAsync();
        return res>0;
    }

    public async Task<bool> DeleteBook(int id)
    {
        var book = await data.Books.FirstOrDefaultAsync(x=>x.Id==id);
        if (book !=null)
        {
            data.Books.Remove(book);
        }

        var res = await data.SaveChangesAsync();
        return res>0;
    }

    public async Task<int> GetAmountByPublishedYear(int year)
    {
        return await data.Books.CountAsync(x=>x.Publishedyear==year);
    }

    public async Task<Books> GetBook(int id)
    {
        var res = await data.Books.Include(x=>x.Author).Include(x=>x.Genre).FirstOrDefaultAsync(x=>x.Id==id);
        if (res == null)
        {
            return null!;
        }
        return res;
    }

    public async Task<int> GetBookAmount()
    {
        return await data.Books.CountAsync();
    }

    public async Task<(List<Books> books, int TotalCount)> GetBooks(BookFilter filter)
    {
        IQueryable<Books> book=data.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            book=book.Where(x=>x.Title.ToLower().Contains(filter.Title.ToLower()));
        }

        if (filter.Publishedyear.HasValue)
        {
            book=book.Where(x=>x.Publishedyear==filter.Publishedyear);
        }

        if (filter.Totalcopies.HasValue)
        {
            book=book.Where(x=>x.Totalcopies==filter.Totalcopies);
        }

        if (filter.AuthorId.HasValue)
        {
            book = book.Where(x=>x.AuthorId==filter.AuthorId);
        }

        if (filter.GenreId.HasValue)
        {
            book = book.Where(x=>x.GenreId==filter.GenreId);
        }

        var totalRecords = await book.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Books>(), totalRecords);
        }

        var pageBooks = await book
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageBooks, totalRecords);
    }

    public async Task<bool> UpdateBook(int id, Books book)
    {
        var bo = await data.Books.FirstOrDefaultAsync(x=>x.Id==id);
        if (bo != null)
        {
            bo.Title=book.Title;
            bo.Publishedyear=book.Publishedyear;
            bo.Totalcopies=book.Totalcopies;
            bo.AuthorId=book.AuthorId;
            bo.GenreId=book.GenreId;
        }

        var res = await data.SaveChangesAsync();
        return res>0;
    }

}
