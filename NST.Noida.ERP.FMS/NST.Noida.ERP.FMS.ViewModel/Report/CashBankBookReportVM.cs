
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class CashBankBookReportVM
    {
        public System.DateTime? VDate { get; set; }
        public string VNo { get; set; }
        public int GlCode { get; set; }
        public string PartyName { get; set; }
        public string AccountHead { get; set; }
        public string AccountDescription { get; set; }
        public decimal? Opening { get; set; }
        public decimal? Receive { get; set; }
        public decimal? Payment { get; set; }
        public decimal Balance { get; set; }
    }
}
