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
    public class Application_Level_AssignedController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Application_Level_Assigned
        public ActionResult Index(int Application_Level_Id)
        {
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id");
       
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name");
            ViewBag.Cr_Emp_Id = new SelectList(db.AspNetUsers, "Id", "Email");
            //ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.LevelInfo = db.Application_Levels.Where(x => x.Application_Level_Id == Application_Level_Id).FirstOrDefault();
            ViewBag.Application_Level_Assigned = db.Application_Level_Assigned.Where(x=>x.Application_Level_Id== Application_Level_Id).Include(x=>x.Employe).ToList();
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes.Select(x => new { x.Employe_Id, FIRSTNAME = x.FIRSTNAME +" "+  x.MIDDLENAME +" " +x.LASTNAME }).ToList(), "Employe_Id", "FIRSTNAME"); 
            ViewBag.Assigned_To_Manager_Type_Id = new SelectList(db.Manager_Types, "Manager_Type_Id", "Manager_Type_Eng");
            return View();
        }

        // GET: Application_Level_Assigned/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Level_Assigned application_Level_Assigned = db.Application_Level_Assigned.Find(id);
            if (application_Level_Assigned == null)
            {
                return HttpNotFound();
            }
            return View(application_Level_Assigned);
        }

        // GET: Application_Level_Assigned/Create
        public ActionResult Create()
        {
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id");
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id");
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name");
            ViewBag.Cr_Emp_Id = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.Manager_Type_Id = new SelectList(db.Employes, "Manager_Type_Id", "Manager_Type_Eng");
            return View();
        }

        // POST: Application_Level_Assigned/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( Application_Level_Assigned application_Level_Assigned,int? AssignedEmp_Id)
        {
            if (ModelState.IsValid)
            {
                application_Level_Assigned.Cr_Date = System.DateTime.Now;
                application_Level_Assigned.Cr_Emp_Id = User.Identity.GetUserId();
                application_Level_Assigned.Assigned_In_Use = true;
                if (application_Level_Assigned.Assigned_To_Emp_Id == 0)
                    application_Level_Assigned.Assigned_To_Emp_Id = null;
                if (application_Level_Assigned.Assigned_To_Manager_Type_Id == 0)
                    application_Level_Assigned.Assigned_To_Manager_Type_Id = null;
                db.Application_Level_Assigned.Add(application_Level_Assigned);
                db.SaveChanges();
              
            }

            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id");

            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name");
            ViewBag.Cr_Emp_Id = new SelectList(db.AspNetUsers, "Id", "Email");
          
            ViewBag.LevelInfo = db.Application_Levels.Where(x => x.Application_Level_Id == application_Level_Assigned.Application_Level_Id).FirstOrDefault();
            ViewBag.Application_Level_Assigned = db.Application_Level_Assigned.Where(x=>x.Application_Level_Id== application_Level_Assigned.Application_Level_Id).Include(x => x.Employe).ToList();
          
            ViewBag.Assigned_To_Manager_Type_Id = new SelectList(db.Manager_Types, "Manager_Type_Id", "Manager_Type_Eng");
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes.Select(x => new { x.Employe_Id, FIRSTNAME = x.FIRSTNAME + " " + x.MIDDLENAME + " " + x.LASTNAME }).ToList(), "Employe_Id", "FIRSTNAME");
            return PartialView("Index");
        }

        // GET: Application_Level_Assigned/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Level_Assigned application_Level_Assigned = db.Application_Level_Assigned.Find(id);
            if (application_Level_Assigned == null)
            {
                return HttpNotFound();
            }
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id", application_Level_Assigned.Application_Level_Assigned_Id);
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id", application_Level_Assigned.Application_Level_Assigned_Id);
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", application_Level_Assigned.Application_Level_Id);
            ViewBag.Cr_Emp_Id = new SelectList(db.AspNetUsers, "Id", "Email", application_Level_Assigned.Cr_Emp_Id);
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes.Select(x => new { x.Employe_Id, FIRSTNAME = x.FIRSTNAME + " " + x.MIDDLENAME + " " + x.LASTNAME }).ToList(), "Employe_Id", "FIRSTNAME");
            return View(application_Level_Assigned);
        }

        // POST: Application_Level_Assigned/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Application_Level_Assigned_Id,Application_Level_Id,Assigned_To_Emp_Id,Assigned_To_Manager_Type_Id,Assigned_In_Use,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id")] Application_Level_Assigned application_Level_Assigned)
        {
            if (ModelState.IsValid)
            {
                db.Entry(application_Level_Assigned).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id", application_Level_Assigned.Application_Level_Assigned_Id);
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id", application_Level_Assigned.Application_Level_Assigned_Id);
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", application_Level_Assigned.Application_Level_Id);
            ViewBag.Cr_Emp_Id = new SelectList(db.AspNetUsers, "Id", "Email", application_Level_Assigned.Cr_Emp_Id);
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", application_Level_Assigned.Assigned_To_Emp_Id);
            return View(application_Level_Assigned);
        }

        // GET: Application_Level_Assigned/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Level_Assigned application_Level_Assigned = db.Application_Level_Assigned.Find(id);
            if (application_Level_Assigned == null)
            {
                return HttpNotFound();
            }
            return View(application_Level_Assigned);
        }

        // POST: Application_Level_Assigned/Delete/5
  

        public ActionResult DeleteConfirmed(int id)
        {
            Application_Level_Assigned application_Level_Assigned = db.Application_Level_Assigned.Find(id);
            db.Application_Level_Assigned.Remove(application_Level_Assigned);
            db.SaveChanges();
            ViewBag.Application_Level_Assigned_Id = new SelectList(db.Application_Level_Assigned, "Application_Level_Assigned_Id", "Cr_Emp_Id");

            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels.Where(x=>x.Application_Level_InUse==true), "Application_Level_Id", "Application_Level_Name");
            ViewBag.Cr_Emp_Id = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.LevelInfo = db.Application_Levels.Where(x => x.Application_Level_Id == application_Level_Assigned.Application_Level_Id).FirstOrDefault();
            ViewBag.Application_Level_Assigned = db.Application_Level_Assigned.Where(x => x.Application_Level_Id == application_Level_Assigned.Application_Level_Id).ToList();
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes.Select(x => new { x.Employe_Id, FIRSTNAME = x.FIRSTNAME + " " + x.MIDDLENAME + " " + x.LASTNAME }).ToList(), "Employe_Id", "FIRSTNAME");
            ViewBag.Assigned_To_Manager_Type_Id = new SelectList(db.Manager_Types, "Manager_Type_Id", "Manager_Type_Eng");
            return PartialView("Index");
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
