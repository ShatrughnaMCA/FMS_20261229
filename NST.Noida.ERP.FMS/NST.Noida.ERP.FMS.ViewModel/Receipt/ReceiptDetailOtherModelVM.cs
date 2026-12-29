using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{

    public class ReceiptDetailOtherAddModelVM
    {
        public PrimaryReceiptOtherModelVM PrimaryReceiptVM { get; set; }
        public List<ReceiptDetailsOtherModelVM> ReceikptDetailVMs { get; set; }

    }
    public class PrimaryReceiptOtherModelVM
    {
        public int ReceiptIncomeId { get; set; }
        public string SourceReferenceNo { get; set; }
        public Nullable<int> SourceTypeId { get; set; }
        public string VoucherNo { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<int> PaymentReceivedViaTypeId { get; set; }
        public string Description { get; set; }
        public string ChallanNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DepositorName { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string SectorName { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string BlockName { get; set; }
        public Nullable<int> PlotNoId { get; set; }
        public string PlotName { get; set; }
        public Nullable<int> RegId { get; set; }
        public string GSTNo { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantAddress { get; set; }
        public Nullable<int> FYCode { get; set; }
        public Nullable<bool> IsYearClosed { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }
    public class ReceiptDetailsOtherModelVM
    {
        public int Id { get; set; }
        public Nullable<int> ReceiptIncomeId { get; set; }
        public Nullable<int> DepositHeadId { get; set; }
        public int SubDepositHeadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> CGSTPayableAmount { get; set; }
        public Nullable<decimal> SGSTPayableAmount { get; set; }
        public Nullable<decimal> IGSTPayableAmount { get; set; }
        public Nullable<int> ItemSlno { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }

    public class PendingChallanInfoVM
    {
        public int Id { get; set; }
        public Nullable<int> ChallanId { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public string PaymentMode { get; set; }
        public string BankReferenceNo { get; set; }
        public string Applicant { get; set; }
        public string BankName { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string ReceiptRefNo { get; set; }
        public string Description { get; set; }
        public string Remarks { get; set; }
        public string SourceReference { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string Narration { get; set; }
        public Nullable<int> PayModeId { get; set; }
        public string FinancialYear { get; set; }
    }
}