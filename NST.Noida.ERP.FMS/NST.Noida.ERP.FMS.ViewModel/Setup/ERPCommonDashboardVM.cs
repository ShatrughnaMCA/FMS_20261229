using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ERPCommonDashboardVM
    {
        public int Department_Id { get; set; }
        public string DepartmentName { get; set; }
        public int TotalGeneratedChallan { get; set; }
        public decimal TotalChallanAmount { get; set; }
        public int TotalPaidChallan { get; set; }
        public decimal TotalPaidChallanAmount { get; set; }
        public int SubDepartmentId { get; set; }
        public string DivisionName { get; set; }
        public int TotalExpenseBooked { get; set; }
        public decimal TotalExpenseBookingAmount { get; set; }
        public int TotalExpensePaid { get; set; }
        public decimal TotalExpensePaidAmount { get; set; }
        public int BankId { get; set; }
        public string BankName { get; set; }
        public int TotalReceipt { get; set; }
        public decimal TotalReceiptAmount { get; set; }
    }

    public class ERPDashboardCommonParameterVM
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ReportType { get; set; }
        public int? DepartmentId { get; set; }
        public int? SubDepartmentId { get; set; }
        public int? WorkCircleId { get; set; }
        public string WorkCircleCode { get; set; }
        public int? BankId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? TaxTypeId { get; set; }
        public int? PartyTypeId { get; set; }
        public string PartyCode { get; set; }
        public string TaxReportType { get; set; }
        public string PaymentMode { get; set; }
        public int? PaymentModeId { get; set; }

    }
}
