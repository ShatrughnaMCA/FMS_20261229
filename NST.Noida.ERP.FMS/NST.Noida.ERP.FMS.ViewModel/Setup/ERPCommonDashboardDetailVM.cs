using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ERPCommonDashboardDetailVM
    {
        public int Challan_Id { get; set; }
        public string ChallanNo { get; set; }
        public int Rid { get; set; }
        public string Allottee { get; set; }
        public string BankName { get; set; }
        public string ChallanCreateDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Challan_Status { get; set; }
        public string DepartmentName { get; set; }
        public int ReceiptIncomeId { get; set; }
        public string ReceiptVoucherNo { get; set; }
        public string ReceiptVoucherDate { get; set; }
        public string ReceiptDepositeDate { get; set; }
        public string ReceiptClearanceDate { get; set; }
        public string PaymentMode { get; set; }
        public int ExVoucherCode { get; set; }
        public string EXVoucherNumber { get; set; }
        public string ExVoucherDate { get; set; }
        public string DivisionName { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal NetPayable { get; set; }
        public int PYVoucherCode { get; set; }
        public string PYVouchernumber { get; set; }
        public string PYVoucherDate { get; set; }
        public string PyVstatus { get; set; }
        public string ExVstatus { get; set; }
    }
}
