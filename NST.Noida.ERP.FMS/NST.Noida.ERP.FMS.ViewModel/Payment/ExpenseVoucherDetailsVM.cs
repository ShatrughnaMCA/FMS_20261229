
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpenseVoucherDetailsVM
    {
        public int ID { get; set; }
        public int VoucherCode { get; set; }
        public Nullable<int> ServiceCode { get; set; }
        public Nullable<int> AccountHeadCode { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<int> ITSection { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<decimal> CGSTPercentage { get; set; }
        public Nullable<decimal> SGSTPercentage { get; set; }
        public Nullable<decimal> TDSPercentage { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> IGSTPercentage { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> EPF { get; set; }
        public Nullable<decimal> ESI { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<decimal> EmployerPercent { get; set; }
        public Nullable<decimal> EmployerCommission { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> Variation { get; set; }
        public Nullable<decimal> Compensation { get; set; }
        public Nullable<decimal> Allowance { get; set; }
        public Nullable<decimal> DebitAdjustment { get; set; }
        public Nullable<decimal> CreditAdjustment { get; set; }

        public bool Is_Visible { get; set; }
        public bool IsDeleted { get; set; }

        public string AccountCode { get; set; }
        public string LedgerName { get; set; }

        public string ITSectionName { get; set; }
    }
}
