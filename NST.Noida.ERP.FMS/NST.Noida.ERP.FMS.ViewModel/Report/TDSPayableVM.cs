
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class TDSPayableVM
    {
        public string SectionName { get; set; }
        public string PANNo { get; set; }
        public string PartyTypeName { get; set; }
        public string PartyName { get; set; }
        public System.DateTime? VoucherDate { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? TDSAmount { get; set; }
    }
}