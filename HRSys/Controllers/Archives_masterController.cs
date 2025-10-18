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
    public class Archives_masterController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Archives_master
        public ActionResult Index()
        {
            
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            var archives_master = db.Archives_master.Include(a => a.AspNetUser).Include(a => a.Department);
            ViewBag.ListArchive = archives_master.ToList();
            return View();
        }
          public PartialViewResult Add_AppReq(Application_Requirement App_R)
        {
            if (App_R.Column_Name_Value != null)
            {
                var EmpId = User.GetEmpId();

                App_R.Cr_Date = System.DateTime.Now;
                App_R.Application_Requirement_In_Use =true ;
                App_R.In_Start = true;
                App_R.Cr_Emp_Id = int.Parse(EmpId);
                if (App_R.Tools_Id !=5 && App_R.Tools_Id !=7)
                    App_R.Shared_Table_Id = null;
                db.Application_Requirement.Add(App_R);
                db.SaveChanges();

            }


            var archives_master = db.Archives_master.Find(App_R.Archives_master_Id);
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.Section_Id = new SelectList(db.Sections, "Section_Id", "Section_Name_Eng");
            ViewBag.Tools_Id = new SelectList(db.Tools.Where(x => x.Tool_In_Use == true), "Tools_Id", "Tool_Name");
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name");
            return PartialView ("ArchiveDetails", archives_master);
        }
        public PartialViewResult ArchiveDetails(int id)
        {

            var archives_master = db.Archives_master.Find(id);
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.Section_Id = new SelectList(db.Sections, "Section_Id", "Section_Name_Eng");
            ViewBag.Tools_Id = new SelectList(db.Tools.Where(x => x.Tool_In_Use == true), "Tools_Id", "Tool_Name");
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name");
         
            return PartialView(archives_master);
        }
      
        // GET: Archives_master/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Archives_master archives_master = db.Archives_master.Find(id);
            if (archives_master == null)
            {
                return HttpNotFound();
            }
            return View(archives_master);
        }

        // GET: Archives_master/Create
        public ActionResult Create()
        {
            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            return View();
        }

        // POST: Archives_master/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Archives_master_Id,Archives_master_Name,Archives_master_Note,Department_Id,Cr_UserId,Cr_Date,Archives_master_Active,Up_UserId,up_Date")] Archives_master archives_master)
        {
            if (ModelState.IsValid)
            {
                archives_master.Cr_Date = System.DateTime.Now;
                archives_master.Cr_UserId = User.Identity.GetUserId();
                archives_master.Archives_master_Active = true;
                db.Archives_master.Add(archives_master);
                db.SaveChanges();
    
            }

            return RedirectToAction("Index");

        }

        // GET: Archives_master/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Archives_master archives_master = db.Archives_master.Find(id);
            if (archives_master == null)
            {
                return HttpNotFound();
            }
            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email", archives_master.Cr_UserId);
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", archives_master.Department_Id);
            return View(archives_master);
        }

        // POST: Archives_master/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Archives_master_Id,Archives_master_Name,Archives_master_Note,Department_Id,Cr_UserId,Cr_Date,Archives_master_Active,Up_UserId,up_Date")] Archives_master archives_master)
        {
            if (ModelState.IsValid)
            {
                db.Entry(archives_master).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Cr_UserId = new SelectList(db.AspNetUsers, "Id", "Email", archives_master.Cr_UserId);
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", archives_master.Department_Id);
            return View(archives_master);
        }

        // GET: Archives_master/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Archives_master archives_master = db.Archives_master.Find(id);
            if (archives_master == null)
            {
                return HttpNotFound();
            }
            return View(archives_master);
        }

        // POST: Archives_master/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Archives_master archives_master = db.Archives_master.Find(id);
            db.Archives_master.Remove(archives_master);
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
