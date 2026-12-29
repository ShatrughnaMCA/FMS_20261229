using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ReceiptIncomeDetailModelVM
    {
        public List<ReceiptHeadVM> DepositHead { get; set; }
        public List<ReceiptSubHeadVM> SubDepositHead { get; set; }
        public List<CategoryHeadVM> CategoryHead { get; set; }
    }

    public partial class ReceiptHeadVM
    {
        public int RECIEPT_CODE { get; set; }
        public string RECIEPT_HEAD_NAME { get; set; }
        public int? HEAD_CODE { get; set; }
        public int? STATUS { get; set; }
        public string USERID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
    }


    public partial class ReceiptSubHeadVM
    {
        public int RECEIPT_SUBHEAD_ID { get; set; }
        public string RECEIPT_SUB_HEAD1 { get; set; }
        public int? RECEIPT_CODE { get; set; }
        public int? STATUS { get; set; }
        public string USERID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public int? GLCode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> AccruedLedgerId { get; set; }
    }

    public partial class CategoryHeadVM
    {
        public int AccountCategoryId { get; set; }
        public string AccountCategoryDescription { get; set; }
        public string LedgerCode { get; set; }
    }

    public class ReceiptIncomeCategorDetailVM
    {
        public List<AccountHeadMasterVM> AccountHeadList { get; set; }
        public List<COALedgerDetailVM> PrimaryAccountHeadList { get; set; }
        public List<COALedgerDetailVM> SecondaryAccountHeadList { get; set; }
        public List<ReceiptSubHeadMstVM> ReceiptSubHeadList { get; set; }
    }
}
