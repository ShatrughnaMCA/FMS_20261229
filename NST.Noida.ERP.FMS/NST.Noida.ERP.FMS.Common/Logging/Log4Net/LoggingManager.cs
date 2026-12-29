using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.FMS.Common.Logging.Log4Net
{
    public class LoggingManager
    {
        #region Members

        private static ILogService Logger;
        #endregion
        public static ILogService GetLogInstance()
        {
            if (Logger == null)
            {
                Logger = new LogService();
            }
            return Logger;
        }
    }
}
