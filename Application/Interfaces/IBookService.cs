using Application.DTOs.Books;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IBookService
{
    Task<ApiResponse<bool>> AddBook(CreateBookDto bookDto);
    Task<ApiResponse<bool>> UpdateBook(int id,UpdateBookDto bookDto);
    Task<ApiResponse<bool>> DeleteBook(int id);
    Task<ApiResponse<BookDto>> GetBook(int id);
    Task<PagedResponse<List<BookDto>>> GetBooks(BookFilter? filter);
    Task<ApiResponse<BookStatisticDto>> GetBookStatistic(int year);
}
