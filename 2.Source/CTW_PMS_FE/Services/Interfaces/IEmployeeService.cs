using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Department;
using CTW_PMS_FE.Models.Employee;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        int? departmentId = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeModel>> GetEmployeesAsync(
        string? search = null,
        int? plantId = null,
        int? departmentId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DepartmentModel>> GetDepartmentsAsync(int? plantId = null, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
