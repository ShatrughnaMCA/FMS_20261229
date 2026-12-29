using System.Collections.Generic;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.ViewModel.PIMS;
using NST.Noida.ERP.FMS.ViewModel.User;

namespace NST.Noida.ERP.FMS.Service
{
    public interface IFMSLoginService
    {
        Task<CurrentUserDetail> Login(string baseUrl, string userName, string applicationId, string applicationName);
        DataSourceResult GetUserDetailListAsDataSource(DataSourceRequest request, UserMasterViewModel model);
        DataSourceResult GetApplicationListAsDataSource(DataSourceRequest request, ApplicationRoleViewModel model);
        DataSourceResult GetApplicationRoleListAsDataSource(DataSourceRequest request, ApplicationRoleViewModel model);
        DataSourceResult GetApplicationMenuListAsDataSource(DataSourceRequest request, ApplicationMenuViewModel model);
        UserMasterViewModel SaveUserDetail(UserMasterViewModel model);
        ApplicationMenuViewModel SaveApplicationMenu(ApplicationMenuViewModel model);
        ApplicationRoleViewModel SaveApplicationRoleDetail(ApplicationRoleViewModel model);
        ApplicationRoleViewModel SaveRoleMenusDetail(ApplicationRoleViewModel model);
        UserMasterViewModel SaveUsersRoleDetail(UserMasterViewModel model);
        UserMasterViewModel GetUsersDetailByRefId(UserMasterViewModel model);
        DataSourceResult GetRoleListAsDataSource(DataSourceRequest request, ApplicationRoleViewModel model);
        CurrentUserDetail GetLoginUserDetail(CurrentUserDetail usr);
        DataSourceResult GetUsersDepartmentListAsDataSource(DataSourceRequest request, UserMasterViewModel model);
        string SaveApplicationUserList(List<UserMasterViewModel> model);
        DataSourceResult GetUserListAsDataSource(DataSourceRequest request, UserMasterViewModel model);
    }
}