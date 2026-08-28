using CTW_PMS_FE.Models.Auth;
using FluentValidation;

namespace CTW_PMS_FE.Validators
{
    public class ChangePasswordModelValidator : AbstractValidator<ChangePasswordModel>
    {
        public ChangePasswordModelValidator()
        {
            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage("Mật khẩu cũ không được rỗng.")
                .MinimumLength(8).WithMessage("Mật khẩu cũ phải có ít nhất 8 ký tự.")
                .MaximumLength(30).WithMessage("Mật khẩu cũ không vượt quá 30 ký tự.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Mật khẩu mới không được rỗng.")
                .Length(8, 30).WithMessage("Mật khẩu mới phải có từ 8 đến 30 ký tự.")
                .Must((model, newPassword) => newPassword != model.OldPassword)
                .WithMessage("Mật khẩu mới không được trùng với mật khẩu cũ.")
                .Must(password => password.Any(c => !char.IsLetterOrDigit(c)))
                .WithMessage("Mật khẩu phải có ít nhất một ký tự đặc biệt.")
                .Must(password => password.Any(char.IsDigit))
                .WithMessage("Mật khẩu phải có ít nhất một chữ số (0-9).")
                .Must(password => password.Any(char.IsUpper))
                .WithMessage("Mật khẩu phải có ít nhất một chữ cái viết hoa (A-Z).")
                .Must(password => password.Any(char.IsLower))
                .WithMessage("Mật khẩu phải có ít nhất một chữ cái viết thường (a-z).");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Xác nhận mật khẩu mới không được rỗng.")
                .Equal(x => x.NewPassword).WithMessage("Xác nhận mật khẩu mới không khớp.")
                .Length(8, 30).WithMessage("Mật khẩu mới phải có từ 8 đến 30 ký tự.");
        }
    }
}
