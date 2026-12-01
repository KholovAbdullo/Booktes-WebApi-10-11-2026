namespace Domain.Filters;

public class AuthorFilter
{
    public string? Fullname { get; set; }
    public string? Country { get; set; }
    public int? Birthyear { get; set; }
    public int Page { get; set; }=1;
    public int PageSize { get; set; }=10;
}
