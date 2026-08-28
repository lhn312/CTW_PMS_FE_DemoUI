using Newtonsoft.Json;

namespace CTW_PMS_FE.Models
{
    public class ApiResult<T>(bool isSucceeded, T? data, string? message = null)
    {
        [JsonConstructor]
        public ApiResult(bool isSucceeded, string? message = null) : this(isSucceeded, default, message) { }

        public bool IsSucceeded { get; set; } = isSucceeded;
        public string? Message { get; set; } = message;
        public T? Data { get; set; } = data;
    }
}
