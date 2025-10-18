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
    public class Application_LevelsController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Application_Levels
        public ActionResult Index(int Application_Id)
        {
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng");
            var application_Levels = db.Application_Levels.Where(x=>x.Application_Id== Application_Id).Include(a => a.Application).Include(a => a.Archives_master);
            return View(application_Levels.ToList());
        }

        // GET: Application_Levels/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Levels application_Levels = db.Application_Levels.Find(id);
            if (application_Levels == null)
            {
                return HttpNotFound();
            }
            return View(application_Levels);
        }

        // GET: Application_Levels/Create
        public ActionResult Create(int Application_Id)
        {
            ViewBag.Application= db.Applications.Where(x=>x.Application_Id== Application_Id).FirstOrDefault();
    
            var application_Levels = db.Application_Levels.Where(x => x.Application_Id == Application_Id).Include(a => a.Application).Include(a => a.Archives_master);
            return View();
        }

        // POST: Application_Levels/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Application_Level_Id,Application_Id,Archives_master_Id,Application_Level_Name,Application_Level_Index,Can_Show_Attach,Can_End_Request,Can_Return,Can_Reject,Can_Conversion,Application_Level_InUse,Application_Level_Up_Date,Application_Level_Up_EmpId")] Application_Levels application_Levels)
        {
            if (ModelState.IsValid)
            {
                
                db.Application_Levels.Add(application_Levels);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", application_Levels.Application_Id);
            ViewBag.Archives_master_Id = new SelectList(db.Archives_master, "Archives_master_Id", "Archives_master_Name", application_Levels.Archives_master_Id);
            return View(application_Levels);
        }

        // GET: Application_Levels/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Levels application_Levels = db.Application_Levels.Find(id);
            if (application_Levels == null)
            {
                return HttpNotFound();
            }
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", application_Levels.Application_Id);
            ViewBag.Archives_master_Id = new SelectList(db.Archives_master, "Archives_master_Id", "Archives_master_Name", application_Levels.Archives_master_Id);
            return View(application_Levels);
        }

        // POST: Application_Levels/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Application_Level_Id,Application_Id,Archives_master_Id,Application_Level_Name,Application_Level_Index,Can_Show_Attach,Can_End_Request,Can_Return,Can_Reject,Can_Conversion,Application_Level_InUse,Application_Level_Up_Date,Application_Level_Up_EmpId")] Application_Levels application_Levels)
        {
            if (ModelState.IsValid)
            {
                db.Entry(application_Levels).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", application_Levels.Application_Id);
            ViewBag.Archives_master_Id = new SelectList(db.Archives_master, "Archives_master_Id", "Archives_master_Name", application_Levels.Archives_master_Id);
            return View(application_Levels);
        }

        // GET: Application_Levels/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Levels application_Levels = db.Application_Levels.Find(id);
            if (application_Levels == null)
            {
                return HttpNotFound();
            }
            return View(application_Levels);
        }

        // POST: Application_Levels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Application_Levels application_Levels = db.Application_Levels.Find(id);
            db.Application_Levels.Remove(application_Levels);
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
