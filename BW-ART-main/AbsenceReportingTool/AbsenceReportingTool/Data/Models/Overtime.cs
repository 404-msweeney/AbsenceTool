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
    public class Overtime
    {
        public int OTID { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeMail { get; set; }
        public string EmpName { get; set; }
        public string OTType { get; set; }
        public DateTime OTDate { get; set; }
        [Required]
        public string OTstartT { get; set; }
        [Required]
        public string OTendT { get; set; }
        [Required]
        [Range(0.001, float.MaxValue, ErrorMessage = "Please enter a value bigger than 0")]
        public float OTHours { get; set; }
        [Required]
        public string OTDescription { get; set; }
        public bool OTSunStat { get; set; }
        public string Status { get; set; }
        public string UpDown { get; set; }

    }
}
