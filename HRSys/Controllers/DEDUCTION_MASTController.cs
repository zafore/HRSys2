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
    public class DEDUCTION_MASTController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: DEDUCTION_MAST
        public ActionResult Index()
        {
            return View(db.DEDUCTION_MAST.ToList());
        }

        // GET: DEDUCTION_MAST/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DEDUCTION_MAST dEDUCTION_MAST = db.DEDUCTION_MAST.Find(id);
            if (dEDUCTION_MAST == null)
            {
                return HttpNotFound();
            }
            return View(dEDUCTION_MAST);
        }

        // GET: DEDUCTION_MAST/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DEDUCTION_MAST/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DEDUCTION_MAST_Id,DEDUCTION_MAST_NAME,DEDUCTION_MAST_DESC,DEDUCTION_MAST_STATUS_ID,Cr_UserId,Cr_Date")] DEDUCTION_MAST dEDUCTION_MAST)
        {
            if (ModelState.IsValid)
            {
                db.DEDUCTION_MAST.Add(dEDUCTION_MAST);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(dEDUCTION_MAST);
        }

        // GET: DEDUCTION_MAST/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DEDUCTION_MAST dEDUCTION_MAST = db.DEDUCTION_MAST.Find(id);
            if (dEDUCTION_MAST == null)
            {
                return HttpNotFound();
            }
            return View(dEDUCTION_MAST);
        }

        // POST: DEDUCTION_MAST/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DEDUCTION_MAST_Id,DEDUCTION_MAST_NAME,DEDUCTION_MAST_DESC,DEDUCTION_MAST_STATUS_ID,Cr_UserId,Cr_Date")] DEDUCTION_MAST dEDUCTION_MAST)
        {
            if (ModelState.IsValid)
            {
                db.Entry(dEDUCTION_MAST).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(dEDUCTION_MAST);
        }

        // GET: DEDUCTION_MAST/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DEDUCTION_MAST dEDUCTION_MAST = db.DEDUCTION_MAST.Find(id);
            if (dEDUCTION_MAST == null)
            {
                return HttpNotFound();
            }
            return View(dEDUCTION_MAST);
        }

        // POST: DEDUCTION_MAST/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DEDUCTION_MAST dEDUCTION_MAST = db.DEDUCTION_MAST.Find(id);
            db.DEDUCTION_MAST.Remove(dEDUCTION_MAST);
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
