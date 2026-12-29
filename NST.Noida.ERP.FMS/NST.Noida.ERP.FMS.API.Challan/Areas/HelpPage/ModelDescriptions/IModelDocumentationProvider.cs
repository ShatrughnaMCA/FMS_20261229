using System;
using System.Reflection;

namespace NST.Noida.ERP.FMS.API.Challan.Areas.HelpPage.ModelDescriptions
{
    public interface IModelDocumentationProvider
    {
        string GetDocumentation(MemberInfo member);

        string GetDocumentation(Type type);
    }
}