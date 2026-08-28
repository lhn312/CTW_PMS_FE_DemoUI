using System.Collections.Generic;

namespace CTW_PMS_FE.Models.Common
{
    public class IdentityUserDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class IdentityUsersPagedResult
    {
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public List<IdentityUserDto> Users { get; set; } = new();
    }
}

