namespace App01.CrossCutting.Domain;

public class BaseQuery
{
    public int PageSize { get; set; }
    public int PageNumber { get; set; }
    public string? SearchTerm { get; set; } = null;
    public string? SortColumn { get; set; } = null;
    public string? SortDirection { get; set; } = null;
}