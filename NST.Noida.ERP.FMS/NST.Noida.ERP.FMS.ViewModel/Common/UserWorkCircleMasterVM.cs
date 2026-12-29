using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class UserWorkCircleMasterVM
    {
        public int Id { get; set; }
        public Nullable<int> UserId { get; set; }
        public Nullable<int> WorkCircleId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsActive { get; set; }

        public string UserName { get; set; }
        public string UserCode { get; set; }
        public string WorkCircleName { get; set; }
    }
}
