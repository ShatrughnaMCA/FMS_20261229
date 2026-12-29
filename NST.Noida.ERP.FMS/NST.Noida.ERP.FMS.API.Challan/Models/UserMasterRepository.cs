
using NST.Noida.ERP.FMS.API.Repository;
using NST.Noida.ERP.FMS.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace NST.Noida.ERP.FMS.API.Challan.Models
{
    public class UserMasterRepository:IDisposable
    {
        private readonly string _UserName = ConfigurationManager.AppSettings["UserName"].ToString();
        private readonly string _Password = ConfigurationManager.AppSettings["Password"].ToString();
        private readonly string _Role = ConfigurationManager.AppSettings["Role"].ToString();
        
        public void Dispose()
        {
            //throw new NotImplementedException();
        }
       

        //public UserMaster ValidateUser(string username, string password)
        //{
        //    ChallanRepository obj = new ChallanRepository();
        //    var list = obj.GetBankUserList();
        //    //--UAT--
        //    List<UserMaster> userMasters = new List<UserMaster>();
        //    //userMasters.Add(new UserMaster() { UserName = _UserName, UserPassword = _Password, UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "CAN6", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "ICICI18B", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "KTMB18", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "PNB1", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "IDBI18", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "HDFC18C", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "BOB29A", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "IIB18", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "CAN63A", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "AXB16", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "IDFC18", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "INDB61", UserPassword = "Admin", UserRoles = _Role });
        //    //userMasters.Add(new UserMaster() { UserName = "FED22", UserPassword = "Admin", UserRoles = _Role });

        //    //--Production--
        //    userMasters.Add(new UserMaster() { UserName = "ICICI18B", UserPassword = "Noida_ICICI", UserRoles = _Role });
        //    userMasters.Add(new UserMaster() { UserName = "HDFC18C", UserPassword = "Noida_HDFC", UserRoles = _Role });
        //    userMasters.Add(new UserMaster() { UserName = "IIB18", UserPassword = "Admin", UserRoles = _Role });
        //    userMasters.Add(new UserMaster() { UserName = "AXB16", UserPassword = "Noida_Axis", UserRoles = _Role });
        //    userMasters.Add(new UserMaster() { UserName = "KTMB18", UserPassword = "Noida_Kotak", UserRoles = _Role });

        //    userMasters.Add(new UserMaster() { UserName = "IDFC18", UserPassword = "Noida_IDFC", UserRoles = _Role });
        //    userMasters.Add(new UserMaster() { UserName = "IDBI18", UserPassword = "Noida_IDBI", UserRoles = _Role });

        //    return userMasters.FirstOrDefault(user =>
        //    user.UserName.Equals(username, StringComparison.OrdinalIgnoreCase)
        //    && user.UserPassword == password);
        //}

        public Bank_UserMasterVM ValidateUserList(string username, string password)
        {
            ChallanRepository obj = new ChallanRepository();
            var list = obj.GetBankUserList();
            return list.FirstOrDefault(user =>
            user.UserName.Equals(username, StringComparison.OrdinalIgnoreCase)
            && user.Password == password);
        }

        //public class UserMaster
        //{
        //    public string UserName { get; set; }
        //    public string UserPassword { get; set; }
        //    public string UserRoles { get; set; }
        //}
    }
}