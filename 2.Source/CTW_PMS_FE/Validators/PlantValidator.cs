using CTW_PMS_FE.Models.Plant;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class PlantValidator : AbstractValidator<PlantModel>
{
    public PlantValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã nhà máy không được để trống.")
            .MaximumLength(50).WithMessage("Mã nhà máy không được vượt quá 50 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên nhà máy không được để trống.")
            .MaximumLength(150).WithMessage("Tên nhà máy không được vượt quá 150 ký tự.");

        RuleFor(x => x.Address)
            .MaximumLength(300).WithMessage("Địa chỉ không được vượt quá 300 ký tự.")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));
    }
}