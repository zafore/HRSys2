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

namespace HRSys.Controllers
{
    [OutputCache(Duration = 0)]
    [Authorize]
    public class SalaryController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Salary
        public ActionResult Index()
        {
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
           //var sALARY_PROCESS = db.SALARY_PROCESS.Include(s => s.SALARY_PROCESS_TYPE);
            return View();
        }
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_current__Salary_sumary(System.DateTime.Now.Month, System.DateTime.Now.Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        public ActionResult SalaryConfirm(int? Month,int? Year)
        {
            if(Month ==null)
            {
                Month = System.DateTime.Now.Month;
                Year = System.DateTime.Now.Year;
            }
            ViewBag.Month = Month;
            ViewBag.Year = Year;
            var model = db.Pr_GetcurrentSalarysumaryTotal(Month, Year, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1).FirstOrDefault();
            ViewBag.IsConfirm = db.SALARY_PROCESS.Where(x => x.Month == Month && x.Year == Year).Any();
            return View(model);
        }
        public PartialViewResult CofirmSalary(int Month, int Year)
        {
            int EmployeId = int.Parse(User.GetEmpId());
            var check=   db.SALARY_PROCESS.Where(x => x.Month == Month && x.Year == Year).Any();
            if(check==false)
            {
                SALARY_PROCESS Smodel = new SALARY_PROCESS();
                Smodel.Cr_Date = DateTime.Now;
                Smodel.Cr_EmpId = EmployeId;
                Smodel.Month = Month;
                Smodel.Year = Year;
                db.SALARY_PROCESS.Add(Smodel);
                db.SaveChanges();
                db.Pr_GetcurrentSalary_DetailsForConfirm(Month, Year, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1, Smodel.SALARY_PROCESS_ID);

            }
            if (Month == null)
            {
                Month = System.DateTime.Now.Month;
                Year = System.DateTime.Now.Year;
            }
            ViewBag.Month = Month;
            ViewBag.Year = Year;
            var model = db.Pr_GetcurrentSalarysumaryTotal(Month, Year, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1).FirstOrDefault();
            ViewBag.IsConfirm = db.SALARY_PROCESS.Where(x => x.Month == Month && x.Year == Year).Any();
            return PartialView("SalaryConfirm", model);
        }

        public JsonResult  SalaryToConfirmJson(int Month,int Year, string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {

            var SalaryProcess = db.SALARY_PROCESS.Where(x => x.Month == Month && x.Year == Year).Any();
            if (SalaryProcess == false)
            {
                var model = db.Pr_Get_current__Salary_sumary(Month, Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, 1).ToList();
                var Dep = model.Select(x => new { x.DEPT_ID, x.DEPT_NAME }).Distinct();
                var Detail = db.Pr_Get_current__Salary_Details(Month, Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, 1).ToList();
                var Salary = Dep.Select(d => new
                {
                    d.DEPT_ID,
                    d.DEPT_NAME,
                    salaryInfo = model.Where(x => x.DEPT_ID == d.DEPT_ID).Select(x => new
                    {
                        x.ACNO,
                        x.age,
                        x.BIRTHDATE,
                        x.BLOODTYPE,
                        x.BLOODTYPEID,
                        x.CompId,
                        x.CRDATE,
                        x.Credit,
                        x.debit,
                        x.DEPT_ID,
                        x.DEPT_NAME,
                        x.DIVISIONID,
                        x.EMAILADDRESS,
                        x.EMPID,
                        x.EMPLOYEE_NO,
                        x.EMPLOYEMENT_ID,
                        x.EMPLOYMENT_DATE,
                        x.EMPLOYMENT_STATUS_ID,
                        x.EMPSTATUSNAME,
                        x.FIRSTNAME,
                        x.GENDER_ID,
                        x.GENDER_Name,
                        x.GENDER_Name_ar,
                        x.HEAD_OF_OFFICE,
                        x.IS_USED,
                        x.JOB_DESCRIPTION,
                        x.JOB_DESCRIPTION_ID,
                        x.JOB_TITLE,
                        x.LASTNAME,
                        x.MIDDLENAME,
                        x.MINISTRYCARDNO,
                        x.MINISTRYCARDNO_Expire,
                        x.MINISTRYCARDNO_From,
                        x.MINISTRYCARDTYPE_Id,
                        x.MINISTRYCARDTYPE_Name,
                        x.Nationality_Id,
                        x.Nationality_Name,
                        x.PHOTO,
                        x.Relative_Person_One_Name,
                        x.Relative_Person_One_Tel,
                        x.Relative_Person_Two_Name,
                        x.Relative_Person_Two_Tel,
                        x.TELEPHONE,
                        x.Total,
                        x.UserId,
                        details = Detail.Where(sd => sd.EMPID == x.EMPID).Select(sd => new { sd.Credit, sd.debit, sd.ActionName }).ToList()




                    }).ToList()
                }).ToList();
                return Json(new { Salary, Satatus = 1 }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { Satatus = 0 }, JsonRequestBehavior.AllowGet);

            }


        }
        // GET: Salary/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            if (sALARY_PROCESS == null)
            {
                return HttpNotFound();
            }
            return View(sALARY_PROCESS);
        }

        // GET: Salary/Create
        public ActionResult Create()
        {
            ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME");
            return View();
        }

        public ActionResult SalaryType()
        {

            return View();
        }

        // POST: Salary/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "SALARY_PROCESS_ID,SALARY_PROCESS_TYPE_ID,DEBIT,MONTHLE,FOR_MONTH,FOR_YEAR,CREATED_DATE,CREATED_USERID,UPDATE_DATE,UPDATE_USERID,CREDIT,IS_ACTIVE,DESCRIPTION")] SALARY_PROCESS sALARY_PROCESS)
        {
            if (ModelState.IsValid)
            {
                db.SALARY_PROCESS.Add(sALARY_PROCESS);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            //ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME", sALARY_PROCESS.SALARY_PROCESS_TYPE_ID);
            return View(sALARY_PROCESS);
        }

        // GET: Salary/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            if (sALARY_PROCESS == null)
            {
                return HttpNotFound();
            }
            //ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME", sALARY_PROCESS.SALARY_PROCESS_TYPE_ID);
            return View(sALARY_PROCESS);
        }

        // POST: Salary/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "SALARY_PROCESS_ID,SALARY_PROCESS_TYPE_ID,DEBIT,MONTHLE,FOR_MONTH,FOR_YEAR,CREATED_DATE,CREATED_USERID,UPDATE_DATE,UPDATE_USERID,CREDIT,IS_ACTIVE,DESCRIPTION")] SALARY_PROCESS sALARY_PROCESS)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sALARY_PROCESS).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME", sALARY_PROCESS.SALARY_PROCESS_TYPE_ID);
            return View(sALARY_PROCESS);
        }

        // GET: Salary/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            if (sALARY_PROCESS == null)
            {
                return HttpNotFound();
            }
            return View(sALARY_PROCESS);
        }

        // POST: Salary/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            db.SALARY_PROCESS.Remove(sALARY_PROCESS);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
