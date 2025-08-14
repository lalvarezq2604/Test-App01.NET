namespace App01.CrossCutting.Domain;

public class BasePaginator<T>
{
    public int TotalPages { get; set; }
    public int TotalRecords { get; set; }
    public IEnumerable<T> Records { get; set; } = [];
}

public class BaseResponse<T>
{
    public T Data { get; set; } = default!;
    public string Message { get; set; } = string.Empty;
}

public class BaseTransaction
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; } = null;
}

public class BaseTransaction<T> : BaseTransaction
{
    public T Data { get; set; } = default!;
}

public class SQLResult
{
    public int Id { get; set; }
    public string? Message { get; set; }
    public bool IsSuccess { get; set; }
}
