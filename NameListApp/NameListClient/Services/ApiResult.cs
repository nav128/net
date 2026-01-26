namespace NameListClient.Services
{
    public class ApiResult<T>
    {
        public T? Data { get; set; }
        public bool Success { get; set; }
        public string? Error { get; set; }
    }
}
