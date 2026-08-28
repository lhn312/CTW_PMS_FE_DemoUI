//using CTW_PMS_FE.Helper;
//using CTW_PMS_FE.Models;
//using CTW_PMS_FE.Models.Common;
//using CTW_PMS_FE.Services.Interfaces;

//namespace CTW_PMS_FE.Services
//{
//    public class DiameterService : BaseService, IDiameterService
//    {
//        public DiameterService(IApiEndpoint apiEndpoint) : base(apiEndpoint)
//        {
//        }

//        public async Task<List<DiameterModel>> GetAllAsync(string keyword = "", int? status = -1)
//        {
//            var response = await Api.GetDiametersAsync(keyword ?? string.Empty, status);
//            var result = response.ContentAsType<ApiResult<List<DiameterModel>>>();
//            return result?.Data ?? new List<DiameterModel>();
//        }

//        public async Task<DiameterModel?> GetByIdAsync(int id)
//        {
//            var response = await Api.GetDiameterByIdAsync(id);
//            var result = response.ContentAsType<ApiResult<DiameterModel>>();
//            return result?.Data;
//        }

//        public async Task<DiameterModel?> GetByNameAsync(string name)
//        {
//            var response = await Api.GetDiameterByNameAsync(name);
//            var result = response.ContentAsType<ApiResult<DiameterModel>>();
//            return result?.Data;
//        }

//        public async Task<ApiResult<DiameterModel>> CreateAsync(DiameterModel diameter)
//        {
//            var response = await Api.CreateDiameterAsync(diameter);
//            var result = response.ContentAsType<ApiResult<DiameterModel>>();
//            return result;
//        }

//        public async Task<ApiResult<DiameterModel>> UpdateAsync(int id, DiameterModel diameter)
//        {
//            var response = await Api.UpdateDiameterAsync(id, diameter);
//            var result = response.ContentAsType<ApiResult<DiameterModel>>();
//            return result;
//        }

//        public async Task<ApiResult<bool>> DeleteAsync(int id)
//        {
//            var response = await Api.DeleteDiameterAsync(id);
//            var result = response.ContentAsType<ApiResult<bool>>();
//            return result;
//        }
//    }
//}


