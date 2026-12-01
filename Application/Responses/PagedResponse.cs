using System.Net;

namespace Application.Responses;

public class PagedResponse<T> : ApiResponse<T>
{
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }

    public PagedResponse(HttpStatusCode statusCode, string message, T data)
        : base(statusCode, message, data)
    {
    }
    public PagedResponse(HttpStatusCode statusCode, string message, T data,
        int totalcount, int page, int pagesize, int totalpages)
        : base(statusCode, message, data)
    {
        TotalCount = totalcount;
        Page = page;
        PageSize = pagesize;
        TotalPages = totalpages;
    }
}