using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic.FileIO;
using System.Xml;

namespace AbsenceReportingTool.Data.Models
{

    public class CVACX
    {
        public string EmployeeID { get; set; }
        public string EmpName { get; set; }
        public string Alloc { get; set; }
        public string Used { get; set; }
        public string Avail { get; set; }
        public string VACXAmount { get; set; }
    }
}
