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
    public class EMPLOYEMENTsController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: EMPLOYEMENTs
        public ActionResult Index(int id)
        {
            var eMPLOYEMENTs = db.EMPLOYEMENTs.Where(x=>x.EMPID == id).Include(e => e.Department).Include(e => e.Employe).Include(e => e.GRADE_LEVEL).Include(e => e.GRADE_LEVEL1).Include(e => e.JOB_DESCRIPTION);
            return View(eMPLOYEMENTs.ToList());
        }
        
         public JsonResult GetEmployment(EMPLOYEMENT EMPLOYEMENT)
        {
            try
            {
                var model = db.Pr_Get_Employement(EMPLOYEMENT.EMPID).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult AddEmployment(EMPLOYEMENT EMPLOYEMENT)
        {
            try
            {
                var model = db.Pr_Add_EMPLOYEMENT(EMPLOYEMENT.JOB_DESCRIPTION_ID, EMPLOYEMENT.DEPT_ID, EMPLOYEMENT.EMPLOYMENT_DATE, EMPLOYEMENT.EMPID, User.Identity.GetUserId()).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch(Exception  ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }

        }
        // GET: EMPLOYEMENTs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMPLOYEMENT eMPLOYEMENT = db.EMPLOYEMENTs.Find(id);
            if (eMPLOYEMENT == null)
            {
                return HttpNotFound();
            }
            return View(eMPLOYEMENT);
        }

        // GET: EMPLOYEMENTs/Create
        public ActionResult Create()
        {
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME");
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            return View();
        }

        // POST: EMPLOYEMENTs/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "EMPLOYEMENT_ID,EMPID,ACNO,CR_DATE,CR_USERID,UPDATE_DATE,UPDATE_USER,IS_USED,EMPLOYMENT_STATUS_ID,JOB_DESCRIPTION_ID,EMPLOYMENT_DATE,DEPT_ID")] EMPLOYEMENT eMPLOYEMENT)
        {
            if (ModelState.IsValid)
            {
                db.EMPLOYEMENTs.Add(eMPLOYEMENT);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", eMPLOYEMENT.DEPT_ID);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", eMPLOYEMENT.EMPID);
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME", eMPLOYEMENT.ACNO);
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME", eMPLOYEMENT.ACNO);
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", eMPLOYEMENT.JOB_DESCRIPTION_ID);
            return View(eMPLOYEMENT);
        }

        // GET: EMPLOYEMENTs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMPLOYEMENT eMPLOYEMENT = db.EMPLOYEMENTs.Find(id);
            if (eMPLOYEMENT == null)
            {
                return HttpNotFound();
            }
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", eMPLOYEMENT.DEPT_ID);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", eMPLOYEMENT.EMPID);
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME", eMPLOYEMENT.ACNO);
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME", eMPLOYEMENT.ACNO);
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", eMPLOYEMENT.JOB_DESCRIPTION_ID);
            return View(eMPLOYEMENT);
        }

        // POST: EMPLOYEMENTs/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EMPLOYEMENT_ID,EMPID,ACNO,CR_DATE,CR_USERID,UPDATE_DATE,UPDATE_USER,IS_USED,EMPLOYMENT_STATUS_ID,JOB_DESCRIPTION_ID,EMPLOYMENT_DATE,DEPT_ID")] EMPLOYEMENT eMPLOYEMENT)
        {
            if (ModelState.IsValid)
            {
                db.Entry(eMPLOYEMENT).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", eMPLOYEMENT.DEPT_ID);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", eMPLOYEMENT.EMPID);
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME", eMPLOYEMENT.ACNO);
            ViewBag.ACNO = new SelectList(db.GRADE_LEVEL, "ACNO", "ACOUNT_NAME", eMPLOYEMENT.ACNO);
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", eMPLOYEMENT.JOB_DESCRIPTION_ID);
            return View(eMPLOYEMENT);
        }

        // GET: EMPLOYEMENTs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMPLOYEMENT eMPLOYEMENT = db.EMPLOYEMENTs.Find(id);
            if (eMPLOYEMENT == null)
            {
                return HttpNotFound();
            }
            return View(eMPLOYEMENT);
        }

        // POST: EMPLOYEMENTs/Delete/5
  
        public JsonResult DeleteConfirmed(int id,int EMPID)
        {
            EMPLOYEMENT eMPLOYEMENT = db.EMPLOYEMENTs.Find(id);
            db.EMPLOYEMENTs.Remove(eMPLOYEMENT);
            db.SaveChanges();
            var model = db.Pr_Get_Employement(EMPID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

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
