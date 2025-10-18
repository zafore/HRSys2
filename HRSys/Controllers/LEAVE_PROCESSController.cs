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
    public class LEAVE_PROCESSController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: LEAVE_PROCESS
        public ActionResult Index(int EmpId)
        {
            var lEAVE_PROCESS = db.LEAVE_PROCESS.Where(x=>x.EMPID == EmpId);
            return View(lEAVE_PROCESS.ToList());
        }
        public JsonResult Get_LEAVE_worthy(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_LEAVE_worthy( Name,  MINISTRYCARDNO,  Employe_NO, DEPT_ID,  JOB_DESCRIPTION_ID, Nationality_Id,  FMINISTRYCARDNO_Expire,  TMINISTRYCARDNO_Expire,  MINISTRYCARDTYPE_Id,  UserId,  FEMPLOYMENT_DATE,  TEMPLOYMENT_DATE,  EMPID,  GENDER_ID,  COMPID, DIVISIONID,  EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);


        }
        public ActionResult Get_Return(int LEAVE_PROCESS_ID)
        {
            try
            {
         
                var lEAVE_PROCESS = db.LEAVE_PROCESS.Where(x => x.LEAVE_PROCESS_ID == LEAVE_PROCESS_ID).FirstOrDefault();
                return View(lEAVE_PROCESS);

            }
            catch (Exception e)
            {
                return null;
            }

        }
        public PartialViewResult Add_Return(int EMPID, int LEAVE_PROCESS_ID,DateTime? Return_Date ,string Return_Note)
        {
            try
            {
                db.Pr_Add_return(LEAVE_PROCESS_ID, Return_Date, Return_Note, User.Identity.GetUserId());
                var lEAVE_PROCESS = db.LEAVE_PROCESS.Where(x => x.EMPID == EMPID && x.Is_Return != true).FirstOrDefault();
                ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
                ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");
                ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");
                ViewBag.LEAVE_TYPE_ID = new SelectList(db.LEAVE_TYPE, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME");
                return PartialView ("Create", lEAVE_PROCESS);

            }
            catch(Exception e)
            {
                return null;
            }

        }
        public ActionResult Add_Leave(int? EMPID,int? LEAVE_TYPE_ID,DateTime? START_DATE,int LEAVE_Dayes,string LEAVE_Note)
        {
            try
            {
                var model = db.Pr_Add_Leave(LEAVE_TYPE_ID, EMPID, START_DATE, User.Identity.GetUserId(), LEAVE_Dayes, LEAVE_Note).First();
                var lEAVE_PROCESS = db.LEAVE_PROCESS.Where(x=>x.LEAVE_PROCESS_ID == model.LEAVE_PROCESS_ID).FirstOrDefault(); 
             
                ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");

                var LeaveType = db.LEAVE_TYPE.Where(x => x.VacationTypeId != 3).Select(x => new { LEAVE_TYPE_ID = x.LEAVE_TYPE_ID, LEAVE_TYPE_NAME = x.LEAVE_TYPE_NAME + " " + x.Description }).ToList();
                ViewBag.LEAVE_TYPE_ID = new SelectList(LeaveType, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME");
                return PartialView("Get_Return", lEAVE_PROCESS);
            }
            catch(Exception e)
            {
                return null;
            }


        }
        // GET: LEAVE_PROCESS/Details/5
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

        // GET: LEAVE_PROCESS/Create
        public PartialViewResult Create(int EMPID)
        {
            var lEAVE_PROCESS = db.LEAVE_PROCESS.Where(x => x.EMPID == EMPID && x.Is_Return!=true).FirstOrDefault();
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
            ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");
            //ViewBag.LEAVE_PROCESS_ID = new SelectList(db.LEAVE_PROCESS, "LEAVE_PROCESS_ID", "CR_USERID");
            var LeaveType = db.LEAVE_TYPE.Where(x => x.VacationTypeId != 3).Select(x => new { LEAVE_TYPE_ID= x.LEAVE_TYPE_ID, LEAVE_TYPE_NAME = x.LEAVE_TYPE_NAME + " " + x.Description }).ToList();
            ViewBag.LEAVE_TYPE_ID = new SelectList(LeaveType, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME");
            if (lEAVE_PROCESS != null)
            {
                return PartialView("Get_Return", lEAVE_PROCESS);
            }
            else
            {
              
                return PartialView();
            }
        }

        // POST: LEAVE_PROCESS/Create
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

            var LeaveType = db.LEAVE_TYPE.Where(x => x.VacationTypeId != 3).Select(x => new { LEAVE_TYPE_ID = x.LEAVE_TYPE_ID, LEAVE_TYPE_NAME = x.LEAVE_TYPE_NAME + " " + x.Description }).ToList();
            ViewBag.LEAVE_TYPE_ID = new SelectList(LeaveType, "LEAVE_TYPE_ID", "LEAVE_TYPE_NAME");
            return View(lEAVE_PROCESS);
        }

        // GET: LEAVE_PROCESS/Edit/5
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

        // POST: LEAVE_PROCESS/Edit/5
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

        // GET: LEAVE_PROCESS/Delete/5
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


        public PartialViewResult DeleteConfirmed(int id,int EMPID)
        {
            LEAVE_PROCESS lEAVE_PROCESS = db.LEAVE_PROCESS.Find(id);
            db.LEAVE_PROCESS.Remove(lEAVE_PROCESS);
            db.SaveChanges();
            var lEAVE_PROCESSlist = db.LEAVE_PROCESS.Where(x => x.EMPID == EMPID);
            return PartialView ("Index", lEAVE_PROCESSlist.ToList());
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
