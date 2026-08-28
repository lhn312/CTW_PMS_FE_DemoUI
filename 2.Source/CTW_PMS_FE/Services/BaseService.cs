using CTW_PMS_FE.Services.Interfaces;
using Refit;

namespace CTW_PMS_FE.Services
{
    public abstract class BaseService
    {
        protected readonly IApiEndpoint Api;

        protected BaseService(IApiEndpoint apiEndpoint)
        {
            Api = apiEndpoint;
        }
    }
} 