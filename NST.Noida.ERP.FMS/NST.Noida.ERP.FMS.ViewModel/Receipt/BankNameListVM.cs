using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NST.Noida.ERP.FMS.ViewModel
{
    public class BankNameListVM
    {
        public int BankId { get; set; }
        public string BankName { get; set; }
        public string BankBranchCode { get; set; }
        public string BankDescription { get; set; }
        public bool? IsActive { get; set; }
        public int? BankLedgerId { get; set; }
    }

    public class BankBranchNameListVM
    {
        public int BankId { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string IFSCcode { get; set; }
        public string BankDescription { get; set; }
        public bool? IsActive { get; set; }
        public string Bank_BranchCode { get; set; }
        public int? BranchLedgerId { get; set; }
        public string AccountNo { get; set; }

    }

    public class PartyNameListVM
    {
        public int PartyId { get; set; }
        public string PartyName { get; set; }       
        public bool IsActive { get; set; }
        public int LedgerId { get; set; }
    }

    public class SectorListVM
    {
        public int SectorId { get; set; }
        public string SectorName { get; set; }
        public bool IsActive { get; set; }
    }

    public class BlockListVM
    {
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public bool IsActive { get; set; }
    }

    public class BankPaymentModeVM
    {
        public int Id { get; set; }
        public string BankCode { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public string PaymentMode { get; set; }
        public string ModeValue { get; set; }
        public string Description { get; set; }
        public Nullable<int> ModeTypeId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }
}