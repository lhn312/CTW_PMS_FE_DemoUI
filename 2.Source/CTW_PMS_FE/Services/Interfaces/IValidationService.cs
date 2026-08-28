using FluentValidation.Results;

namespace CTW_PMS_FE.Services.Interfaces
{
    public interface IValidationService
    {
        Task<ValidationResult> ValidateAsync<T>(T model);
        bool HasError<T>(ValidationResult result, string propertyName);
        string GetErrorMessage<T>(ValidationResult result, string propertyName);
        List<string> GetErrorMessages<T>(ValidationResult result, string propertyName);
        string GetValidationCssClass(ValidationResult result, string propertyName, string defaultClass, string validClass = "", string invalidClass = "is-invalid");
    }
}
