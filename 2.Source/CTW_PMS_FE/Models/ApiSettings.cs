namespace CTW_PMS_FE.Models
{
    public class ApiSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; } = 30;
        public bool EnableRetry { get; set; } = true;
        public int MaxRetries { get; set; } = 3;
        public int PageSize { get; set; } = 3;
    }
} 