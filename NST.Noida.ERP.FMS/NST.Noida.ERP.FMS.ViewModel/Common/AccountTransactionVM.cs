using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public partial class AccountTransactionVM
    {
        public int Id { get; set; }
        public string VNo { get; set; }
        public Nullable<System.DateTime> VDate { get; set; }
        public string CrCode { get; set; }
        public decimal CrRate { get; set; }
        public int GlCode { get; set; }
        public Nullable<decimal> DrAmt { get; set; }
        public Nullable<decimal> CrAmt { get; set; }
        public Nullable<decimal> LocalDrAmt { get; set; }
        public Nullable<decimal> LocalCrAmt { get; set; }
        public string Narration { get; set; }
        public string Remarks { get; set; }
        public string Source { get; set; }
        public Nullable<int> SNO { get; set; }
        public Nullable<int> CbCode { get; set; }
        public Nullable<int> CreatedById { get; set; }
        public Nullable<int> ReferenceId { get; set; }
        public Nullable<int> FYId { get; set; }
        public Nullable<System.DateTime> DueDate { get; set; }
        public Nullable<int> SlCode { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string VMiti { get; set; }
        public string AgentCode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public Nullable<int> DepartmentID { get; set; }
        public string TransactionType { get; set; }
        public Nullable<int> PartyID { get; set; }
        public string DepositHead { get; set; }
        public string SubDepositHead { get; set; }
    }


    public class ERPActionInformationVM
    {
        public int Id { get; set; }
        public string ActionType { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public Nullable<System.DateTime> ActionDate { get; set; }
        public string Description { get; set; }
        public Nullable<int> ReferenceId { get; set; }
        public string ReferenceNo { get; set; }
        public Nullable<int> LoginUserId { get; set; }
        public string LoginUser { get; set; }
        public string UserName { get; set; }
        public string HostName { get; set; }
        public string IPConfiguration { get; set; }
        public string SystemName { get; set; }
        public string SystemModel { get; set; }
    }
}
