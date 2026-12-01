using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IBookRepository
{
    Task<bool> AddBook(Books book);
    Task<bool> UpdateBook(int id,Books book);
    Task<bool> DeleteBook(int id);
    Task<Books> GetBook(int id);
    Task<(List<Books> books, int TotalCount)> GetBooks(BookFilter filter);
    Task<int> GetBookAmount();
    Task<int> GetAmountByPublishedYear(int year);
}
