using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AbsenceReportinTool.Data.Models
{
    public class MailSettings
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int Port { get; set; }
        public string FromEmail { get; set; }
        public string Host { get; set; }

        public string EduEmail { get; set; }
        public string IctEmail { get; set; }
        public string ExecEmail { get; set; }
        public string PurchasingEmail { get; set; }
        public string Url { get; set; }
    }
}
