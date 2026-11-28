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
    public class Flex
    {
        public int FXID { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeMail { get; set; }
        public string EmpName { get; set; }
        [Required]
        public float FlexHours { get; set; }
        public string Description { get; set; }
        public DateTime CreateDate { get; set; }
        public string Status { get; set; }
        public string denReason { get; set; }

    }
}

