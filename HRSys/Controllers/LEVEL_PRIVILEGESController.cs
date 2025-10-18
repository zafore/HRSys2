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
    public class LEVEL_PRIVILEGESController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: LEVEL_PRIVILEGES
        public ActionResult Index()
        {
            return View(db.LEVEL_PRIVILEGES.ToList());
        }

        // GET: LEVEL_PRIVILEGES/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LEVEL_PRIVILEGES lEVEL_PRIVILEGES = db.LEVEL_PRIVILEGES.Find(id);
            if (lEVEL_PRIVILEGES == null)
            {
                return HttpNotFound();
            }
            return View(lEVEL_PRIVILEGES);
        }

        // GET: LEVEL_PRIVILEGES/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LEVEL_PRIVILEGES/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PRIVILEGE_ID,PRIVILEGE_NAME,COMPID")] LEVEL_PRIVILEGES lEVEL_PRIVILEGES)
        {
            if (ModelState.IsValid)
            {
                db.LEVEL_PRIVILEGES.Add(lEVEL_PRIVILEGES);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(lEVEL_PRIVILEGES);
        }

        // GET: LEVEL_PRIVILEGES/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LEVEL_PRIVILEGES lEVEL_PRIVILEGES = db.LEVEL_PRIVILEGES.Find(id);
            if (lEVEL_PRIVILEGES == null)
            {
                return HttpNotFound();
            }
            return View(lEVEL_PRIVILEGES);
        }

        // POST: LEVEL_PRIVILEGES/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PRIVILEGE_ID,PRIVILEGE_NAME,COMPID")] LEVEL_PRIVILEGES lEVEL_PRIVILEGES)
        {
            if (ModelState.IsValid)
            {
                db.Entry(lEVEL_PRIVILEGES).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(lEVEL_PRIVILEGES);
        }

        // GET: LEVEL_PRIVILEGES/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LEVEL_PRIVILEGES lEVEL_PRIVILEGES = db.LEVEL_PRIVILEGES.Find(id);
            if (lEVEL_PRIVILEGES == null)
            {
                return HttpNotFound();
            }
            return View(lEVEL_PRIVILEGES);
        }

        // POST: LEVEL_PRIVILEGES/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LEVEL_PRIVILEGES lEVEL_PRIVILEGES = db.LEVEL_PRIVILEGES.Find(id);
            db.LEVEL_PRIVILEGES.Remove(lEVEL_PRIVILEGES);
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
