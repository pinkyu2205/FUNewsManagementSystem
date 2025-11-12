namespace ManagementSystem.repository.Models
{
    public class ResponseModel<T>
    {
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; } = 200;
        public T Data { get; set; }
    }
}