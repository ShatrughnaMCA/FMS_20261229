using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class GSTMasterDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Applicant { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public Nullable<decimal> AnnualTurnover { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string RefURL { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }
}
