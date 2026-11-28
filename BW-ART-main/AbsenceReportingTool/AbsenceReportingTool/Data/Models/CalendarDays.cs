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
    public class CalendarDays
    {
        public DateTime calDate { get; set; }
        public bool calWeekday { get; set; }
        public bool calHoliday { get; set; }
        public bool calPD { get; set; }
        public string calDescript { get; set; }

        public int DaysInRange(DateTime start, DateTime end, List<CalendarDays> OffDays)
        {
            int count = 0;
            foreach (CalendarDays day in OffDays)
            {
                if (day.calDate >= start && day.calDate <= end) { count++; }
            }
            return count;
        }
    }
}
