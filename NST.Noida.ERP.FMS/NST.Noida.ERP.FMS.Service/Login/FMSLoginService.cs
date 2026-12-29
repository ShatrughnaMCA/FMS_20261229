using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Model.DbContextEntities.PIMSEntityDataModel;
using NST.Noida.ERP.FMS.Service.Implementations;
using NST.Noida.ERP.FMS.ViewModel.PIMS;
using NST.Noida.ERP.FMS.ViewModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Service
{
	public class FMSLoginService : FMSService, IFMSLoginService
	{
		private readonly IHttpClientHelper _client;

		public FMSLoginService(IHttpClientHelper client)
		{
			_client = client;
		}

        public async Task<CurrentUserDetail> Login(string baseUrl, string userName, string applicationId, string applicationName)
		{
			var requestUri = @"ManageApplications/GetUserDetailsByApplication?userName=" + userName + "&applicationId=" + applicationId + "&applicationName=" + applicationName;
			return await _client.GetRequest<CurrentUserDetail>(baseUrl, requestUri);
		}

        public DataSourceResult GetUserDetailListAsDataSource(DataSourceRequest request, UserMasterViewModel model)
        {
            var list = (from umr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>()
                        join rat in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>() on umr.RoleId equals rat.RoleId
                        where (model.ApplicationId == null || rat.ApplicationId == model.ApplicationId)
                        && (model.RoleId == null || rat.RoleId == model.RoleId)
                        && (model.UserRefId == null || umr.UserRefId == model.UserRefId)
                        select new UserMasterViewModel
                        {
                            UserRefId = umr.UserRefId,
                            RoleId = umr.RoleId,
                            ApplicationId = rat.ApplicationId,
                            UserName = umr.UmUserMaster.UserName,
                            FirstName = umr.UmUserMaster.FirstName,
                            MiddleName = umr.UmUserMaster.MiddleName,
                            LastName = umr.UmUserMaster.LastName,
                            FullName = umr.UmUserMaster.FirstName + " " + (string.IsNullOrEmpty(umr.UmUserMaster.MiddleName) ? umr.UmUserMaster.LastName : (umr.UmUserMaster.MiddleName + " " + umr.UmUserMaster.LastName)),
                            Mobile = umr.UmUserMaster.Mobile,
                            Email = umr.UmUserMaster.Email,
                            RoleName = umr.UmRoleMaster.RoleName,
                            RoleInDepartment = umr.UmRoleMaster.RoleInDepartment,
                            RoleDescription = umr.UmRoleMaster.RoleDescription,
                            RoleType = umr.UmRoleMaster.RoleType,
                            Application = rat.UmApplicationMaster.ApplicationName
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetApplicationListAsDataSource(DataSourceRequest request, ApplicationRoleViewModel model)
        {
            var list = (from app in _pIMSUnitOfWork.DbEntityContext.Set<UmApplicationMaster>()
                        select new ApplicationRoleViewModel
                        {
                            RoleId = null,
                            ApplicationId = app.ApplicationId,
                            ApplicationName = app.ApplicationName,
                            ApplicationUrl = app.ApplicationUrl,
                            IsApplicationActive = app.IsActive,
                            RoleName = null
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetApplicationRoleListAsDataSource(DataSourceRequest request, ApplicationRoleViewModel model)
        {
            var list = (from app in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>()
                        select new ApplicationRoleViewModel
                        {
                            RoleId = app.RoleId,
                            ApplicationId = app.ApplicationId,
                            ApplicationName = app.UmApplicationMaster.ApplicationName,
                            ApplicationUrl = app.UmApplicationMaster.ApplicationUrl,
                            IsApplicationActive = app.UmApplicationMaster.IsActive,
                            RoleName = app.UmRoleMaster.RoleName,
                            RoleDescription = app.UmRoleMaster.RoleDescription,
                            RoleInDepartment = app.UmRoleMaster.RoleInDepartment,
                            IsRoleActive = app.UmRoleMaster.IsActive,
                            RoleType = app.UmRoleMaster.RoleType
                        });
            return list?.ToDataSourceResult(request);
        }

        public DataSourceResult GetApplicationMenuListAsDataSource(DataSourceRequest request, ApplicationMenuViewModel model)
        {
            var _Menu = _pIMSUnitOfWork.DbEntityContext.Set<UmMenuMaster>().Where(m => m.ApplicationId == model.ApplicationId).ToList();
            var _ExMenu = _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMasterTran>().Where(c => c.ApplicationId == model.ApplicationId && c.RoleId == model.RoleId).ToList();           
            var list = new List<ApplicationMenuViewModel>();

            foreach (var app in _Menu)
            {
                var mnu = _ExMenu.FirstOrDefault(x => x.MenuId == app.MenuId);
                if (mnu != null)
                {
                    var dd = new ApplicationMenuViewModel
                    {
                        RoleId = mnu != null ? mnu.RoleId : 0,
                        RoleName = mnu != null ? mnu.UmRoleMaster.RoleName : null,
                        ApplicationId = app.ApplicationId,
                        ApplicationName = app.UmApplicationMaster.ApplicationName,
                        MenuId = app.MenuId,
                        MenuName = app.MenuName,
                        MenuPathId = app.MenuPathId,
                        MenuParentId = app.MenuParentId,
                        ParentMenuName = app.MenuParentId != null ? (_Menu.FirstOrDefault(m => m.MenuId == app.MenuParentId) != null ? _Menu.FirstOrDefault(m => m.MenuId == app.MenuParentId).MenuName : string.Empty) : string.Empty,
                        IsMenuActive = app.IsActive,
                        IsWrite = mnu != null ? (mnu.IsWrite == true ? true : false) : false,
                        IsRead = mnu != null ? (mnu.IsRead == true ? true : false) : false,
                        IsUpdate = mnu != null ? (mnu.IsUpdate == true ? true : false) : false,
                        IsDelete = mnu != null ? (mnu.Isdelete == true ? true : false) : false
                    };
                    list.Add(dd);
                }
                else
                {
                    var _Role = _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMaster>().FirstOrDefault(r => r.RoleId == model.RoleId);
                    var dd = new ApplicationMenuViewModel
                    {
                        RoleId = model.RoleId,
                        RoleName = _Role != null ? _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMaster>().FirstOrDefault(r => r.RoleId == model.RoleId).RoleName : null,
                        ApplicationId = app.ApplicationId,
                        ApplicationName = app.UmApplicationMaster.ApplicationName,
                        MenuId = app.MenuId,
                        MenuName = app.MenuName,
                        MenuPathId = app.MenuPathId,
                        MenuParentId = app.MenuParentId,
                        ParentMenuName = app.MenuParentId != null ? (_Menu.FirstOrDefault(m => m.MenuId == app.MenuParentId) != null ? _Menu.FirstOrDefault(m => m.MenuId == app.MenuParentId).MenuName : string.Empty) : string.Empty,
                        IsMenuActive = app.IsActive,
                        IsWrite = false,
                        IsRead = false,
                        IsUpdate = false,
                        IsDelete = false
                    };
                    list.Add(dd);
                }
            }

            list.OrderBy(x => x.MenuId).ToList();

            return list?.ToDataSourceResult(request);
        }

        public UserMasterViewModel SaveUserDetail(UserMasterViewModel model)
        {
            if( !string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper(CultureInfo.CurrentCulture) == "VALIDATEUSER")
            {
                var encryptpass = model.Password.ConvertToMD5Hash();
                var user = _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>().FirstOrDefault(u => u.UserName == model.UserName && u.Password == encryptpass);
                if(user != null)
                {
                    model.ReturnType = "SUCCESS";
                }
            }
            if (!string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper(CultureInfo.CurrentCulture) == "ADD_DEPARTMENT")
            {
                var _ExUserDepartment = _pIMSUnitOfWork.DbEntityContext.Set<UmUserDepartmentTran>().FirstOrDefault(x => x.UserRefId == model.UserRefId && x.DepartmentId == model.DepartmentId);
                if(_ExUserDepartment == null)
                {
                    var userDepartment = new UmUserDepartmentTran
                    {
                        UserRefId = model.UserRefId,
                        DepartmentId = model.DepartmentId,
                        Status = true,
                        CreatedBy = "1001"
                    };
                    _pIMSUnitOfWork.DbEntityContext.Set<UmUserDepartmentTran>().Add(userDepartment);
                    _pIMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
            }
            if (!string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper(CultureInfo.CurrentCulture) == "DELETE_DEPARTMENT")
            {
                var _ExUserDepartment = _pIMSUnitOfWork.DbEntityContext.Set<UmUserDepartmentTran>().FirstOrDefault(x => x.UserRefId == model.UserRefId && x.DepartmentId == model.DepartmentId);
                if(_ExUserDepartment != null)
                {
                    _pIMSUnitOfWork.DbEntityContext.Set<UmUserDepartmentTran>().Remove(_ExUserDepartment);
                    _pIMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
            }
            if (!string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper(CultureInfo.CurrentCulture) == "CHANGEPASSWORD")
            {
                var encryptpass = model.NewPassword.ConvertToMD5Hash();
                var user = _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>().FirstOrDefault(u => u.UserName == model.UserName);
                if (user != null)
                {
                    user.Password = encryptpass;
                    user.IsActive = true;
                    user.ModifiedDate = DateTime.Now;
                    _pIMSUnitOfWork.DbEntityContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
            }
            return model;
        }

        public ApplicationMenuViewModel SaveApplicationMenu(ApplicationMenuViewModel model)
        {
            throw new NotImplementedException();
        }

        public ApplicationRoleViewModel SaveApplicationRoleDetail(ApplicationRoleViewModel model)
        {
            throw new NotImplementedException();
        }

        public ApplicationRoleViewModel SaveRoleMenusDetail(ApplicationRoleViewModel model)
        {
            var _MenuList = model.MenusList;
            var _ExMenuList = _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMasterTran>().Where(r => r.ApplicationId == model.ApplicationId && r.RoleId == model.RoleId).ToList();
            foreach(var menu in _MenuList)
            {
                var _exmenu = _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMasterTran>().FirstOrDefault(r => r.ApplicationId == model.ApplicationId && r.RoleId == model.RoleId && r.MenuId==menu.MenuId);
                if(_exmenu != null)
                {
                    if(menu.IsRead == false && menu.IsWrite == false && menu.IsDelete == false && menu.IsUpdate == false)
                    {
                        _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMasterTran>().Remove(_exmenu);
                    }
                    else
                    {
                        _exmenu.IsRead = menu.IsRead;
                        _exmenu.IsWrite = menu.IsWrite;
                        _exmenu.Isdelete = menu.IsDelete;
                        _exmenu.IsUpdate = menu.IsUpdate;
                        _exmenu.ModifiedDate = DateTime.Now;
                    }
                }
                else
                {
                    if (menu.IsRead == true || menu.IsWrite == true || menu.IsDelete == true || menu.IsUpdate == true)
                    {
                        var _rolemenu = new UmRoleMasterTran
                        {
                            ApplicationId = menu.ApplicationId.Value,
                            RoleId = menu.RoleId.Value,
                            MenuId = menu.MenuId.Value,
                            IsRead = menu.IsRead,
                            IsWrite = menu.IsWrite,
                            Isdelete = menu.IsDelete,
                            IsUpdate = menu.IsUpdate,
                            CreatedDate = DateTime.Now
                        };
                        _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMasterTran>().Add(_rolemenu);
                    }
                    
                }
            }

            _pIMSUnitOfWork.DbEntityContext.SaveChanges();
            model.ApplicationUrl = "SUCCESS";
            return model;
        }

        public UserMasterViewModel SaveUsersRoleDetail(UserMasterViewModel model)
        {
            if( !string.IsNullOrEmpty(model.ActionType) && model.ActionType.ToUpper() == "DELETE")
            {
                var _ExUserRole = _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>().FirstOrDefault(r => r.UserRefId == model.UserRefId && r.RoleId == model.RoleId);
                _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>().Remove(_ExUserRole);
                _pIMSUnitOfWork.DbEntityContext.SaveChanges();
                model.ReturnType = "SUCCESS";
            }
            else
            {
                var _RoleApp = _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>().FirstOrDefault(r => r.ApplicationId == model.ApplicationId && r.RoleId == model.RoleId);
                if (_RoleApp == null)
                {
                    var rolapp = new UmRoleAppTran
                    {
                        ApplicationId = model.ApplicationId,
                        RoleId = model.RoleId,
                        CreatedDate = DateTime.Now,
                    };
                    _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>().Add(rolapp);
                }

                var _ExUserRole = _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>().FirstOrDefault(r => r.UserRefId == model.UserRefId && r.RoleId == model.RoleId);
                if (_ExUserRole == null)
                {
                    var userrole = new UmUserMasterRole
                    {
                        UserRefId = model.UserRefId,
                        RoleId = model.RoleId,
                        isActive = true,
                        CreatedDate = DateTime.Now
                    };
                    _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>().Add(userrole);
                }
                _pIMSUnitOfWork.DbEntityContext.SaveChanges();
                model.ReturnType = "SUCCESS";
            }
            
            return model;
        }

        public UserMasterViewModel GetUsersDetailByRefId(UserMasterViewModel model)
        {
            var user = (from umr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                        where umr.UserRefId == model.UserRefId
                        select new UserMasterViewModel
                        {
                            UserRefId = umr.UserRefId,
                            UserName = umr.UserName,
                            FirstName = umr.FirstName,
                            MiddleName = umr.MiddleName,
                            LastName = umr.LastName,
                            FullName = umr.FirstName + " " + (string.IsNullOrEmpty(umr.MiddleName) ? umr.LastName : (umr.MiddleName + " " + umr.LastName)),
                            Mobile = umr.Mobile,
                            Email = umr.Email
                        }).FirstOrDefault();           

            var list = (from umr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>()
                        join rat in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>() on umr.RoleId equals rat.RoleId
                        where umr.UserRefId == model.UserRefId
                        select new UserMasterViewModel
                        {
                            UserRefId = umr.UserRefId,
                            RoleId = umr.RoleId,
                            ApplicationId = rat.ApplicationId,
                            UserName = umr.UmUserMaster.UserName,
                            FirstName = umr.UmUserMaster.FirstName,
                            MiddleName = umr.UmUserMaster.MiddleName,
                            LastName = umr.UmUserMaster.LastName,
                            FullName = umr.UmUserMaster.FirstName + " " + (string.IsNullOrEmpty(umr.UmUserMaster.MiddleName) ? umr.UmUserMaster.LastName : (umr.UmUserMaster.MiddleName + " " + umr.UmUserMaster.LastName)),
                            Mobile = umr.UmUserMaster.Mobile,
                            Email = umr.UmUserMaster.Email,
                            RoleName = umr.UmRoleMaster.RoleName,
                            RoleInDepartment = umr.UmRoleMaster.RoleInDepartment,
                            RoleDescription = umr.UmRoleMaster.RoleDescription,
                            RoleType = umr.UmRoleMaster.RoleType,
                            Application = rat.UmApplicationMaster.ApplicationName
                        }).ToList();
            if(list != null && list.Count > 0)
            {
                user.RoleAppUserMappedList = list;
            }
            return user;
        }

        public DataSourceResult GetRoleListAsDataSource(DataSourceRequest request, ApplicationRoleViewModel model)
        {
            var list = (from rol in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMaster>()
                        select new ApplicationRoleViewModel
                        {
                            RoleId = rol.RoleId,
                            RoleName = rol.RoleName,
                            RoleDescription = rol.RoleDescription,
                            RoleInDepartment = rol.RoleInDepartment,
                            IsRoleActive = rol.IsActive,
                            RoleType = rol.RoleType
                        });
            return list?.ToDataSourceResult(request);
        }

        public CurrentUserDetail GetLoginUserDetail(CurrentUserDetail usr)
        {
            //var encryptpass = usr.Password.ConvertToMD5Hash();
            var _user = _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>().FirstOrDefault(u => u.UserName == usr.UserName && u.IsActive == true);
            var _userdtl = (from uzr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                            join umr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>() on uzr.UserRefId equals umr.UserRefId
                            join rat in _pIMSUnitOfWork.DbEntityContext.Set<UmRoleAppTran>() on umr.RoleId equals rat.RoleId
                            where uzr.IsActive == true && uzr.UserName == usr.UserName && rat.ApplicationId == usr.ApplicationId
                            select new CurrentUserDetail {
                                UserName = uzr.UserName,
                                FirstName = uzr.FirstName,
                                MiddleName = uzr.MiddleName,
                                LastName = uzr.LastName,
                                UserID = uzr.UserRefId,
                                UserProfileId = uzr.UserProfileId,
                                UserProfile = uzr.UserProfile,
                                Email = uzr.Email,
                                Mobile = uzr.Mobile,
                                FullName = uzr.FirstName + " " + (string.IsNullOrEmpty(uzr.MiddleName) ? uzr.LastName : (uzr.MiddleName+ " " + uzr.LastName)),
                                ApplicationId = rat.ApplicationId,
                                RoleType = umr.UmRoleMaster.RoleType,
                                RoleId = umr.RoleId
                            }).FirstOrDefault();
            if(_userdtl != null)
            {
                var _role = _pIMSUnitOfWork.DbEntityContext.Set<UmRoleMaster>().FirstOrDefault(r => r.RoleId == _userdtl.RoleId);
                _userdtl.RoleMaster = new UmRoleMasterVM
                {
                    RoleId = _role.RoleId,
                    RoleName = _role.RoleName,
                    RoleType = _role.RoleType,
                    RoleDescription = _role.RoleDescription
                };
                //mapper.Map(_role, _userdtl.RoleMaster);
            }
            return _userdtl;
        }

        public DataSourceResult GetUsersDepartmentListAsDataSource(DataSourceRequest request, UserMasterViewModel model)
        {
            var list = (from user in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                        join usdt in _pIMSUnitOfWork.DbEntityContext.Set<UmUserDepartmentTran>() on user.UserRefId equals usdt.UserRefId
                        join dept in _pIMSUnitOfWork.DbEntityContext.Set<DepartmentMst>() on usdt.DepartmentId equals dept.departmentId
                        where user.UserRefId == model.UserRefId && (model.DepartmentId == null || usdt.DepartmentId == model.DepartmentId)
                        select new UserMasterViewModel
                        {
                            UserRefId = user.UserRefId,
                            UserName = user.UserName,
                            FirstName = user.FirstName,
                            MiddleName = user.MiddleName,
                            LastName = user.LastName,
                            FullName = user.FirstName + " " + (string.IsNullOrEmpty(user.MiddleName) ? user.LastName : (user.MiddleName + " " + user.LastName)),
                            Mobile = user.Mobile,
                            Email = user.Email,
                            UserProfile = user.UserProfile,
                            OptionalId = user.OptionalId,
                            DepartmentId = usdt.DepartmentId,
                            Department = dept.departmentName,
                            IsActive = user.IsActive
                        });
            return list?.ToDataSourceResult(request);
        }

        public string SaveApplicationUserList(List<UserMasterViewModel> model)
        {
            string _Message = "SUCCESS";
            if(model != null && model.Count > 0)
            {
                var _userlist = new List<UmUserMaster>();
                foreach(var usr in model)
                {
                    var _user = new UmUserMaster
                    {
                         UserName = usr.UserName,
                         FirstName = usr.FirstName,
                         MiddleName = usr.MiddleName,
                         LastName = usr.LastName,
                         Mobile = usr.Mobile,
                         Email = usr.Email,
                         Password = Utility.ConvertToMD5Hash("Noida@123"),
                         UserProfile = usr.UserProfile,
                         UserProfileId = usr.UserProfileId,
                         OptionalId = usr.OptionalId,
                         IsActive = true,
                         CreatedBy = "1001",
                         CreatedDate = DateTime.Now
                    };
                    var _udl = new List<UmUserDepartmentTran>();
                    var dl = new UmUserDepartmentTran
                    {
                        DepartmentId = usr.DepartmentId,
                        Status = true,
                        CreateDate = DateTime.Now,
                        CreatedBy = "1001"
                    };
                    _udl.Add(dl);
                    _user.UmUserDepartmentTrans = _udl;
                    _userlist.Add(_user);
                }
                _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>().AddRange(_userlist);
                _pIMSUnitOfWork.DbEntityContext.SaveChanges();

                // mapping role
                var _urlist = new List<UmUserMasterRole>();
                foreach (var usr in model)
                {
                    var urol = new UmUserMasterRole
                    {
                        RoleId = usr.RoleId,
                        UserRefId = _userlist.FirstOrDefault(x=>x.UserName==usr.UserName).UserRefId,
                        CreatedBy = "1001",
                        CreatedDate = DateTime.Now,
                        isActive = true
                    };
                    _urlist.Add(urol);
                }
                _pIMSUnitOfWork.DbEntityContext.Set<UmUserMasterRole>().AddRange(_urlist);
                _pIMSUnitOfWork.DbEntityContext.SaveChanges();
            }
            return _Message;
        }

        public DataSourceResult GetUserListAsDataSource(DataSourceRequest request, UserMasterViewModel model)
        {
            var list = (from umr in _pIMSUnitOfWork.DbEntityContext.Set<UmUserMaster>()
                        where (model.UserRefId == null || umr.UserRefId == model.UserRefId)
                        select new UserMasterViewModel
                        {
                            UserRefId = umr.UserRefId,
                            UserName = umr.UserName,
                            FirstName = umr.FirstName,
                            MiddleName = umr.MiddleName,
                            LastName = umr.LastName,
                            FullName = umr.FirstName + " " + (string.IsNullOrEmpty(umr.MiddleName) ? umr.LastName : (umr.MiddleName + " " + umr.LastName)),
                            Mobile = umr.Mobile,
                            Email = umr.Email,
                            UserProfile = umr.UserProfile,
                            UserProfileId = umr.UserProfileId,
                            IsActive = umr.IsActive,
                            OptionalId = umr.OptionalId
                        });
            return list?.ToDataSourceResult(request);
        }
    }
}
