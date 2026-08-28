using CTW_PMS_FE.Models.Shift;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class ShiftValidator : AbstractValidator<ShiftModel>
{
    public ShiftValidator()
    {
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Nhà máy là bắt buộc.");
        RuleFor(x => x.Code).NotEmpty().WithMessage("Mã ca là bắt buộc.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên ca là bắt buộc.");
    }
}
