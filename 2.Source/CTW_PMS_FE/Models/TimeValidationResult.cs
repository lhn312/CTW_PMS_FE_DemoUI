namespace CTW_PMS_FE.Models;

public class TimeValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }

    private TimeValidationResult(bool isValid, string? errorMessage = null)
    {
        IsValid = isValid;
        ErrorMessage = errorMessage;
    }

    public static TimeValidationResult Success()
    {
        return new TimeValidationResult(true);
    }

    public static TimeValidationResult Fail(string errorMessage)
    {
        return new TimeValidationResult(false, errorMessage);
    }
}

