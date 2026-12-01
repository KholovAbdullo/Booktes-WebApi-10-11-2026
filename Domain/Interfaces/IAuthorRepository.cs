using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Task<bool> AddAuthor(Authors author);
    Task<bool> UpdateAuthor(int id,Authors author);
    Task<bool> DeleteAuthor(int id);
    Task<Authors> GetAuthor(int id);
    Task<(List<Authors> authors, int TotalCount)> GetAuthors(AuthorFilter filter);
    Task<int> GetAuthorsAmount();
    Task<int> GetMinPublishedYearByAuthor(int authorId);
    Task<int> GetMaxPublishedYearByAuthor(int authorId);
}
