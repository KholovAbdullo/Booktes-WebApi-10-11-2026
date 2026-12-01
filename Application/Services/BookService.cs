using System.Net;
using Application.DTOs.Books;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class BookService(IBookRepository bookRepository):IBookService
{
    private IBookRepository books = bookRepository;

    public async Task<ApiResponse<bool>> AddBook(CreateBookDto bookDto)
    {
        var book = new Books()
        {
            Title=bookDto.Title,
            Publishedyear=bookDto.Publishedyear,
            Totalcopies=bookDto.Totalcopies,
            AuthorId=bookDto.AuthorId,
            GenreId=bookDto.GenreId
        };

        var res = await books.AddBook(book);

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Added!", res);
    }

    public async Task<ApiResponse<bool>> DeleteBook(int id)
    {
        var res = await books.DeleteBook(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Delete!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Delete!", res);
    }

    public async Task<ApiResponse<BookDto>> GetBook(int id)
    {
        var book = await books.GetBook(id);

        if (book == null)
        {
            return new ApiResponse<BookDto>(HttpStatusCode.NotFound, "Book not faund!", null!);
        }
        var res = new BookDto()
        {
            Id=book.Id,
            Title=book.Title,
            Publishedyear=book.Publishedyear,
            Totalcopies=book.Totalcopies,
            AuthorId=book.AuthorId,
            GenreId=book.GenreId
        };
        return new ApiResponse<BookDto>(HttpStatusCode.OK, "Book!", res);
    }

    public async Task<PagedResponse<List<BookDto>>> GetBooks(BookFilter? filter)
    {
        filter ??= new BookFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);
        var (book, totalRecords) = await books.GetBooks(filter);
        var Book = book.Select(b=>new BookDto
        {
            Id=b.Id,
            Title=b.Title,
            Publishedyear=b.Publishedyear,
            Totalcopies=b.Totalcopies,
            AuthorId=b.AuthorId,
            GenreId=b.GenreId
        }).ToList();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<BookDto>>(HttpStatusCode.OK, "List Books!", Book,totalRecords,filter.Page,filter.PageSize,totalPages);
    }

    public async Task<ApiResponse<BookStatisticDto>> GetBookStatistic(int year)
    {
        var res = new BookStatisticDto();
        res.AmountBooks= await books.GetBookAmount();
        res.BooksByPublishedYear=await books.GetAmountByPublishedYear(year);
        return new ApiResponse<BookStatisticDto>(HttpStatusCode.OK, "Book Statistic!", res);
    }

    public async Task<ApiResponse<bool>> UpdateBook(int id,UpdateBookDto bookDto)
    {
        var book = new Books()
        {
            Title=bookDto.Title,
            Publishedyear=bookDto.Publishedyear,
            Totalcopies=bookDto.Totalcopies,
            AuthorId=bookDto.AuthorId,
            GenreId=bookDto.GenreId
        };
        var res = await books.UpdateBook(id,book);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Update!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Error Update!", res);    
    }
}
