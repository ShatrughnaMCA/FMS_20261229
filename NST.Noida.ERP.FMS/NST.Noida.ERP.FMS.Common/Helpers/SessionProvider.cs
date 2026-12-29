using NST.Noida.ERP.FMS.ViewModel.User;

namespace NST.Noida.ERP.FMS.Common.Helpers
{
    public class SessionProvider : ISessionProvider
    {
        private const string sessionKey = "CurrentUserDetail";

        public CurrentUserDetail SessionCurrentUserDetail
        {
            get { return SessionHelper.Get<CurrentUserDetail>(sessionKey); }
            set { SessionHelper.Save(sessionKey, value); }
        }

        public void RemoveSession()
        {
            SessionHelper.Remove(sessionKey);
        }
    }
}
