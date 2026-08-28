using CTW_PMS_FE.Models.Jartest;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class JartestValidator : AbstractValidator<JartestModel>
{
    public JartestValidator()
    {
        RuleFor(x => x.JartestTemplateId)
            .GreaterThan(0).WithMessage("Biểu mẫu Jartest là bắt buộc.");

        RuleFor(x => x.ShiftId)
            .GreaterThan(0).WithMessage("Ca trực là bắt buộc.");

        RuleFor(x => x.LogDate)
            .NotEqual(default(DateOnly)).WithMessage("Ngày thực hiện là bắt buộc.");

        RuleFor(x => x.RecordTime)
            .Must((m, rt) => rt != default).WithMessage("Mốc giờ áp dụng là bắt buộc.");

        RuleFor(x => x.PerformedByName)
            .NotEmpty().WithMessage("Người thực hiện là bắt buộc.");

        RuleFor(x => x.GeneralNote)
            .MaximumLength(500).WithMessage("Ghi chú không được vượt quá 500 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.GeneralNote));
    }
}