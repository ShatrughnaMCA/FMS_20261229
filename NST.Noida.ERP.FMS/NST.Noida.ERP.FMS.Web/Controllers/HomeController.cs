using Kendo.Mvc.UI;
using NST.Noida.ERP.FMS.Common.Helpers;
using NST.Noida.ERP.FMS.Service;
using NST.Noida.ERP.FMS.ViewModel;
using NST.Noida.ERP.FMS.ViewModel.PIMS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace NST.Noida.ERP.FMS.Web.Controllers
{
    public class HomeController : BaseController
    {
        private readonly string _pMISAPIurl = ConfigurationManager.AppSettings["PMISAPIurl"].ToString();
        private readonly string _pMISurl = ConfigurationManager.AppSettings["PMISurl"].ToString();
        private readonly string _pMISurlLogout = ConfigurationManager.AppSettings["PMISurlLogout"].ToString();
        private readonly string _IsFinancialYearClosing = ConfigurationManager.AppSettings["Is_FinancialYear_Closing"].ToString();

        private IFMSLoginService _loginFMSService { get; }

        public HomeController(IFMSLoginService loginFMSService , ISessionProvider sessionProvider) : base(sessionProvider)
        {
            _loginFMSService = loginFMSService;
        }
        [AllowAnonymous]
        public async Task<ActionResult> Index(HomeIndexVM homeIndexVM)
        {
            if (!string.IsNullOrEmpty(homeIndexVM.LoginFrom) && homeIndexVM.LoginFrom.ToLower() == "localhost" && homeIndexVM.Uname.ToUpperInvariant() == "ERPADMIN")
            {
                var encryptedUname = Utility.Encrypt(homeIndexVM.Uname);
                var encryptedUpass = Utility.ConvertToMD5Hash(homeIndexVM.Upassword);
                homeIndexVM.Uname = encryptedUname;
                homeIndexVM.Department = encryptedUpass;
            }
            if (_sessionProvider.SessionCurrentUserDetail == null)
            {
                if (homeIndexVM != null && homeIndexVM.ApplicationId != null)
                {
                    if (!string.IsNullOrEmpty(_pMISAPIurl) && !string.IsNullOrEmpty(homeIndexVM.Uname) && !string.IsNullOrEmpty(homeIndexVM.ApplicationId) && !string.IsNullOrEmpty(homeIndexVM.Department))
                    {
                        var user = await _loginFMSService.Login(_pMISAPIurl, Utility.Decrypt(homeIndexVM.Uname), homeIndexVM.ApplicationId, homeIndexVM.Department);
                        _sessionProvider.SessionCurrentUserDetail = user;
                        Session["Employee"] = "Employee";
                        Session["UserName"] = user.FullName;
                        var authTicket = new FormsAuthenticationTicket(1, user.UserName, System.DateTime.Now, System.DateTime.Now.Add(FormsAuthentication.Timeout), true, user.UserName, FormsAuthentication.FormsCookiePath);
                        string encTicket = FormsAuthentication.Encrypt(authTicket);
                        HttpCookie faCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket);

                        Response.Cookies.Add(faCookie);

                        if (homeIndexVM.ApplicationId == "109")
                        {
                            return RedirectToAction("Dashboard", "Payroll");
                        }
                        else
                        {
                            if (_IsFinancialYearClosing == "TRUE")
                            {
                                return RedirectToAction("Closing");
                            }
                            else
                            {
                                return View(user);
                            }
                        }
                    }
                }
                else
                {
                    if (_IsFinancialYearClosing == "TRUE")
                    {
                        return RedirectToAction("Closing");
                    }
                    else
                    {
                        //return Redirect(_pMISurl);
                        return RedirectToAction("Logout");
                    }
                }
            }
            return View();
        }

        [AllowAnonymous]
        public ActionResult Logout()
        {
            _sessionProvider.RemoveSession();

            Session["CurrentUserDetail"] = null;
            FormsAuthentication.SignOut();
            Session.Abandon();
            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);
            //return Redirect(_pMISurlLogout);
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public ActionResult Admin(HomeIndexVM homeIndexVM)
        {
            if (!string.IsNullOrEmpty(homeIndexVM.LoginFrom) && homeIndexVM.LoginFrom.ToLower() == "localhost" && homeIndexVM.Uname.ToUpperInvariant() == "ERPADMIN")
            {
                var encryptedUname = Utility.Encrypt(homeIndexVM.Uname);
                var encryptedUpass = Utility.ConvertToMD5Hash(homeIndexVM.Upassword);
                homeIndexVM.Uname = encryptedUname;
                homeIndexVM.Department = encryptedUpass;
                //return RedirectToAction("Logout",new { });
                return RedirectToAction("Logout", homeIndexVM);
            }
            else
            {
                return RedirectToAction("Logout");
            }
        }

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Closing()
        {
            return View();
        }

        public ActionResult ManageUsers()
        {
            return View();
        }

        public ActionResult RegisterUser()
        {
            return View();
        }

        public ActionResult ManageRole()
        {
            return View();
        }

        public ActionResult RoleMapping()
        {
            return View();
        }

        public ActionResult MenuMapping()
        {
            return View();
        }

        public ActionResult ManageAppMenu()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            return View();
        }
        public JsonResult GetUserListAsDataSource([DataSourceRequest]DataSourceRequest request, UserMasterViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetUserListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetUserDetailListAsDataSource([DataSourceRequest]DataSourceRequest request, UserMasterViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetUserDetailListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetApplicationListAsDataSource([DataSourceRequest]DataSourceRequest request, ApplicationRoleViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetApplicationListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRoleListAsDataSource([DataSourceRequest]DataSourceRequest request, ApplicationRoleViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetRoleListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetApplicationRoleListAsDataSource([DataSourceRequest]DataSourceRequest request, ApplicationRoleViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetApplicationRoleListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetApplicationMenuListAsDataSource([DataSourceRequest]DataSourceRequest request, ApplicationMenuViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetApplicationMenuListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveUserDetail(UserMasterViewModel model)
        {
            model = _loginFMSService.SaveUserDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveApplicationUserList(List<UserMasterViewModel> model)
        {
            string message = _loginFMSService.SaveApplicationUserList(model);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveApplicationMenu(ApplicationMenuViewModel model)
        {
            model = _loginFMSService.SaveApplicationMenu(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveApplicationRoleDetail(ApplicationRoleViewModel model)
        {
            model = _loginFMSService.SaveApplicationRoleDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        //menu mapping
        public JsonResult SaveRoleMenusDetail(ApplicationRoleViewModel model)
        {
            model = _loginFMSService.SaveRoleMenusDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        //users role mapping
        public JsonResult SaveUsersRoleDetail(UserMasterViewModel model)
        {
            model = _loginFMSService.SaveUsersRoleDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUsersDetailByRefId(UserMasterViewModel model)
        {
            model = _loginFMSService.GetUsersDetailByRefId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ChangePassword()
        {
            return View();
        }

        public ActionResult DepartmentMapping()
        {
            return View();
        }
        public JsonResult GetUsersDepartmentListAsDataSource([DataSourceRequest]DataSourceRequest request, UserMasterViewModel model)
        {
            DataSourceResult list = _loginFMSService.GetUsersDepartmentListAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
    }
}
