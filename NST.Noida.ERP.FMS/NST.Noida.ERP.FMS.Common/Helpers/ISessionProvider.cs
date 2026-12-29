using NST.Noida.ERP.FMS.ViewModel.User;

namespace NST.Noida.ERP.FMS.Common.Helpers
{
    public interface ISessionProvider
    {
        CurrentUserDetail SessionCurrentUserDetail { get; set; }

        void RemoveSession();
    }
}