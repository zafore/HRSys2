using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HRSys.Models;
using Microsoft.AspNet.Identity;
using System.Threading.Tasks;

namespace HRSys.Controllers
{
    [OutputCache(Duration = 0)]
    [Authorize]
    public class DashboardController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        private dtappsc1_PresentEntities dbAttend = new dtappsc1_PresentEntities();

        public ActionResult Index()
        {
            var model = db.PrDashboardHeader().FirstOrDefault();
            return View(model);
  
        }
        public ActionResult DirectManager(int? ManagerId)
        {
            if (ManagerId == null)
               ManagerId = int.Parse(User.GetEmpId());
              // ManagerId = 30;
                var model = db.PrDirectManagerEmps(ManagerId).ToList();
            ViewBag.managerId = ManagerId;
            ViewBag.FDate = DateTime.Now.AddYears(-1);
            ViewBag.TDate = DateTime.Now;
            return View(model);
        }
        public ActionResult MyDashboard()
        {

           var EmpId = int.Parse(User.GetEmpId());

            ViewBag.FDate = DateTime.Now.AddMonths(-1);
                ViewBag.TDate = DateTime.Now;

            
       
             
            var model = db.Pr_Get_LEAVE_worthy(null, null, null, null, null, null, null, null, null, null, null, null, EmpId, null, null, null, null).First();
            ViewBag.EmpId = EmpId;
            ViewData["Header"] = dbAttend.Pr_Report_Emp_Header(EmpId).FirstOrDefault();
            return View(model);
        }

        public PartialViewResult EmpLateDays(int? EmpId, DateTime? Fdate, DateTime? Tdate)
        {
            if(Fdate ==null)
            {
                Fdate = DateTime.Now.AddMonths(-1);
                Tdate = DateTime.Now;
            }
            var model = dbAttend.PrReportEmpLate(EmpId, Fdate, Tdate).ToList();
            return PartialView(model);
        }
        public PartialViewResult EmpAbsence(int? EmpId, DateTime? Fdate, DateTime? Tdate)
        {
            if (Fdate == null)
            {
                Fdate = DateTime.Now.AddMonths(-1);
                Tdate = DateTime.Now;
            }
            var model = dbAttend.PrReportEmpAbsence(EmpId, Fdate, Tdate).ToList();
            return PartialView(model);
        }
        public PartialViewResult EmpDetails(int? EmpId, DateTime? Fdate, DateTime? Tdate)
        {
            if (Fdate == null)
            {
                Fdate = DateTime.Now.AddMonths(-1);
                Tdate = DateTime.Now;
            }
            var model = dbAttend.Pr_Report_Details(EmpId, Fdate, Tdate).ToList();
            return PartialView(model);
        }
        public PartialViewResult _EmployeesAbsantDays(int? DepId ,DateTime? Fdate, DateTime? Tdate)
        {
            if (Fdate == null)
            {
                Fdate = DateTime.Now.AddMonths(-1);
                Tdate = DateTime.Now;
            }
            if (DepId == null)
                DepId = 0;
            var model = dbAttend.PrReportAbsantDays(DepId, Fdate, Tdate).ToList();
            return PartialView(model);
        }
        public PartialViewResult _EmployeesLate(int? DepId, DateTime? Fdate, DateTime? Tdate)
        {
            if (Fdate == null)
            {
                Fdate = DateTime.Now.AddMonths(-1);
                Tdate = DateTime.Now;
            }
            if (DepId == null)
                DepId = 0;
            var model = dbAttend.PrReportLateDays(DepId, Fdate, Tdate).ToList();
            return PartialView(model);
        }
        // GET: EMPLOYEMENTs
        public JsonResult DepCount()
        {
            var model = db.Pr_Get_Department_Count().Select(x=> new { name = x.DEPT_NAME, y = x.countEmp,id=x.ID }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EmpNationalities()
        {
            var model = db.PrGetEmpNationalities().Select(x => new { name = x.Nationality_Name, y = x.NationalityCount, Nationality_Id=x.Nationality_Id }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public PartialViewResult _EmpNationalDetail(int Nationality_Id)
        {
            var model = db.PrGetEmpNationaleDetail(Nationality_Id).ToList();
            ViewBag.EmpNatonal = model;
            return PartialView();
        }
        public JsonResult DepSalarys()
        {
            var model = db.PrTotalSalaryByDep().Select(x => new { name = x.Department_Name_Eng, y = x.Pers, Privilege_AMOUNT= x.Privilege_AMOUNT,id=x.id, DEPT_ID=x.DEPT_ID  }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public PartialViewResult _EmpSalary(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_current__Salary_sumary(System.DateTime.Now.Month, System.DateTime.Now.Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            ViewBag.SalaryDetail = model;
            return PartialView();

        }
        public JsonResult Ages()
        {
            var model = db.PrAgePer().Select(x => new { name = x.AgeRange, y = x.pers,count=x.CountAge }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ReportDeparmentDashboard()

        {
            var modelData = db.PrGetDeparmentDashboard().ToList();
            var ModelGreadonli = modelData.Select(o => new { Name = o.TypeName }).Distinct();
            var ModelGread = modelData.Select(o => new { Name = o.TypeName, Ndate = o.Department_Name_Eng }).Distinct();
            var Modeldate = modelData.Select(o => new { o.Department_Name_Eng }).Distinct();

            var Datalist = new Data
            {
                Y = Modeldate.Select(r => r.Department_Name_Eng).ToList()
                ,
                Datalists = ModelGreadonli.Select(i => new Datalists
                {

                    Name = i.Name,


                    data = modelData.Where(m => m.TypeName == i.Name).Select(y => y.DepCount.Value).ToList()




                }).ToList()
            };
            return Json(Datalist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AttendDashboard()
        {
            ViewData["Department"] = dbAttend.Pr_Report_Department().ToList();
            ViewData["Header"] = dbAttend.Pr_Report_Header().First();
            return View();

        }

        public ActionResult EmpDashBoard(int? EmpId, int? year, int? Month)
        {
            if (year != null)
            {
                DateTime FDate = new DateTime(year.Value, Month.Value, 1);
                DateTime TDate = new DateTime(year.Value, Month.Value, DateTime.DaysInMonth(year.Value, Month.Value));
                ViewBag.FDate = FDate;
                ViewBag.TDate = TDate;

            }
            else
            {
                ViewBag.FDate = DateTime.Now.AddMonths(-1);
                ViewBag.TDate = DateTime.Now;

            }
            if (EmpId == null)
                EmpId = int.Parse( User.GetEmpId());
            var model = db.Pr_Get_LEAVE_worthy(null, null, null, null, null, null, null, null, null, null, null, null, EmpId, null, null, null, null).First();
            ViewBag.EmpId = EmpId;
            ViewData["Header"] = dbAttend.Pr_Report_Emp_Header(EmpId).First();
            return View(model);
        }
        [HttpPost]
        public async Task<ActionResult> ReportMonth()
        {
            var model = dbAttend.Pr_Report_Month().Select(x => new { name = x.MONTH_Name, y = x.TotalPer, year= x.yearNumber, monthint=x.monthint }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public async Task<ActionResult> ReportArea()
        {
            var model = dbAttend.Pr_Report_Department().Select(x => new { name = x.Department_Name, y = x.TotalPer,DepId = x.Department_Id }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult EmpMonth(int? EmpId,DateTime? FDate, DateTime? TDate, int? DepId)
        {
            if (FDate == null)
                FDate = DateTime.Now.AddMonths(-6);
            if (TDate == null)
                TDate = DateTime.Now;
            if (EmpId == null)
                EmpId = int.Parse(User.GetEmpId());
            var model = dbAttend.Pr_Report_Month_Emp( FDate, TDate, EmpId).Select(x => new { name = x.MONTH_Name, y = x.TotalPer }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public PartialViewResult ReportMonthForDeps(int? year, int? Month,int? DepId)
        {
            //ViewData["Department"] = dbAttend.Pr_Report_Department().ToList();
            ViewData["Header"] = dbAttend.Pr_Report_Dep_Header(DepId).First();
            if (year != null)
            {
                DateTime FDate = new DateTime(year.Value, Month.Value, 1);
                DateTime TDate = new DateTime(year.Value, Month.Value, DateTime.DaysInMonth(year.Value, Month.Value));
                ViewBag.FDate = FDate;
                ViewBag.TDate = TDate;

            }
            else
            {
                ViewBag.FDate = DateTime.Now.AddYears(-1) ;
                ViewBag.TDate = DateTime.Now;
               
            }
            ViewBag.DepId = DepId;
            return PartialView();
        }

        public PartialViewResult ReportForAllDeps(int? year, int? Month, int? DepId)
        {

            if (year != null)
            {
                DateTime FDate = new DateTime(year.Value, Month.Value, 1);
                DateTime TDate = new DateTime(year.Value, Month.Value, DateTime.DaysInMonth(year.Value, Month.Value));
                ViewBag.FDate = FDate;
                ViewBag.TDate = TDate;

            }
            else
            {
                ViewBag.FDate = DateTime.Now.AddYears(-1);
                ViewBag.TDate = DateTime.Now;

            }
            ViewBag.DepId = DepId;
            return PartialView();
        }
        public JsonResult ReportMonthForManagerEmp(DateTime? FDate, DateTime? TDate, int? managerId)
        {
            var modelData = dbAttend.Pr_ReportManagerMonthForEmp(FDate, TDate, managerId).ToList();
            var ModelGreadonli = modelData.Select(o => new { Name = o.MONTH_Name }).Distinct();
            var ModelGread = modelData.Select(o => new { Name = o.MONTH_Name, Ndate = o.EmpName }).Distinct();
            var Modeldate = modelData.Select(o => new { o.EmpName }).Distinct();

            var Datalist = new Data
            {
                Y = Modeldate.Select(r => r.EmpName).ToList()
                ,
                Datalists = ModelGreadonli.Select(i => new Datalists
                {

                    Name = i.Name,


                    dataNew = modelData.Where(m => m.MONTH_Name == i.Name).Select(y => new DataDetails { y = y.TotalPer.Value, name = y.EmpName, month = y.monthint.Value, year = y.yearNumber, id = y.EmployeeID.Value }).ToList()



                }).ToList()
            };
            return Json(Datalist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ReportMonthForEmp(DateTime? FDate, DateTime? TDate, int? DepId)
        {
            var modelData = dbAttend.Pr_Report_MonthForEmp(FDate, TDate, DepId).ToList();
            var ModelGreadonli = modelData.Select(o => new { Name = o.MONTH_Name }).Distinct();
            var ModelGread = modelData.Select(o => new { Name = o.MONTH_Name, Ndate = o.EmpName }).Distinct();
            var Modeldate = modelData.Select(o => new { o.EmpName }).Distinct();

            var Datalist = new Data
            {
                Y = Modeldate.Select(r => r.EmpName).ToList()
                ,
                Datalists = ModelGreadonli.Select(i => new Datalists
                {

                    Name = i.Name,


                    dataNew = modelData.Where(m => m.MONTH_Name == i.Name).Select(y => new DataDetails {y=  y.TotalPer.Value ,name=y.EmpName,month=y.monthint.Value,year=y.yearNumber,id=y.EmployeeID.Value}).ToList()



                }).ToList()
            };
            return Json(Datalist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ReportDeparmentMonth(DateTime? FDate, DateTime? TDate,int? DepId)

        {
          
            var modelData = dbAttend.Pr_Report_MonthForDeps(FDate, TDate, DepId).ToList();
            var ModelGreadonli = modelData.Select(o => new { Name = o.MONTH_Name }).Distinct();
            var ModelGread = modelData.Select(o => new { Name = o.MONTH_Name, Ndate = o.Department_Name_Eng }).Distinct();
            var Modeldate = modelData.Select(o => new { o.Department_Name_Eng }).Distinct();

            var Datalist = new Data
            {
                Y = Modeldate.Select(r => r.Department_Name_Eng).ToList(),
               
                
                Datalists = ModelGreadonli.Select(i => new Datalists
                {

                    Name = i.Name,


                    data = modelData.Where(m => m.MONTH_Name == i.Name).Select(y => y.TotalPer.Value).ToList()




                }).ToList()
            };
            return Json(Datalist, JsonRequestBehavior.AllowGet);
        }

        public class Data
        {

            public List<string> Y { get; set; }
            public List<Datalists> Datalists { get; set; }

        }
        public class Datalists
        {
            public List<int> id { get; set; }
            public List<int> year { get; set; }
            public List<int> month { get; set; }
            public string Name { get; set; }
            public List<int> data { get; set; }
            public List<DataDetails> dataNew { get; set; }
        }
        public class DataDetails
        {
            public int id { get; set; }
            public string year { get; set; }
            public int month { get; set; }
            public string name { get; set; }
            public int y { get; set; }
        }


        public class DataD
        {

            public List<string> Y { get; set; }
            public List<Datalistsd> DatalistsD { get; set; }

        }
        public class Datalistsd
        {
            public int id { get; set; }
            public string Name { get; set; }
            public List<decimal> data { get; set; }

        }

        //public ActionResult EmpDashboard()
        //{

           
        //    string id = User.Identity.Name;
        //    int UserId = int.Parse( User.GetEmpId());
        //    var Emp = db.Employes.Where(x => x.Employe_Id == UserId).FirstOrDefault();
        //    ViewBag.Name = Emp.FIRSTNAME+' '+ Emp.FIRSTNAME;
        //    ViewBag.Employee_Number = Emp.EMPLOYEE_NO;
        //    ViewData["Header"] = dbAttend.Pr_Report_Header_Emp(UserId).FirstOrDefault();

        //    return View();
        //}
    }
}
