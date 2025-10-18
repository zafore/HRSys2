using MVCEncrypt;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;
using HRSys.Models;

namespace WorkFlow.Controllers
{
    [OutputCache(Duration = 0)]
    [Authorize]
    public class Request_LevelController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Request_Level\
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult My_Request_Details(int AppId)
        {
            var request_Level = db.Request_Level.Where(x=>x.Request_ID== AppId).Include(r => r.Application_Levels).Include(r => r.Employe).Include(r => r.Employe1).Include(r => r.Request);
            return View(request_Level.ToList());
        }

        // GET: Request_Level/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Request_Level request_Level = db.Request_Level.Find(id);
            if (request_Level == null)
            {
                return HttpNotFound();
            }
            return View(request_Level);
        }

        // GET: Request_Level/Create
        public ActionResult Create()
        {
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name");
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.Conversion_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID");
            return View();
        }

        // POST: Request_Level/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Request_Level_Id,Application_Level_Id,Request_ID,Assigned_To_Emp_Id,Assigned_Date,Request_Details_Status_Id,Conversion_To_Emp_Id,Action_Date,In_Use")] Request_Level request_Level)
        {
            if (ModelState.IsValid)
            {
                db.Request_Level.Add(request_Level);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", request_Level.Application_Level_Id);
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", request_Level.Assigned_To_Emp_Id);
            ViewBag.Conversion_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", request_Level.Conversion_To_Emp_Id);
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID", request_Level.Request_ID);
            return View(request_Level);
        }

        // GET: Request_Level/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Request_Level request_Level = db.Request_Level.Find(id);
            if (request_Level == null)
            {
                return HttpNotFound();
            }
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", request_Level.Application_Level_Id);
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", request_Level.Assigned_To_Emp_Id);
            ViewBag.Conversion_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", request_Level.Conversion_To_Emp_Id);
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID", request_Level.Request_ID);
            return View(request_Level);
        }

        // POST: Request_Level/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Request_Level_Id,Application_Level_Id,Request_ID,Assigned_To_Emp_Id,Assigned_Date,Request_Details_Status_Id,Conversion_To_Emp_Id,Action_Date,In_Use")] Request_Level request_Level)
        {
            if (ModelState.IsValid)
            {
                db.Entry(request_Level).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels, "Application_Level_Id", "Application_Level_Name", request_Level.Application_Level_Id);
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", request_Level.Assigned_To_Emp_Id);
            ViewBag.Conversion_To_Emp_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", request_Level.Conversion_To_Emp_Id);
            ViewBag.Request_ID = new SelectList(db.Requests, "Request_ID", "Request_ID", request_Level.Request_ID);
            return View(request_Level);
        }

        // GET: Request_Level/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Request_Level request_Level = db.Request_Level.Find(id);
            if (request_Level == null)
            {
                return HttpNotFound();
            }
            return View(request_Level);
        }

        // POST: Request_Level/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Request_Level request_Level = db.Request_Level.Find(id);
            db.Request_Level.Remove(request_Level);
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
