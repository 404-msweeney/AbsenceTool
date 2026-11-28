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
    public class AbsCodeModel
    {
        public string Code { get; set; }
        public string Descript { get; set; }
        public string Approval { get; set; }
        public string Department { get; set; }
    }
}
