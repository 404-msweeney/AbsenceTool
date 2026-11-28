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
    public class UserDepartment
    {
        public string DID { get; set; }
        public string DName { get; set; }
        public string DGID { get; set; }
        public string DSup { get; set; }
        public string DAssist { get; set; }
        public string DSupTwo { get; set; }
        public int DNoG { get; set; }
    }
}
