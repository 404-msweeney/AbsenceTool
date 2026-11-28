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
    public class ARTUser
    {
        public string OID { get; set; }
        public string DName { get; set; }
        public string email { get; set; }
        public string empId { get; set; }
        public string? UnionG { get; set; }
        public string OLoc { get; set; }
    }
}
