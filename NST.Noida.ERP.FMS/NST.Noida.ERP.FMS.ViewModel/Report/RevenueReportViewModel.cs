using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class RevenueReportViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> SectorId { get; set; }
        public Nullable<int> BankId { get; set; }
        public Nullable<int> BranchId { get; set; }
        public Nullable<int> ChallanNo { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> UserRefId { get; set; }

        public string Department { get; set; }
        public string ReceiptId { get; set; }
        public string Depositor { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public string BranchName { get; set; }
        public string AccountNo { get; set; }
        public string ChallanId { get; set; }
        public string RecieptHead { get; set; }
        public string ReceiptSubHead { get; set; }
        public string AllotteeName { get; set; }
        public string PropertyNo { get; set; } // combination of sector / block - plotNo
        public string Sector { get; set; }
        public string Block { get; set; }
        public string PLotNo { get; set; }
        public string UserName { get; set; }
        public string PartyCode { get; set; }
        public string GSTNo { get; set; }
        public string CompanyCode { get; set; }
        public string Narration { get; set; }
        public string GSTHeadName { get; set; }
        public string GSTHeadId { get; set; }
        public string PartyName { get; set; }
        public string FinancialYearCode { get; set; }

        public decimal? Amount { get; set; }
        public decimal? AmountPaid { get; set; }
        public decimal? TotalAmount { get; set; }

        public DateTime? DepositDate { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ChallanDate { get; set; }       
    }
}
