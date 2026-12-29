using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ContractBondViewModel
    {
        public int Id { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> PartyId { get; set; }
      
        public string PartyJobNo { get; set; }
        public string ContractBondNo { get; set; }
        public string WorkName { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> ContractBondAmount { get; set; }
        public Nullable<decimal> UptodateAmount { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<System.DateTime> ActualCompletionDate { get; set; }
        public Nullable<System.DateTime> TimeExtension { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> PMS_ProjectId { get; set; }
        public Nullable<int> PMS_OrderId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public string Narration { get; set; }
        //public string InvoiceCode { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public string BondType { get; set; }

        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<int> ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }

        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<int> BillNo { get; set; }

        public string ActionType { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }
}
