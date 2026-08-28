using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using FluentValidation.Results;

namespace CTW_PMS_FE.Services
{
    public class ValidationService(IServiceProvider serviceProvider) : IValidationService
    {
        public async Task<ValidationResult> ValidateAsync<T>(T model)
        {
            if (serviceProvider.GetService(typeof(IValidator<T>)) is not IValidator<T> validator) return new ValidationResult();
            return await validator.ValidateAsync(model);
        }

        public bool HasError<T>(ValidationResult? result, string propertyName)
        {
            if (result == null) return false;
            return result.Errors.Any(e => e.PropertyName == propertyName);
        }

        public string GetErrorMessage<T>(ValidationResult? result, string propertyName)
        {
            if (result == null) return string.Empty;
            return result.Errors.FirstOrDefault(e => e.PropertyName == propertyName)?.ErrorMessage ?? string.Empty;
        }

        public List<string> GetErrorMessages<T>(ValidationResult? result, string propertyName)
        {
            if (result == null) return new List<string>();
            return result.Errors
                .Where(e => e.PropertyName == propertyName)
                .Select(e => e.ErrorMessage)
                .ToList();
        }

        public string GetValidationCssClass(ValidationResult? result, string propertyName, string defaultClass, string validClass = "valid", string invalidClass = "is-invalid")
        {
            if (result == null) return defaultClass;
            return result.Errors.Any(e => e.PropertyName == propertyName) ? $"{defaultClass} {invalidClass}" : $"{defaultClass} {validClass}";
        }
    }
}
