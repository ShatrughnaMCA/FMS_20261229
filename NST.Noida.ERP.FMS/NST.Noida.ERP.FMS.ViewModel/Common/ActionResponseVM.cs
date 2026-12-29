
namespace NST.Noida.ERP.FMS.ViewModel
{
    public class ActionResponseVM
    {
        public int? Id { get; set; }
        public int? TypeId { get; set; }
        public int? StatusId { get; set; }
        public int? StatusCode { get; set; }
        public int? ResponseId { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string ChallanNo { get; set; }
        public string Content { get; set; }
        public string Response { get; set; }
        public string ReturnType { get; set; }
        public string PaymentMode { get; set; }
    }
    
    public class ResponseViewModel
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public int? StatusCode { get; set; }
        public int? ResponseId { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string ChallanNo { get; set; }
        public string Content { get; set; }
        public string Response { get; set; }
    }
}
