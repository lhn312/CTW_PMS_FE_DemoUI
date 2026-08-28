namespace CTW_PMS_FE.Helper
{
    public static class ValidationHelper
    {
        public static string GetInvalidClass(bool hasError, bool isTouched = true)
        {
            return (hasError && isTouched) ? "invalid" : string.Empty;
        }

        // Phương thức hỗ trợ cho FluentValidation
        public static string GetInvalidClass(FluentValidation.Results.ValidationResult validationResult,
            string propertyName,
            bool isTouched = true)
        {
            bool hasError = validationResult?.Errors
                .Any(e => e.PropertyName == propertyName) ?? false;
            return GetInvalidClass(hasError, isTouched);
        }
    }
}
