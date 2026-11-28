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
    public class AbsenceHRP
    {
        public string EmployeeID { get; set; }
        public string AbsCode { get; set; }
        public DateTime startD { get; set; }
        public DateTime endD { get; set; }
    }
}
