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
    public class EMP_RESIGNATIONController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: EMP_RESIGNATION
        public ActionResult Index(int EmpId)
        {
            var eMP_RESIGNATION = db.EMP_RESIGNATION.Where(x=>x.EMPLOYEMENT.EMPID== EmpId).Include(e => e.AttachmentMaster).Include(e => e.EMPLOYEMENT).Include(e => e.Request).ToList();
            ViewBag.AttachmentId = new SelectList(db.AttachmentMasters, "AttachmentId", "Note");
            ViewBag.EMPLOYEMENT = db.EMPLOYEMENTs.Where(e => e.EMPID == EmpId && e.IS_USED==true).First();
            ViewBag.Request_Id = new SelectList(db.Requests, "Request_ID", "Request_ID");
            ViewBag.RESIGNATIONList = eMP_RESIGNATION;
            return View();
        }
        public ActionResult Add()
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
            ViewBag.Employeslist = db.Employes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
        public ActionResult Report()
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
            ViewBag.Employeslist = db.Employes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_current__Salary_sumary(System.DateTime.Now.Month, System.DateTime.Now.Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }

        // GET: EMP_RESIGNATION/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMP_RESIGNATION eMP_RESIGNATION = db.EMP_RESIGNATION.Find(id);
            if (eMP_RESIGNATION == null)
            {
                return HttpNotFound();
            }
            return View(eMP_RESIGNATION);
        }

        // GET: EMP_RESIGNATION/Create
        public ActionResult Create()
        {
            ViewBag.AttachmentId = new SelectList(db.AttachmentMasters, "AttachmentId", "Note");
            ViewBag.EMPLOYEMENT_ID = new SelectList(db.EMPLOYEMENTs, "EMPLOYEMENT_ID", "CR_USERID");
            ViewBag.Request_Id = new SelectList(db.Requests, "Request_ID", "Request_ID");
         
            return View();
        }

        // POST: EMP_RESIGNATION/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult Create([Bind(Include = "EMP_RESIGNATION_ID,EMPLOYEMENT_ID,Resignation_Date,Reason,Cr_date,Cr_UserId,Request_Id,AttachmentId")] EMP_RESIGNATION eMP_RESIGNATION)
        {
            if (ModelState.IsValid)
            {
                db.PrAddEMPRESIGNATION(eMP_RESIGNATION.EMPLOYEMENT_ID, eMP_RESIGNATION.Resignation_Date, eMP_RESIGNATION.Reason,int.Parse(User.GetEmpId()), eMP_RESIGNATION.Request_Id, null);
       
        
            }

            var RESIGNATIONList = db.EMP_RESIGNATION.Where(x => x.EMPLOYEMENT_ID== eMP_RESIGNATION.EMPLOYEMENT_ID).Include(e => e.AttachmentMaster).Include(e => e.EMPLOYEMENT).Include(e => e.Request).ToList();
            ViewBag.AttachmentId = new SelectList(db.AttachmentMasters, "AttachmentId", "Note");
            ViewBag.EMPLOYEMENT = db.EMPLOYEMENTs.Where(e => e.EMPLOYEMENT_ID == eMP_RESIGNATION.EMPLOYEMENT_ID).First();
            ViewBag.Request_Id = new SelectList(db.Requests, "Request_ID", "Request_ID");
            ViewBag.RESIGNATIONList = RESIGNATIONList;
            return PartialView("Index");
        }

        // GET: EMP_RESIGNATION/Edit/5
        public ActionResult Edit(int? id)

        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMP_RESIGNATION eMP_RESIGNATION = db.EMP_RESIGNATION.Find(id);
            if (eMP_RESIGNATION == null)
            {
                return HttpNotFound();
            }
            ViewBag.AttachmentId = new SelectList(db.AttachmentMasters, "AttachmentId", "Note", eMP_RESIGNATION.AttachmentId);
            ViewBag.EMPLOYEMENT_ID = new SelectList(db.EMPLOYEMENTs, "EMPLOYEMENT_ID", "CR_USERID", eMP_RESIGNATION.EMPLOYEMENT_ID);
            ViewBag.Request_Id = new SelectList(db.Requests, "Request_ID", "Request_ID", eMP_RESIGNATION.Request_Id);
            return View(eMP_RESIGNATION);
        }

        // POST: EMP_RESIGNATION/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EMP_RESIGNATION_ID,EMPLOYEMENT_ID,Resignation_Date,Reason,Cr_date,Cr_UserId,Request_Id,AttachmentId")] EMP_RESIGNATION eMP_RESIGNATION)
        {
            if (ModelState.IsValid)
            {
                db.Entry(eMP_RESIGNATION).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.AttachmentId = new SelectList(db.AttachmentMasters, "AttachmentId", "Note", eMP_RESIGNATION.AttachmentId);
            ViewBag.EMPLOYEMENT_ID = new SelectList(db.EMPLOYEMENTs, "EMPLOYEMENT_ID", "CR_USERID", eMP_RESIGNATION.EMPLOYEMENT_ID);
            ViewBag.Request_Id = new SelectList(db.Requests, "Request_ID", "Request_ID", eMP_RESIGNATION.Request_Id);
            return View(eMP_RESIGNATION);
        }

        // GET: EMP_RESIGNATION/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMP_RESIGNATION eMP_RESIGNATION = db.EMP_RESIGNATION.Find(id);
            if (eMP_RESIGNATION == null)
            {
                return HttpNotFound();
            }
            return View(eMP_RESIGNATION);
        }

        // POST: EMP_RESIGNATION/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            EMP_RESIGNATION eMP_RESIGNATION = db.EMP_RESIGNATION.Find(id);
            db.EMP_RESIGNATION.Remove(eMP_RESIGNATION);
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
