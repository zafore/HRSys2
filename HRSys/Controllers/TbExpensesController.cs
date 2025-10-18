using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HRSys.Models;

namespace HRSys.Controllers
{
    public class TbExpensesController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: TbExpenses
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
            ViewBag.EMPLOYMENT_STATUS_ID = new SelectList(db.EMPSTATUS, "EMPSTATUSID", "EMPSTATUSNAME");
            ViewBag.Employeslist = db.Employes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
        public JsonResult SearchExp (DateTime? Fdate , DateTime? Tdate,String ProjectName, String ProjectCode, string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            if (ProjectName == "")
                ProjectName = null;
            if (ProjectCode == "")
                ProjectCode = null;
            var model = db.PrExpenseReportTotal(Fdate, Tdate, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).OrderBy(x => x.FullName).Where(x=> (ProjectCode==null || x.ProjectCode== ProjectCode) && (ProjectName == null || x.ProjectName.Contains( ProjectName))).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }

        // GET: TbExpenses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TbExpense tbExpense = db.TbExpenses.Find(id);
            if (tbExpense == null)
            {
                return HttpNotFound();
            }
            return View(tbExpense);
        }

        // GET: TbExpenses/Create
        public ActionResult Create()
        {
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID");
            return View();
        }

        // POST: TbExpenses/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ExpenseId,Request_ID")] TbExpense tbExpense)
        {
            if (ModelState.IsValid)
            {
                db.TbExpenses.Add(tbExpense);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID", tbExpense.Request_ID);
            return View(tbExpense);
        }

        // GET: TbExpenses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TbExpense tbExpense = db.TbExpenses.Find(id);
            if (tbExpense == null)
            {
                return HttpNotFound();
            }
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID", tbExpense.Request_ID);
            return View(tbExpense);
        }

        // POST: TbExpenses/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ExpenseId,Request_ID")] TbExpense tbExpense)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbExpense).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID", tbExpense.Request_ID);
            return View(tbExpense);
        }

        // GET: TbExpenses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TbExpense tbExpense = db.TbExpenses.Find(id);
            if (tbExpense == null)
            {
                return HttpNotFound();
            }
            return View(tbExpense);
        }

        // POST: TbExpenses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TbExpense tbExpense = db.TbExpenses.Find(id);
            db.TbExpenses.Remove(tbExpense);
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
