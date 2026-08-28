using CTW_PMS_FE.Models.Team;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class TeamValidator : AbstractValidator<TeamModel>
{
    public TeamValidator()
    {
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Nhà máy là bắt buộc.");
        RuleFor(x => x.Code).NotEmpty().WithMessage("Mã kíp là bắt buộc.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên kíp là bắt buộc.");
        RuleFor(x => x.LeaderUserId)
            .Must((team, leaderId) => string.IsNullOrWhiteSpace(leaderId)
                || team.Members.Any(x => x.UserId == leaderId))
            .WithMessage("Trưởng ca mặc định phải thuộc danh sách thành viên.");
    }
}
