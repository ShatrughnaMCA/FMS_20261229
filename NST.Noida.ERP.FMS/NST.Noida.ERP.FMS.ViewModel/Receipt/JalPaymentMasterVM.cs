using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    public class JalPaymentMasterVM
    {
        public int Id { get; set; }
        public string ConsumerNo { get; set; }
        public string ChallanRefNo { get; set; }
        public Nullable<int> JalChallanNo { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public Nullable<int> ERPChallanId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string SectorName { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string BlockName { get; set; }
        public string PlotFlatNo { get; set; }
        public Nullable<decimal> ChallanAmount { get; set; }
        public string Applicant { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string GSTNo { get; set; }
        public Nullable<int> PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> BranchId { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string ChequeOrDDNo { get; set; }
        public Nullable<System.DateTime> DepositDate { get; set; }
        public Nullable<System.DateTime> BillStartDate { get; set; }
        public Nullable<System.DateTime> BillEndDate { get; set; }
        public Nullable<System.DateTime> BillDueDate { get; set; }
        public Nullable<int> ConnectionTypeId { get; set; }
        public string ConnectionType { get; set; }
        public Nullable<int> CategoryId { get; set; }
        public string Category { get; set; }
        public string FlatType { get; set; }
        public bool IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string FinancialYearCode { get; set; }

        public string ReturnType { get; set; }

        public List<JalPayemntMasterTransVM> JalPayemntMasterTransList { get; set; }
    }

    public class JalPayemntMasterTransVM
    {
        public int Id { get; set; }
        public Nullable<int> PaymentRefId { get; set; }
        public Nullable<int> ReceiptHeadId { get; set; }
        public Nullable<int> ReceiptSubheadId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string ReceiptHead { get; set; }
        public string ReceiptSubHead { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public JalPaymentMasterVM JalPaymentMasterVM { get; set; }
    }

    public class USPJalDivisionalReceiptReportVM
    {
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> ReceiptSubHeadId { get; set; }
        public string ReceiptSubHead { get; set; }
        public Nullable<decimal> TotalReceiptAmount { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
    }

    public class USPJalReceiptDetailReportVM
    {
        public int Id { get; set; }
        public string ERPChallanId { get; set; }
        public string JalChallanId { get; set; }
        public Nullable<int> RegistrationId { get; set; }
        public string ConsumerNo { get; set; }
        public string Allottee { get; set; }
        public string Address { get; set; }
        public Nullable<int> SectorId { get; set; }
        public string SectorName { get; set; }
        public Nullable<int> BlockId { get; set; }
        public string BlockName { get; set; }
        public string PlotNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string ConnectionType { get; set; }
        public string BillPeriod { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public string HtmlChallan { get; set; }
        public Nullable<System.DateTime> ReceiptDate { get; set; }
        public string ReceiptId { get; set; }
        public string SourceReferenceNo { get; set; }
        public Nullable<System.DateTime> DepositeDate { get; set; }
        public Nullable<System.DateTime> ClearanceDate { get; set; }
        public Nullable<int> BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string IFSCcode { get; set; }
        public string AccountNo { get; set; }
        public Nullable<decimal> WaterCharges { get; set; }
        public Nullable<decimal> RunningMaintenance { get; set; }
        public Nullable<decimal> Security { get; set; }
        public Nullable<decimal> NDCCharge { get; set; }
        public Nullable<decimal> ConnectionCharge { get; set; }
        public Nullable<decimal> Surcharge { get; set; }
        public Nullable<decimal> CessTax { get; set; }
        public Nullable<decimal> ArrearCharges { get; set; }
        public Nullable<decimal> NameTransferCharge { get; set; }
        public Nullable<decimal> LabourCharges { get; set; }
        public Nullable<decimal> PenaltyCharges { get; set; }
        public Nullable<decimal> OnlinePayment { get; set; }
        public Nullable<decimal> AdministrativeWaterCharges { get; set; }
        public Nullable<decimal> AdministrativeSewerCharges { get; set; }
        public Nullable<decimal> SewerTreatmentPlant { get; set; }
        public Nullable<decimal> InterestOnArrear { get; set; }
        public Nullable<decimal> OtherCredit { get; set; }
        public Nullable<decimal> Rebate { get; set; }
        public Nullable<decimal> MinimumCharges { get; set; }
        public Nullable<decimal> PaidAmountInCurrentFY { get; set; }
        public Nullable<decimal> DisconnectionCharges { get; set; }
        public Nullable<decimal> TempToRegular { get; set; }
        public Nullable<decimal> OtherBalance { get; set; }
        public Nullable<decimal> PlotAreaCharges { get; set; }
        public Nullable<decimal> WaterTankerCharges { get; set; }
    }
}
