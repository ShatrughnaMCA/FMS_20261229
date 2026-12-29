using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ExpenseVoucherOrderDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> ProjectId { get; set; }
       
        public string BondNo { get; set; }
        public string Description { get; set; }
        public string ProjectName { get; set; }
        public Nullable<decimal> PayAmount { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }

        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }

        public string OrderType { get; set; }
    }

    public class ExpenseVoucherRefundDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public Nullable<int> RefundTypeId { get; set; }
        public Nullable<int> ReferenceId { get; set; }
        public string ReferenceNo { get; set; }
        public Nullable<decimal> RefundAmount { get; set; }
        public string Description { get; set; }
        public string UDF1 { get; set; }
        public string UDF2 { get; set; }
        public string UDF3 { get; set; }
        public string UDF4 { get; set; }
        public string UDF5 { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<bool>  IsPropertyRefund { get; set; }
        public string RefundType { get; set; }
    }
}