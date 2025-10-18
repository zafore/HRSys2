
using HRSys.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRSys.BLL
{

    public  class SearchTotalReport
    {
        [Display(Name = "الاسم")]
        public string EmpName { get; set; }
        [Display(Name = "رقم")]
        public int? EmpNumber { get; set; }
        [Display(Name = "الادارة")]
        public int Department_Id { get; set; }
        [Display(Name = "التاريخ")]
        public DateTime? Fdate { get; set; }
        [Display(Name = "التاريخ")]
        public DateTime? Tdate { get; set; }
        public int Section_Id { get; set; }
        
    }
    public class SearchDetailReport
    {

        public int EmployeeID { get; set; }
        [Display(Name = "التاريخ")]
        public DateTime? Fdate { get; set; }
        [Display(Name = "التاريخ")]
        public DateTime? Tdate { get; set; }
    }
    public class EmpReport
    {
        public Pr_Report_Details_Result Report_Details { get; set; }
        public  List<Pr_Report_Details_Result> Report_DetailsList { get; set; }
         public TotalDetails Report_Total { get; set; }
        public EmpInfo EmpInfo { get; set; }
    }
    public class TotalDetails
    {
        
        public decimal? Percent_OnShift { get; set; }
        public decimal? Percent_Total { get; set; }
        public int ShiftHours { get; set; }
        public decimal? Percent_Active { get; set; }
        public int? CountAbsence { get; set; }
        public int? Morning_Delay { get; set; }
      
    }
    public class EmpInfo
    {

        public int? EmployeeID { get; set; }
        public string Employee_Name { get; set; }
        public long? Employee_Number { get; set; }

        public string Fdate { get; set; }
   
        public string Tdate { get; set; }

    }



}