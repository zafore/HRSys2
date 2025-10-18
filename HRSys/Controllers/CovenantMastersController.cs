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
    public class CovenantMastersController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: CovenantMasters
        public ActionResult Index(int EmpId)
        {
            ViewBag.CovenantToEmp = new SelectList(db.Employes.Where(x=>x.Employe_Id== EmpId), "Employe_Id", "FIRSTNAME");
            ViewBag.CovenantTypeId = new SelectList(db.CovenantTypes, "CovenantTypeId", "CovenantTypeName");
            ViewBag.CurrencyId = new SelectList(db.CURRENCies, "CURRENCY_ID", "CUR_NAME");
            ViewBag.covenantMasterList = db.CovenantMasters.Where(x=>x.CovenantToEmp== EmpId).Include(c => c.Employe).Include(c => c.Employe1).Include(c => c.CovenantType).Include(c => c.CURRENCY).ToList();
            return View();
        }
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_current__Salary_sumary(System.DateTime.Now.Month, System.DateTime.Now.Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        public PartialViewResult List(int EmpId)
        {
            ViewBag.covenantMasterList = db.CovenantMasters.Where(x => x.CovenantToEmp == EmpId).Include(c => c.Employe).Include(c => c.Employe1).Include(c => c.CovenantType).Include(c => c.CURRENCY).ToList();
            return PartialView();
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

        // GET: CovenantMasters/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CovenantMaster covenantMaster = db.CovenantMasters.Find(id);
            if (covenantMaster == null)
            {
                return HttpNotFound();
            }
            return View(covenantMaster);
        }

        // GET: CovenantMasters/Create
        public ActionResult Create()
        {
            ViewBag.CovenantToEmp = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.CrEmpId = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.CovenantTypeId = new SelectList(db.CovenantTypes, "CovenantTypeId", "CovenantTypeName");
            ViewBag.CurrencyId = new SelectList(db.CURRENCies, "CURRENCY_ID", "CUR_NAME");
            return View();
        }

        // POST: CovenantMasters/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CovenantMasterId,CovenantTypeId,CovenantName,ReceivedDate,ReturnDate,IsReturn,Cashvalue,ItemCount,CovenantToEmp,CrDate,CrEmpId,CovenantNote,ReturnNote,ItemSerialNo,CurrencyId")] CovenantMaster covenantMaster)
        {
            if (ModelState.IsValid)
            {
                covenantMaster.CrDate = System.DateTime.Now;
                covenantMaster.CrEmpId = int.Parse(User.GetEmpId());
                db.CovenantMasters.Add(covenantMaster);
                db.SaveChanges();
           
            }
            ViewBag.CovenantToEmp = new SelectList(db.Employes.Where(x => x.Employe_Id == covenantMaster.CovenantToEmp), "Employe_Id", "FIRSTNAME");
            ViewBag.CovenantTypeId = new SelectList(db.CovenantTypes, "CovenantTypeId", "CovenantTypeName");
            ViewBag.CurrencyId = new SelectList(db.CURRENCies, "CURRENCY_ID", "CUR_NAME");
            ViewBag.covenantMasterList = db.CovenantMasters.Where(x => x.CovenantToEmp == covenantMaster.CovenantToEmp).Include(c => c.Employe).Include(c => c.Employe1).Include(c => c.CovenantType).Include(c => c.CURRENCY).ToList();

            return PartialView("Index");
          
        }
         
        // GET: CovenantMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CovenantMaster covenantMaster = db.CovenantMasters.Find(id);
            if (covenantMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.CovenantToEmp = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", covenantMaster.CovenantToEmp);
            ViewBag.CrEmpId = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", covenantMaster.CrEmpId);
            ViewBag.CovenantTypeId = new SelectList(db.CovenantTypes, "CovenantTypeId", "CovenantTypeName", covenantMaster.CovenantTypeId);
            //ViewBag.CurrencyId = new SelectList(db.Currency1, "CurrencyId", "CurrencyName", covenantMaster.CurrencyId);
            return View(covenantMaster);
        }

        // POST: CovenantMasters/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CovenantMasterId,CovenantTypeId,CovenantName,ReceivedDate,ReturnDate,IsReturn,Cashvalue,ItemCount,CovenantToEmp,CrDate,CrEmpId,CovenantNote,ReturnNote,ItemSerialNo,CurrencyId")] CovenantMaster covenantMaster)
        {
            if (ModelState.IsValid)
            {
                db.Entry(covenantMaster).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CovenantToEmp = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", covenantMaster.CovenantToEmp);
            ViewBag.CrEmpId = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", covenantMaster.CrEmpId);
            ViewBag.CovenantTypeId = new SelectList(db.CovenantTypes, "CovenantTypeId", "CovenantTypeName", covenantMaster.CovenantTypeId);
            //ViewBag.CurrencyId = new SelectList(db.Currency1, "CurrencyId", "CurrencyName", covenantMaster.CurrencyId);
            return View(covenantMaster);
        }

        // GET: CovenantMasters/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CovenantMaster covenantMaster = db.CovenantMasters.Find(id);
            if (covenantMaster == null)
            {
                return HttpNotFound();
            }
            return View(covenantMaster);
        }

        // POST: CovenantMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CovenantMaster covenantMaster = db.CovenantMasters.Find(id);
            db.CovenantMasters.Remove(covenantMaster);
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
