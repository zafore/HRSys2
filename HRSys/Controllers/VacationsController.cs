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
    [OutputCache(Duration = 0)]
    [Authorize]
    public class VacationsController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Vacations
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
            return View();
        }
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_LEAVE_worthy(Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        // GET: Vacations/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LEAVE_PROCESS lEAVE_PROCESS = db.LEAVE_PROCESS.Find(id);
            if (lEAVE_PROCESS == null)
            {
                return HttpNotFound();
            }
            return View(lEAVE_PROCESS);
        }

        // GET: Vacations/Create
        public ActionResult Create()
        {
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");
            ViewBag.LEAVE_TYPE_ID = new SelectList(db.LEAVE_TYPE, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME");
            return View();
        }

        // POST: Vacations/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "LEAVE_PROCESS_ID,LEAVE_TYPE_ID,EMPID,START_DATE,END_DATE,CR_USERID,CR_DATE,Is_Return,Return_Date,Return_UserId,Return_Cr_Date,Return_Note,LEAVE_Note,LEAVE_Dayes,Worthy_Days,Remaining_Days")] LEAVE_PROCESS lEAVE_PROCESS)
        {
            if (ModelState.IsValid)
            {
                db.LEAVE_PROCESS.Add(lEAVE_PROCESS);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", lEAVE_PROCESS.EMPID);
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID", lEAVE_PROCESS.LEAVE_PROCESS_ID);
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID", lEAVE_PROCESS.LEAVE_PROCESS_ID);
            ViewBag.LEAVE_TYPE_ID = new SelectList(db.LEAVE_TYPE, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME", lEAVE_PROCESS.LEAVE_TYPE_ID);
            return View(lEAVE_PROCESS);
        }

        // GET: Vacations/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LEAVE_PROCESS lEAVE_PROCESS = db.LEAVE_PROCESS.Find(id);
            if (lEAVE_PROCESS == null)
            {
                return HttpNotFound();
            }
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", lEAVE_PROCESS.EMPID);
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID", lEAVE_PROCESS.LEAVE_PROCESS_ID);
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID", lEAVE_PROCESS.LEAVE_PROCESS_ID);
            ViewBag.LEAVE_TYPE_ID = new SelectList(db.LEAVE_TYPE, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME", lEAVE_PROCESS.LEAVE_TYPE_ID);
            return View(lEAVE_PROCESS);
        }

        // POST: Vacations/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "LEAVE_PROCESS_ID,LEAVE_TYPE_ID,EMPID,START_DATE,END_DATE,CR_USERID,CR_DATE,Is_Return,Return_Date,Return_UserId,Return_Cr_Date,Return_Note,LEAVE_Note,LEAVE_Dayes,Worthy_Days,Remaining_Days")] LEAVE_PROCESS lEAVE_PROCESS)
        {
            if (ModelState.IsValid)
            {
                db.Entry(lEAVE_PROCESS).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", lEAVE_PROCESS.EMPID);
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID", lEAVE_PROCESS.LEAVE_PROCESS_ID);
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID", lEAVE_PROCESS.LEAVE_PROCESS_ID);
            ViewBag.LEAVE_TYPE_ID = new SelectList(db.LEAVE_TYPE, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME", lEAVE_PROCESS.LEAVE_TYPE_ID);
            return View(lEAVE_PROCESS);
        }

        // GET: Vacations/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LEAVE_PROCESS lEAVE_PROCESS = db.LEAVE_PROCESS.Find(id);
            if (lEAVE_PROCESS == null)
            {
                return HttpNotFound();
            }
            return View(lEAVE_PROCESS);
        }

        // POST: Vacations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LEAVE_PROCESS lEAVE_PROCESS = db.LEAVE_PROCESS.Find(id);
            db.LEAVE_PROCESS.Remove(lEAVE_PROCESS);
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
