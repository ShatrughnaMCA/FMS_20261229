using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    
    public class DropDownVM
    {
        public int Id { get; set; }
        public int RefId { get; set; }
        public int TypeId { get; set; }
        public int LedgerId { get; set; }
        public int WorkCodeId { get; set; }
        public string Text { get; set; }
        public string Value { get; set; }
        public decimal EmpId { get; set; }
        public string Type { get; set; }
        public string ActionType { get; set; }
        public string FilterType { get; set; }
        public string ReturnType { get; set; }
        public string PayType { get; set; }
        public bool IsDivisionExist { get; set; }
        public bool? IsGSTApplied { get; set; }
    }

    public class DropDownListVM
    {
        public int Id { get; set; }
        public int RefId { get; set; }
        public int TypeId { get; set; }
        public int LedgerId { get; set; }
        public int WorkCodeId { get; set; }
        public string Text { get; set; }
        public string Value { get; set; }
        public string RefCode { get; set; }
        public decimal EmpId { get; set; }
        public string Type { get; set; }
        public string RefType { get; set; }
        public string ActionType { get; set; }
        public string FilterType { get; set; }
        public string ReturnType { get; set; }
        public string PayType { get; set; }
        public bool IsRegistrationId { get; set; }
        public bool IsDivisionExist { get; set; }
        public bool? IsGSTApplied { get; set; }
        public bool? IsNGT { get; set; }
        public bool? IsChallanAccount { get; set; }
        public bool? IsOnline { get; set; }
        public bool? IsOffline { get; set; }
    }
}
