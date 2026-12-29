using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.ViewModel
{
    //public class MasterDataConfigVM
    //{
    //    public int config_Id { get; set; }
    //    public string config_MasterDataId { get; set; }
    //    public string config_MasterDataTypeName { get; set; }
    //    public string config_MasterDataValue { get; set; }
    //    public Nullable<System.DateTime> config_SytemCreatedDate { get; set; }
    //    public Nullable<System.DateTime> config_LastModifiedDate { get; set; }
    //    public string config_AddedBy { get; set; }
    //    public string config_UpdatedBy { get; set; }
    //    public string Config_FieldDataType { get; set; }
    //}

    public class PMSConfigurationVM
    {
        public int Id { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public string ConfigType { get; set; }
        public string ConfigValue { get; set; }
        public Nullable<int> ConfigRefId { get; set; }
        public string ConfigRefType { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
}
