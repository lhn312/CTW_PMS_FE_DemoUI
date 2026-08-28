namespace CTW_PMS_FE.Services
{
    public class LoadingService
    {
        private bool _isLoading;
        private string _message;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnLoadingStateChanged?.Invoke(this, value);
                }
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                if (_message != value)
                {
                    _message = value;
                    OnMessageChanged?.Invoke(this, value);
                }
            }
        }

        public event EventHandler<bool> OnLoadingStateChanged;
        public event EventHandler<string> OnMessageChanged;

        public void Show(string message = "Loading...")
        {
            Message = message;
            IsLoading = true;
        }

        public void Hide()
        {
            IsLoading = false;
            Message = string.Empty;
        }
    }
} 