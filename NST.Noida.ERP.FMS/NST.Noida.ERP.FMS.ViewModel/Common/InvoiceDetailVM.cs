using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public  class InvoiceDetailVM
    {
        public int inv_Id { get; set; }
        public Nullable<int> inv_pro_ProjectId { get; set; }
        public string inv_InvoiceNo { get; set; }
        public Nullable<System.DateTime> inv_InvoiceDate { get; set; }
        public Nullable<double> inv_InvoiceAmount { get; set; }
        public Nullable<double> inv_CGST { get; set; }
        public Nullable<double> inv_SGST { get; set; }
        public Nullable<double> inv_IGST { get; set; }
        public Nullable<double> inv_TotalAmount { get; set; }
        public string inv_InvoicePath { get; set; }
        public Nullable<double> inv_AmountPaid { get; set; }
        public Nullable<System.DateTime> inv_AmountPaidDate { get; set; }
        public Nullable<int> inv_Process { get; set; }
        public Nullable<System.DateTime> inv_SystemCreatedDate { get; set; }
        public Nullable<System.DateTime> inv_LastModifiedDate { get; set; }
        public string inv_AddedBy { get; set; }
        public string inv_UpdatedBy { get; set; }
        public Nullable<int> inv_IsActive { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public Nullable<bool> ApprovedFlag { get; set; }
        public string Remark { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> IncomeTax { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<double> inv_CGST_out { get; set; }
        public Nullable<double> inv_SGST_out { get; set; }
        public Nullable<double> inv_IGST_out { get; set; }
        public Nullable<decimal> Security { get; set; }
        public Nullable<decimal> MiscellaneousDeposit { get; set; }
        public Nullable<decimal> OtherDeductionOrRecoveryAmount { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public Nullable<int> WorkCodeID { get; set; }
        public Nullable<int> CategoryID { get; set; }
        public Nullable<int> TDSSectionId { get; set; }
        //public int inv_Id { get; set; }
        //public Nullable<int> inv_pro_ProjectId { get; set; }
        //public string inv_InvoiceNo { get; set; }
        //public Nullable<System.DateTime> inv_InvoiceDate { get; set; }
        //public Nullable<double> inv_InvoiceAmount { get; set; }
        //public Nullable<double> inv_CGST { get; set; }
        //public Nullable<double> inv_SGST { get; set; }
        //public Nullable<double> inv_IGST { get; set; }
        //public Nullable<double> inv_TotalAmount { get; set; }
        //public string inv_InvoicePath { get; set; }
        //public Nullable<double> inv_AmountPaid { get; set; }
        //public Nullable<System.DateTime> inv_AmountPaidDate { get; set; }
        //public Nullable<int> inv_Process { get; set; }
        //public Nullable<System.DateTime> inv_SystemCreatedDate { get; set; }
        //public Nullable<System.DateTime> inv_LastModifiedDate { get; set; }
        //public string inv_AddedBy { get; set; }
        //public string inv_UpdatedBy { get; set; }
        //public Nullable<int> inv_IsActive { get; set; }
        //public Nullable<int> ApprovedBy { get; set; }
        //public Nullable<System.DateTime> ApproveDate { get; set; }
        //public Nullable<bool> ApprovedFlag { get; set; }
        //public string Remark { get; set; }
        //public Nullable<decimal> GrossAmount { get; set; }
        //public Nullable<decimal> IncomeTax { get; set; }
        //public Nullable<decimal> LabourCess { get; set; }
        //public Nullable<decimal> CGST { get; set; }
        //public Nullable<decimal> SGST { get; set; }
        //public Nullable<decimal> IGST { get; set; }
        //public Nullable<decimal> Security { get; set; }
        //public Nullable<decimal> MiscellaneousDeposit { get; set; }
        //public Nullable<decimal> OtherDeductionOrRecoveryAmount { get; set; }
        //public Nullable<decimal> NetAmount { get; set; }
        //public Nullable<int> WorkCodeID { get; set; }

        //public Nullable<int> DepartmentID { get; set; }

    }
}
