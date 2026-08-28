using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Services.Interfaces;
using Newtonsoft.Json;

namespace CTW_PMS_FE.Services
{
    public class MenuService :  IMenuService
    {
        private IMasterApiEndpoint Api;
        public MenuService(IMasterApiEndpoint apiEndpoint)
        {
            Api = apiEndpoint;
        }

        public async Task<List<MenuModel>> GetAllAsync(string? search = null)
        {
            var response = await Api.GetMenusAsync(search);
            var result = response.ContentAsType<ApiResult<List<MenuModel>>>();
            return result?.Data ?? new List<MenuModel>();
        }

        public async Task<MenuModel?> GetByIdAsync(int id)
        {
            var response = await Api.GetMenuByIdAsync(id);
            var result = response.ContentAsType<ApiResult<MenuModel>>();
            return result?.Data;
        }

        public async Task<ApiResult<MenuModel>> CreateAsync(MenuModel Menu)
        {
            var json = JsonConvert.SerializeObject(Menu);
            var response = await Api.CreateMenuAsync(Menu);
            var result = response.ContentAsType<ApiResult<MenuModel>>();
            return result;
        }

        public async Task<ApiResult<MenuModel>> UpdateAsync(int id, MenuModel Menu)
        {
            var response = await Api.UpdateMenuAsync(id, Menu);
            var result = response.ContentAsType<ApiResult<MenuModel>>();
            return result;
        }

        public async Task<ApiResult<bool>> DeleteAsync(int id)
        {
            var response = await Api.DeleteMenuAsync(id);
            var result = response.ContentAsType<ApiResult<bool>>();
            return result;
        }
    }
} 