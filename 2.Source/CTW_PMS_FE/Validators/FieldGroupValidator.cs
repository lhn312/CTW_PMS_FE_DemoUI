using CTW_PMS_FE.Models.FieldGroup;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class FieldGroupValidator : AbstractValidator<FieldGroupModel>
{
    public FieldGroupValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã nhóm không được để trống.")
            .MaximumLength(50).WithMessage("Mã nhóm không được vượt quá 50 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên nhóm không được để trống.")
            .MaximumLength(150).WithMessage("Tên nhóm không được vượt quá 150 ký tự.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Thứ tự hiển thị phải là số không âm.")
            .LessThanOrEqualTo(9999).WithMessage("Thứ tự hiển thị không được vượt quá 9999.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Mô tả không được vượt quá 500 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}