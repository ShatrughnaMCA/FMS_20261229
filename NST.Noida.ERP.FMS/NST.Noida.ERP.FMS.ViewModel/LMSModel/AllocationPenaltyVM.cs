using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel.LMSModel
{

    
        public class AllocationPenaltyVM
        {
            public int AllocationPenaltyId { get; set; }
            public int AllocationID { get; set; }
            public System.DateTime StartDate { get; set; }
            public System.DateTime EndDate { get; set; }
            public int PenaltyType { get; set; }
            public decimal PenaltyValue { get; set; }
            public decimal TotalArea { get; set; }

            public bool IsVisible { get; set; }
            public bool EnableDD { get; set; }
            public string DataType { get; set; }
            public int PenaltyID { get; set; }

            public string PenaltyTypeName { get; set; }
            public string PenaltyName { get; set; }

            public int? Status { get; set; }
            public int? CreatedBy { get; set; }
            public int? ApproverBy { get; set; }
            public System.DateTime? CreatedDate { get; set; }

        }
    }


