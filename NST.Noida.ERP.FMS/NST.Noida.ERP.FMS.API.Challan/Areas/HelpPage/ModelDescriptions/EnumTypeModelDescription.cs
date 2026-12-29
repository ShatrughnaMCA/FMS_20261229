using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace NST.Noida.ERP.FMS.API.Challan.Areas.HelpPage.ModelDescriptions
{
    public class EnumTypeModelDescription : ModelDescription
    {
        public EnumTypeModelDescription()
        {
            Values = new Collection<EnumValueDescription>();
        }

        public Collection<EnumValueDescription> Values { get; private set; }
    }
}