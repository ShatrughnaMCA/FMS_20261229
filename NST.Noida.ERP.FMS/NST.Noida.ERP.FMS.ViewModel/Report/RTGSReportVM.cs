
using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class RTGSReportVM
    {
        public int ID { get; set; }
        public string LockID { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public int ChequeNumber { get; set; }
        public DateTime ChequeDate { get; set; }
        public string PartyAccountNumber { get; set; }
        public string PartyName { get; set; }
        public string PartyBankName { get; set; }
        public string PartyBranchName { get; set; }
        public string PartyIFSCCode { get; set; }
        public string AmountInWords { get; set; }
        public decimal? Amount { get; set; }
        public string VoucherNumber { get; set; }
        public string UTRNumber { get; set; }
        public string AmountWithWords { get; set; }
        public decimal? TotalAmount { get; set; }
        public string TotalAmountInWords { get; set; }
        //added by skumar
        public Nullable<bool> IsChequePrinted { get; set; }
        public string ChequeContent { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public string Remarks { get; set; }
    }

    public class ChequePrintViewModel
    {
        public int ID { get; set; }
        public string LockID { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public int ChequeNumber { get; set; }
        public DateTime ChequeDate { get; set; }
        public string PartyAccountNumber { get; set; }
        public string PartyName { get; set; }
        public string PartyBankName { get; set; }
        public string PartyBranchName { get; set; }
        public string PartyIFSCCode { get; set; }
        public string AmountInWords { get; set; }
        public decimal? Amount { get; set; }
        public string VoucherNumber { get; set; }
        public string UTRNumber { get; set; }
        public string AmountWithWords { get; set; }
        public decimal? TotalAmount { get; set; }
        public string TotalAmountInWords { get; set; }
        public Nullable<bool> IsChequePrinted { get; set; }
        public string ChequeContent { get; set; }
        public Nullable<System.DateTime> ChequePrintDate { get; set; }
        public string Remarks { get; set; }

        public string ApproverI { get; set; }
        public string ApproverII { get; set; }
    }

    public class RTGSPaymentApiVM
    {
        public int Id { get; set; }
        public string PyVoucherNo { get; set; }
        public DateTime? PyVoucherDate { get; set; }
        public string PartyName { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public decimal? Amount { get; set; }
        public string AmountInWords { get; set; }
        public string ExVoucherList { get; set; }
        public string UTRNo { get; set; }
        public Nullable<DateTime> PaymentDate { get; set; }
        public Nullable<bool> IsPaidByBank { get; set; }
        public string Description { get; set; }       
        public string Remarks { get; set; }
    }

    public class ApiPaymentViewModel
    {
        public int Id { get; set; }
        public string VoucherNo { get; set; }
        public string LockId { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string BankCode { get; set; }
        public string AccountNo { get; set; }
        public int? ChequeNo { get; set; }
        public DateTime ChequeDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public string TotalAmountInWords { get; set; }
        public List<RTGSPaymentApiVM> PartyPaymentList { get; set; }
    }
}
