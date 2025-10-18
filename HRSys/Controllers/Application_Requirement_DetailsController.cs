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
    public class Application_Requirement_DetailsController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Application_Requirement_Details
        public ActionResult Index()
        {
            var application_Requirement_Details = db.Application_Requirement_Details.Include(a => a.Application_Requirement);
            return View(application_Requirement_Details.ToList());
        }

        // GET: Application_Requirement_Details/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Requirement_Details application_Requirement_Details = db.Application_Requirement_Details.Find(id);
            if (application_Requirement_Details == null)
            {
                return HttpNotFound();
            }
            return View(application_Requirement_Details);
        }

        // GET: Application_Requirement_Details/Create
        public PartialViewResult Create(int Application_Requirement_Id)
        {
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Requirement_Id == Application_Requirement_Id).FirstOrDefault();
            ViewBag.Application_Requirement_Details= db.Application_Requirement_Details.Where(x=>x.Application_Requirement_Id== Application_Requirement_Id).ToList() ;
            return PartialView();
        }
        // GET: Application_Requirement_Details/Create
        public PartialViewResult CreateForMaster(int Application_Requirement_Id)
        {
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Requirement_Id == Application_Requirement_Id).FirstOrDefault();
            ViewBag.Application_Requirement_Details = db.Application_Requirement_Details.Where(x => x.Application_Requirement_Id == Application_Requirement_Id).ToList();
            return PartialView();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult CreateForMaster([Bind(Include = "Application_Req_Details_Id,Application_Requirement_Id,App_Req_D_Value,Application_Req_Details_In_Use,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id")] Application_Requirement_Details application_Requirement_Details)
        {
            if (ModelState.IsValid)
            {
                application_Requirement_Details.Cr_Date = System.DateTime.Now;
                application_Requirement_Details.Cr_Emp_Id = int.Parse(User.GetEmpId());
                db.Application_Requirement_Details.Add(application_Requirement_Details);
                db.SaveChanges();

            }
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).FirstOrDefault();
            ViewBag.Application_Requirement_Details = db.Application_Requirement_Details.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).ToList();
            return PartialView("CreateForMaster");


        }
        // POST: Application_Requirement_Details/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult Create([Bind(Include = "Application_Req_Details_Id,Application_Requirement_Id,App_Req_D_Value,Application_Req_Details_In_Use,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id")] Application_Requirement_Details application_Requirement_Details)
        {
            if (ModelState.IsValid)
            {
                application_Requirement_Details.Cr_Date = System.DateTime.Now;
                application_Requirement_Details.Cr_Emp_Id = int.Parse(User.GetEmpId());
                db.Application_Requirement_Details.Add(application_Requirement_Details);
                db.SaveChanges();
              
            }
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Requirement_Id == application_Requirement_Details. Application_Requirement_Id).FirstOrDefault();
            ViewBag.Application_Requirement_Details = db.Application_Requirement_Details.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).ToList();
            return PartialView("Create");

       
        }

        // GET: Application_Requirement_Details/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Requirement_Details application_Requirement_Details = db.Application_Requirement_Details.Find(id);
            if (application_Requirement_Details == null)
            {
                return HttpNotFound();
            }
            ViewBag.Application_Requirement_Id = new SelectList(db.Application_Requirement, "Application_Requirement_Id", "Column_Name_Value", application_Requirement_Details.Application_Requirement_Id);
            return View(application_Requirement_Details);
        }

        // POST: Application_Requirement_Details/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Application_Req_Details_Id,Application_Requirement_Id,App_Req_D_Value,Application_Req_Details_In_Use,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id")] Application_Requirement_Details application_Requirement_Details)
        {
            if (ModelState.IsValid)
            {
                db.Entry(application_Requirement_Details).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Application_Requirement_Id = new SelectList(db.Application_Requirement, "Application_Requirement_Id", "Column_Name_Value", application_Requirement_Details.Application_Requirement_Id);
            return View(application_Requirement_Details);
        }

        // GET: Application_Requirement_Details/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application_Requirement_Details application_Requirement_Details = db.Application_Requirement_Details.Find(id);
            if (application_Requirement_Details == null)
            {
                return HttpNotFound();
            }
            return View(application_Requirement_Details);
        }

        // POST: Application_Requirement_Details/Delete/5
       
     
        public PartialViewResult DeleteConfirmed(int id)
        {
            Application_Requirement_Details application_Requirement_Details = db.Application_Requirement_Details.Find(id);
            db.Application_Requirement_Details.Remove(application_Requirement_Details);
            db.SaveChanges();
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).FirstOrDefault();
            ViewBag.Application_Requirement_Details = db.Application_Requirement_Details.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).ToList();
            return PartialView("Create");
        }
        public PartialViewResult DeleteConfirmedForMaster(int id)
        {
            Application_Requirement_Details application_Requirement_Details = db.Application_Requirement_Details.Find(id);
            db.Application_Requirement_Details.Remove(application_Requirement_Details);
            db.SaveChanges();
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).FirstOrDefault();
            ViewBag.Application_Requirement_Details = db.Application_Requirement_Details.Where(x => x.Application_Requirement_Id == application_Requirement_Details.Application_Requirement_Id).ToList();
            return PartialView("CreateForMaster");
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
