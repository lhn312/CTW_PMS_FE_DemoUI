using FluentValidation;
using CTW_PMS_FE.Models.Common;

namespace CTW_PMS_FE.Validators
{
    public class MenuValidator : AbstractValidator<MenuModel>
    {
        public MenuValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên Menu không được rỗng")
                .MaximumLength(50).WithMessage("Tên Menu không được vượt 50 kí tự");
            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Tên Menu không được rỗng")
                .MaximumLength(50).WithMessage("Tên hiển thị không được vượt 50 kí tự");
            RuleFor(x => x.Icon)
                .NotEmpty().WithMessage("Icon không được rỗng")
                .MaximumLength(50).WithMessage("icon không được vượt 50 kí tự");
            

            RuleFor(x => x.Index)
                .GreaterThanOrEqualTo(0).WithMessage("Thứ tự phải là số không âm")
                .LessThan(10000).WithMessage("Thứ tự không được vượt quá 9999");
        }
    }
} 