using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class FieldValidator : AbstractValidator<FieldModel>
{
    public FieldValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã chỉ số không được để trống.")
            .MaximumLength(50).WithMessage("Mã chỉ số không được vượt quá 50 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên chỉ số không được để trống.")
            .MaximumLength(150).WithMessage("Tên chỉ số không được vượt quá 150 ký tự.");

        RuleFor(x => x.FieldGroupId)
            .GreaterThan(0).WithMessage("Nhóm chỉ số không hợp lệ.")
            .When(x => x.FieldGroupId.HasValue);

        RuleFor(x => x.DataType)
            .IsInEnum().WithMessage("Kiểu dữ liệu là bắt buộc.");

        RuleFor(x => x.FieldScope)
            .IsInEnum().WithMessage("Loại chỉ số là bắt buộc.");

        RuleFor(x => x.Unit)
            .MaximumLength(30).WithMessage("Đơn vị tính không được vượt quá 30 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Unit));

        RuleFor(x => x.DecimalPlaces)
            .GreaterThanOrEqualTo(0).WithMessage("Số chữ số thập phân phải >= 0.")
            .LessThanOrEqualTo(10).WithMessage("Số chữ số thập phân phải <= 10.")
            .Must((model, value) => model.DataType != FieldDataType.Number || value <= 10)
            .WithMessage("Số chữ số thập phân phải hợp lệ với kiểu dữ liệu số.")
            .When(x => x.DataType == FieldDataType.Number, ApplyConditionTo.CurrentValidator);
    }
}
