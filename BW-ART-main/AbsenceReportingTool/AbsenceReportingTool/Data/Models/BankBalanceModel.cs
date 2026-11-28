using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AbsenceReportingTool.Data.Models
{
    public class BankBalanceModel
    {
        public int BBEmpID { get; set; }
        public string BBAbsAccount { get; set; }
        public double BBAlloc { get; set; }
        public double BBPosted { get; set; }
        public double BBAvail { get; set; }
        public string BBDescription { get; set; }

    }
}
