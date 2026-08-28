using CTW_PMS_FE.Models.JartestTemplate;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class JartestTemplateValidator : AbstractValidator<JartestTemplateModel>
{
    public JartestTemplateValidator()
    {
        RuleFor(x => x.PlantId)
            .GreaterThan(0).WithMessage("Nhà máy là bắt buộc.");

        RuleFor(x => x.ClusterId)
            .GreaterThan(0).WithMessage("Cụm xử lý là bắt buộc.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã biểu mẫu không được để trống.")
            .MaximumLength(50).WithMessage("Mã biểu mẫu không được vượt quá 50 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên biểu mẫu không được để trống.")
            .MaximumLength(150).WithMessage("Tên biểu mẫu không được vượt quá 150 ký tự.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Thứ tự hiển thị phải là số không âm.")
            .LessThanOrEqualTo(9999).WithMessage("Thứ tự hiển thị không được vượt quá 9999.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Mô tả không được vượt quá 500 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}