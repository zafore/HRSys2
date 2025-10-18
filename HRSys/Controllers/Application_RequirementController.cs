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
    public class Application_RequirementController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Application_Requirement
        public ActionResult Index()
        {
            var application_Requirement = db.Application_Requirement.Include(a => a.Application_Levels).Include(a => a.Application).Include(a => a.Shared_Table).Include(a => a.Tool).Include(a => a.Archives_master);
            return View(application_Requirement.ToList());
        }

        // GET: Application_Requirement/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Requirement application_Requirement = db.Application_Requirement.Find(id);
            if (application_Requirement == null)
            {
                return HttpNotFound();
            }
            return View(application_Requirement);
        }
        public JsonResult DisplayLink()
        {
            var model = db.DisplayLinks.Where(x=>x.DisplaylinkInUse==true).Select(x=> new {x.DisplayFunction,x.DisplaylinkName,x.DisplaylinkId }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        // GET: Application_Requirement/Create
        public PartialViewResult Create(int Application_Level_Id)
        {
            var Application_Level = db.Application_Levels.Where(x=>x.Application_Level_Id== Application_Level_Id).First();
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name");
            ViewBag.Tools_Id = new SelectList(db.Tools, "Tools_Id", "Tool_Name");
            ViewBag.application_Requirement = db.Application_Requirement.Where(x=>x.Application_Level_Id== Application_Level_Id).Include(a => a.Application_Levels).Include(a => a.Application).Include(a => a.Shared_Table).Include(a => a.Tool).Include(a => a.Archives_master).ToList();
            return PartialView(Application_Level);
        }

        // POST: Application_Requirement/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult Create([Bind(Include = "Application_Requirement_Id,Application_Id,Archives_master_Id,Column_Name_Value,Tools_Id,Is_Required,Shared_Table_Id,Application_Requirement_In_Use,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id,In_Start,Application_Level_Id")] Application_Requirement application_Requirement)
        {
            if (ModelState.IsValid)
            {
                application_Requirement.Application_Requirement_In_Use = true;
                  application_Requirement.In_Start = false;
                application_Requirement.Cr_Emp_Id = int.Parse(User.GetEmpId());
                application_Requirement.Cr_Date = System.DateTime.Now;
                db.Application_Requirement.Add(application_Requirement);
                db.SaveChanges();
               
            }

            var Application_Level = db.Application_Levels.Where(x => x.Application_Level_Id == application_Requirement.Application_Level_Id).First();
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name");
            ViewBag.Tools_Id = new SelectList(db.Tools, "Tools_Id", "Tool_Name");
            ViewBag.application_Requirement = db.Application_Requirement.Where(x => x.Application_Level_Id == application_Requirement.Application_Level_Id).Include(a => a.Application_Levels).Include(a => a.Application).Include(a => a.Shared_Table).Include(a => a.Tool).Include(a => a.Archives_master).ToList();
            return PartialView(Application_Level);
        }

        // GET: Application_Requirement/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Requirement application_Requirement = db.Application_Requirement.Find(id);
            if (application_Requirement == null)
            {
                return HttpNotFound();
            }
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", application_Requirement.Application_Level_Id);
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", application_Requirement.Application_Id);
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name", application_Requirement.Shared_Table_Id);
            ViewBag.Tools_Id = new SelectList(db.Tools, "Tools_Id", "Tool_Name", application_Requirement.Tools_Id);
            ViewBag.Archives_master_Id = new SelectList(db.Archives_master, "Archives_master_Id", "Archives_master_Name", application_Requirement.Archives_master_Id);
            return View(application_Requirement);
        }

        // POST: Application_Requirement/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Application_Requirement_Id,Application_Id,Archives_master_Id,Column_Name_Value,Tools_Id,Is_Required,Shared_Table_Id,Application_Requirement_In_Use,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id,In_Start,Application_Level_Id")] Application_Requirement application_Requirement)
        {
            if (ModelState.IsValid)
            {
                db.Entry(application_Requirement).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", application_Requirement.Application_Level_Id);
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", application_Requirement.Application_Id);
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name", application_Requirement.Shared_Table_Id);
            ViewBag.Tools_Id = new SelectList(db.Tools, "Tools_Id", "Tool_Name", application_Requirement.Tools_Id);
            ViewBag.Archives_master_Id = new SelectList(db.Archives_master, "Archives_master_Id", "Archives_master_Name", application_Requirement.Archives_master_Id);
            return View(application_Requirement);
        }

        // GET: Application_Requirement/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Requirement application_Requirement = db.Application_Requirement.Find(id);
            if (application_Requirement == null)
            {
                return HttpNotFound();
            }
            return View(application_Requirement);
        }

        // POST: Application_Requirement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Application_Requirement application_Requirement = db.Application_Requirement.Find(id);
            db.Application_Requirement.Remove(application_Requirement);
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
