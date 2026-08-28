using CTW_PMS_FE.Models.PlantCluster;
using FluentValidation;

namespace CTW_PMS_FE.Validators;

public class PlantClusterValidator : AbstractValidator<PlantClusterModel>
{
    public PlantClusterValidator()
    {
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Nhà máy là bắt buộc.");
        RuleFor(x => x.Code).NotEmpty().WithMessage("Mã cụm là bắt buộc.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên cụm là bắt buộc.");
    }
}
