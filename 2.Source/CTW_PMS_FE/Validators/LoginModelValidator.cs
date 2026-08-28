using CTW_PMS_FE.Models.Auth;
using FluentValidation;

namespace CTW_PMS_FE.Validators
{
    public class LoginModelValidator : AbstractValidator<LoginModel>
    {
        public LoginModelValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Tên tài khoảng không được rỗng")
                .MinimumLength(3).WithMessage("Tên tài khoản chứa ít nhất 3 kí tự")
                .MaximumLength(20).WithMessage("Tên tài khoản không vượt quá 20 kí tự");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Mật khẩu không được rỗng")
                .MinimumLength(6).WithMessage("Mật khẩu chứa ít nhất 6 kí tự")
                .MaximumLength(30).WithMessage("Mật khẩu không vượt quá 30 kí tự");
        }
    }
} 