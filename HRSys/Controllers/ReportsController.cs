
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.Globalization;
using Microsoft.AspNet.Identity;
using System.Threading.Tasks;
using System.IO;
using HRSys.Models;
using HRSys.BLL;

namespace HRSys.Controllers
{
    [Authorize]

    public class ReportsController : Controller
    {
  

        private dtappsc1_PresentEntities db = new dtappsc1_PresentEntities();
        // GET: Reports
        [Authorize(Roles = "Admin,AdminRerports,GroupReports")]
        public ActionResult Index(BLL.SearchTotalReport SearchReports)
        {
            ViewData["Employee"] = null;
           var IsAdmin = User.IsInRole("Admin");
            var AdminReport = User.IsInRole("AdminRerports");
            int UserId = int.Parse(User.GetEmpId());
                //policy.GetUser().UserId;
            ViewData["Branches"] = db.Fn_Get_Branches(UserId, IsAdmin).ToList().Select(s => new NastedBranch
                {
                    Area_Name = s.Area_Name,
                    Governorate_Name = s.Governorate_Name,
                    Branch_Id = s.Branch_Id.Value,
                    Branch_Name = s.Branch_Name
                    DeparmentList = db.Departments.Where(d => d.Branch_Id == s.Branch_Id && d.Department_InUse == true)
               .Select(c => new DepartmentData { Department_Id = c.Department_Id, Department_Name = c.Department_Name, SectionList = db.Sections.Where(u => u.Department_Id == c.Department_Id && u.Section_InUse == true).ToList() }).ToList()
                }).ToList();
            
         
    
            return View();
        }
        public ActionResult PrintViewToPdf(BLL.SearchDetailReport SearchReports)
        {
            EmpReport process = new EmpReport();
            int UserId = int.Parse(User.GetEmpId());
            SearchReports.EmployeeID = UserId;
            SearchReports.Fdate = DateTime.Now.AddMonths(-1);
            SearchReports.Tdate = DateTime.Now;
            var model = db.Pr_Report_Details(SearchReports.EmployeeID, SearchReports.Fdate, SearchReports.Tdate).OrderBy(x => x.AttendDateNo).ToList();
            CultureInfo arCI = new CultureInfo("ar-SA");


            var FdateH = ConvertDateCalendar(SearchReports.Fdate.Value, "Hijri", "en-US");
            var TdateH = ConvertDateCalendar(SearchReports.Tdate.Value, "Hijri", "en-US");
            if (model.Count > 0)
            {
                process.Report_DetailsList = model;
                process.Report_Total = (from e in model group e by e.EmployeeID into x select new TotalDetails { Percent_Total = x.Sum(m => m.Percent_Total), ShiftHours = x.Sum(m => m.ShiftHours.Value), Percent_Active = x.Sum(m => m.Percent_Active), CountAbsence = x.Count(m => m.IsAbsence.Value), Morning_Delay = x.Count(m => m.ISMorning_Delay.Value), Percent_OnShift = x.Sum(m => m.Percent_OnShift) }).First();


                process.EmpInfo = model.Select(x => new EmpInfo { EmployeeID = x.EmployeeID, Employee_Name = x.Employee_Name, Employee_Number = x.Employee_Number, Fdate = FdateH, Tdate = TdateH }).First();
            }
            else
            {

                process.Report_DetailsList = null;
                process.Report_Details = null;
                process.EmpInfo = db.Employees.Where(x => x.EmployeeID == UserId).Select(x => new EmpInfo { EmployeeID = x.EmployeeID, Employee_Name = x.Employee_Name, Employee_Number = x.Employee_Number, Fdate = FdateH, Tdate = TdateH }).First();
            }
           // var report = new PartialViewAsPdf("DetailReport.cshtml", process);
          //  return new Rotativa.ViewAsPdf("DetailReport", model) { FileName = "TestViewAsPdf.pdf" };
            return View();
        }
        public class ChartData
        {
            public string name { get; set; }
            public decimal? y { get; set; }
        }
        [HttpPost]
        public async Task<ActionResult> ReportMonth()
        {
            var model =  db.Pr_Report_Month().Select(x => new ChartData { name = x.MONTH_Name, y = x.TotalPer }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public async Task<ActionResult> ReportMonthEmp()
        {

            int UserId = int.Parse(User.GetEmpId()); 

            var model = db.Pr_Report_Month_Emp(UserId).Select(x => new ChartData { name = x.MONTH_Name, y = x.TotalPer }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public async Task<ActionResult> ReportArea()
        {
            var model = db.Pr_Report_Areas().Select(x => new ChartData { name = x.Area_Name, y = x.totalPer }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult TotalReport(BLL.SearchTotalReport  SearchReports)
        {
            var IsAdmin = User.IsInRole("Admin");         
            int UserId = int.Parse(User.GetEmpId());
            ViewBag.Fdate = SearchReports.Fdate;
            ViewBag.Tdate = SearchReports.Tdate;
            var model = db.Pr_Report_Total(SearchReports.EmpName, SearchReports.EmpNumber, SearchReports.Department_Id, SearchReports.Fdate, SearchReports.Tdate, UserId, IsAdmin, 0).ToList();
            return View(model);
        }

        public ActionResult TotalReportJson(BLL.SearchTotalReport SearchReports)
        {
            var IsAdmin = User.IsInRole("Admin");
            int UserId = int.Parse(User.GetEmpId());
            ViewBag.Fdate = SearchReports.Fdate;
            ViewBag.Tdate = SearchReports.Tdate;
            var model = db.Pr_Report_Total(SearchReports.EmpName, SearchReports.EmpNumber, SearchReports.Department_Id, SearchReports.Fdate, SearchReports.Tdate, UserId, IsAdmin, 0).Where(x=>( SearchReports.EmpName == null || SearchReports.EmpName.Contains(x.Employee_Name)) && (SearchReports.EmpNumber == null ||x.Employee_Number == SearchReports.EmpNumber)).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
           
        }
        public class Data
        {

            public List<string> Y { get; set; }
            public List<Datalists> Datalists { get; set; }

        }
        public class Datalists
        {
            public string Name { get; set; }
            public List<decimal?> data { get; set; }

        }
        public async Task<ActionResult> ReportMonthDep()
        {
            try
            {
                var modelData = db.Pr_Report_Month_Department().ToList();


                var ModelGreadonli = modelData.Select(o => new { Name = o.Department_Name }).Distinct();
                var ModelGread = modelData.Select(o => new { Name = o.Department_Name, Ndate = o.HMonthName }).Distinct();
                var Modeldate = modelData.Select(o => new { o.HMonthName }).Distinct();

                var Datalist = new Data
                {
                    Y = Modeldate.Select(r => r.HMonthName).ToList()
                    ,
                    Datalists = ModelGreadonli.Select(i => new Datalists
                    {

                        Name = i.Name,


                        data = modelData.Where(m => m.Department_Name == i.Name).Select(y => y.TotalPer).ToList()

                    }).ToList()
                };
                return Json(Datalist, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return null;
            }
        }
        public string ConvertDateCalendar(DateTime DateConv, string Calendar, string DateLangCulture)
        {
            System.Globalization.DateTimeFormatInfo DTFormat;
            DateLangCulture = DateLangCulture.ToLower();
            /// We can't have the hijri date writen in English. We will get a runtime error - LAITH - 11/13/2005 1:01:45 PM -

            if (Calendar == "Hijri" && DateLangCulture.StartsWith("en-"))
            {
                DateLangCulture = "ar-sa";
            }

            /// Set the date time format to the given culture - LAITH - 11/13/2005 1:04:22 PM -
            DTFormat = new System.Globalization.CultureInfo(DateLangCulture, false).DateTimeFormat;

            /// Set the calendar property of the date time format to the given calendar - LAITH - 11/13/2005 1:04:52 PM -
            switch (Calendar)
            {
                case "Hijri":
                    DTFormat.Calendar = new System.Globalization.HijriCalendar();
                    break;

                case "Gregorian":
                    DTFormat.Calendar = new System.Globalization.GregorianCalendar();
                    break;

                default:
                    return "";
            }

            /// We format the date structure to whatever we want - LAITH - 11/13/2005 1:05:39 PM -
            DTFormat.ShortDatePattern = "yyyy-MM-dd";
            return (DateConv.Date.ToString("dd-MM-yyyy", DTFormat));
        }
   
  
        public ActionResult DetailReport(BLL.SearchDetailReport SearchReports)
        {
            EmpReport process = new EmpReport();
            int UserId = int.Parse(User.GetEmpId());
            SearchReports.EmployeeID = UserId;
            SearchReports.Fdate = DateTime.Parse("2019-1-1");
            SearchReports.Tdate = DateTime.Parse("2019-1-22");
            var model = db.Pr_Report_Details(SearchReports.EmployeeID, SearchReports.Fdate, SearchReports.Tdate).OrderBy(x => x.AttendDateNo).ToList();
            CultureInfo arCI = new CultureInfo("ar-SA");


            var FdateH = ConvertDateCalendar(SearchReports.Fdate.Value, "Hijri", "en-US");
            var TdateH = ConvertDateCalendar(SearchReports.Tdate.Value, "Hijri", "en-US");
            if (model.Count > 0)
            {
                process.Report_DetailsList = model;
                process.Report_Total = (from e in model group e by e.EmployeeID into x select new TotalDetails { Percent_Total = x.Sum(m => m.Percent_Total), ShiftHours = x.Sum(m => m.ShiftHours.Value), Percent_Active = x.Sum(m => m.Percent_Active), CountAbsence = x.Count(m => m.IsAbsence.Value), Morning_Delay = x.Count(m => m.ISMorning_Delay.Value), Percent_OnShift = x.Sum(m => m.Percent_OnShift) }).First();

        
                process.EmpInfo = model.Select(x => new EmpInfo { EmployeeID = x.EmployeeID, Employee_Name = x.Employee_Name, Employee_Number = x.Employee_Number, Fdate = FdateH, Tdate = TdateH }).First();
            }
            else
            {

                process.Report_DetailsList = null;
                process.Report_Details = null;
                process.EmpInfo =db.Employees.Where(x=>x.EmployeeID== UserId).Select(x => new EmpInfo { EmployeeID = x.EmployeeID, Employee_Name = x.Employee_Name, Employee_Number = x.Employee_Number, Fdate = FdateH, Tdate = TdateH }).First();
            }
            
             return View(process);
        }
        public ActionResult DetailWithoutLayout()
        {

            return View();
        }
        public ActionResult DetailReportBySelect(BLL.SearchDetailReport SearchReports)
        {
            EmpReport process = new EmpReport();
 

            SearchReports.EmployeeID = SearchReports.EmployeeID;
  
            var model = db.Pr_Report_Details(SearchReports.EmployeeID, SearchReports.Fdate, SearchReports.Tdate).OrderBy(x => x.AttendDateNo).ThenBy(x=>x.AttendDate).ToList();
            CultureInfo arCI = new CultureInfo("ar-SA");


            var FdateH = ConvertDateCalendar(SearchReports.Fdate.Value, "Hijri", "en-US");
            var TdateH = ConvertDateCalendar(SearchReports.Tdate.Value, "Hijri", "en-US");
            if (model.Count > 0)
            {
                process.Report_DetailsList = model.OrderBy(x => x.AttendDateNo).ToList();
                process.Report_Total = (from e in model group e by e.EmployeeID into x select new TotalDetails { Percent_Total = x.Sum(m => m.Percent_Total), ShiftHours = x.Sum(m => m.ShiftHours.Value), Percent_Active = x.Sum(m => m.Percent_Active), CountAbsence = x.Count(m => m.IsAbsence.Value), Morning_Delay = x.Count(m => m.ISMorning_Delay.Value), Percent_OnShift = x.Sum(m => m.Percent_OnShift) }).First();


                process.EmpInfo = model.Select(x => new EmpInfo { EmployeeID = x.EmployeeID, Employee_Name = x.Employee_Name, Employee_Number = x.Employee_Number, Fdate = FdateH, Tdate = TdateH }).First();
            }
            else
            {

                process.Report_DetailsList = null;
                process.Report_Details = null;
                process.EmpInfo = db.Employees.Where(x => x.EmployeeID == SearchReports.EmployeeID).Select(x => new EmpInfo { EmployeeID = x.EmployeeID, Employee_Name = x.Employee_Name, Employee_Number = x.Employee_Number, Fdate = FdateH, Tdate = TdateH }).First();
            }

            return PartialView ("DetailReport", process);
        }
    }
}