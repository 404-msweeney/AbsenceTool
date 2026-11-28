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
    [AttributeUsage(AttributeTargets.Property)]
    public class PartialRequireAttribute : ValidationAttribute
    {
        public PartialRequireAttribute(string RField, string PartialDate)
        {
            rField = RField;
            partialDate = PartialDate;
        }
        private string rField { get; set; }//shiftStart, pDate, arrivalT, departT
        private string partialDate { get; set; }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            bool PartialCheck = (bool)validationContext.ObjectType.GetProperty(partialDate).GetValue(validationContext.ObjectInstance, null);

            string currentFieldValue = value != null ? value as string : string.Empty;

            if (PartialCheck)
            {
                if (string.IsNullOrEmpty(currentFieldValue))
                {
                    return new ValidationResult($"{validationContext.DisplayName} is requied", new[] { validationContext.MemberName });
                }
            }
            
            return ValidationResult.Success;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        public DateGreaterThanAttribute(string order, string dateToCompareToFieldName)
        {
            DateToCompareToFieldName = dateToCompareToFieldName;
            myOrder = order;
        }

        private string myOrder { get; set; }//B Before, A After
        private string DateToCompareToFieldName { get; set; }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime earlierDate = (DateTime)value;

            DateTime laterDate = (DateTime)validationContext.ObjectType.GetProperty(DateToCompareToFieldName).GetValue(validationContext.ObjectInstance, null);
            if (myOrder.Equals("A"))
            {
                if (laterDate.Date >= earlierDate.Date)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult("Start Date is after the End Date.");
                }
            }
            else
            {
                if (laterDate.Date <= earlierDate.Date)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult("Start Date is after the End Date.");
                }
            }

        }
    }

    public class Absence
    {
        public string AbsenceID { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeMail { get; set; }
        public string EmpName { get; set; }
        /*[Required]*/
        public string SupervisorID { get; set; }
        public string AbsCode { get; set; }
        [Required]
        public string AbsCodeDesc { get; set; }
        public int partial { get; set; }//0 or 1
        public string partTypeV { get; set; }
        public bool PartialD { get; set; }
        [DataType(DataType.Date)]
        [DateGreaterThan("A", "endD")]
        public DateTime startD { get; set; }//Full
        [DataType(DataType.Date)]
        [DateGreaterThan("B", "startD")]
        public DateTime endD { get; set; }//Full
        public string shiftStart { get; set; }//Partial
        public DateTime pDate { get; set; }
        public string arrivalT { get; set; }//Partial
        public string departT { get; set; }//Partial
        public string Reason { get; set; }
        public string Status { get; set; }
        string empMail { get; set; }
        public DateTime creDate { get; set; }
        public DateTime adDate { get; set; }
        public string denReason {get; set;}
        public DateTime canDate { get; set; }
        public string canReason { get; set; }
        public string smartID { get; set; }
        public string aNotes { get; set; }
        public string Department { get; set; }
        public string EmployeeLoc { get; set; }
        public float LTMOHours { get; set; }
        public float FHours { get; set; }

    }
}
