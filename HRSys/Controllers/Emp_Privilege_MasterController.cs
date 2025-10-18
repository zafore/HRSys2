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
    public class Emp_Privilege_MasterController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Emp_Privilege_Master
        public ActionResult Index()
        {
            var emp_Privilege_Master = db.Emp_Privilege_Master.Include(e => e.AspNetUser).Include(e => e.Emp_Privilege_Master1).Include(e => e.Emp_Privilege_Master2);
            return View(emp_Privilege_Master.ToList());
        }
        public JsonResult GetEmpPrivilege(Emp_Privilege_Master Emp_Privilege_Master)
        {
            try
            {
                var model = db.Pr_Get_Emp_Privilege_Master(Emp_Privilege_Master.EMPID).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult AddEmpPrivilegeMaster(Emp_Privilege_Master Emp_Privilege_Master,DateTime? privilegForMonth,int? privilegeopertaionType,string PrivilegeNote)
        {
            try
            {
                var model = db.Pr_Add_Privilege_Master(Emp_Privilege_Master.PRIVILEGE_ID, Emp_Privilege_Master.EMPID, Emp_Privilege_Master.Privilege_AMOUNT, User.Identity.GetUserId(), privilegForMonth,  privilegeopertaionType, PrivilegeNote).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        // GET: Emp_Privilege_Master/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emp_Privilege_Master emp_Privilege_Master = db.Emp_Privilege_Master.Find(id);
            if (emp_Privilege_Master == null)
            {
                return HttpNotFound();
            }
            return View(emp_Privilege_Master);
        }

        // GET: Emp_Privilege_Master/Create
        public ActionResult Create()
        {
            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
            ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME");
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId");
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId");
            return View();
        }

        // POST: Emp_Privilege_Master/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Emp_Privilege_Id,PRIVILEGE_ID,EMPID,Privilege_AMOUNT,Cr_Date,Emp_Privilege_InUse,Cr_UserId")] Emp_Privilege_Master emp_Privilege_Master)
        {
            if (ModelState.IsValid)
            {
                db.Emp_Privilege_Master.Add(emp_Privilege_Master);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email", emp_Privilege_Master.Cr_UserId);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", emp_Privilege_Master.EMPID);
            ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME", emp_Privilege_Master.PRIVILEGE_ID);
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId", emp_Privilege_Master.Emp_Privilege_Id);
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId", emp_Privilege_Master.Emp_Privilege_Id);
            return View(emp_Privilege_Master);
        }

        // GET: Emp_Privilege_Master/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emp_Privilege_Master emp_Privilege_Master = db.Emp_Privilege_Master.Find(id);
            if (emp_Privilege_Master == null)
            {
                return HttpNotFound();
            }
            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email", emp_Privilege_Master.Cr_UserId);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", emp_Privilege_Master.EMPID);
            ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME", emp_Privilege_Master.PRIVILEGE_ID);
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId", emp_Privilege_Master.Emp_Privilege_Id);
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId", emp_Privilege_Master.Emp_Privilege_Id);
            return View(emp_Privilege_Master);
        }

        // POST: Emp_Privilege_Master/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Emp_Privilege_Id,PRIVILEGE_ID,EMPID,Privilege_AMOUNT,Cr_Date,Emp_Privilege_InUse,Cr_UserId")] Emp_Privilege_Master emp_Privilege_Master)
        {
            if (ModelState.IsValid)
            {
                db.Entry(emp_Privilege_Master).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email", emp_Privilege_Master.Cr_UserId);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", emp_Privilege_Master.EMPID);
            ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME", emp_Privilege_Master.PRIVILEGE_ID);
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId", emp_Privilege_Master.Emp_Privilege_Id);
            ViewBag.Emp_Privilege_Id = new SelectList(db.Emp_Privilege_Master, "Emp_Privilege_Id", "Cr_UserId", emp_Privilege_Master.Emp_Privilege_Id);
            return View(emp_Privilege_Master);
        }

        // GET: Emp_Privilege_Master/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emp_Privilege_Master emp_Privilege_Master = db.Emp_Privilege_Master.Find(id);
            if (emp_Privilege_Master == null)
            {
                return HttpNotFound();
            }
            return View(emp_Privilege_Master);
        }

        // POST: Emp_Privilege_Master/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Emp_Privilege_Master emp_Privilege_Master = db.Emp_Privilege_Master.Find(id);
            db.Emp_Privilege_Master.Remove(emp_Privilege_Master);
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
