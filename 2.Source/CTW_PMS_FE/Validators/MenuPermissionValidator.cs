using FluentValidation;
using CTW_PMS_FE.Models.Common;

namespace CTW_PMS_FE.Validators
{
    public class MenuPermissionValidator : AbstractValidator<MenuPermissionModel>
    {
        public MenuPermissionValidator()
        {
            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Tên vai trò không được rỗng.");
        }
    }
}
