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
    public class BANKsController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: BANKs
        public ActionResult Index()
        {
            return View(db.BANKS.ToList());
        }

        // GET: BANKs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BANK bANK = db.BANKS.Find(id);
            if (bANK == null)
            {
                return HttpNotFound();
            }
            return View(bANK);
        }

        // GET: BANKs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BANKs/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BANK_ID,BANK_NAME")] BANK bANK)
        {
            if (ModelState.IsValid)
            {
                db.BANKS.Add(bANK);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(bANK);
        }

        // GET: BANKs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BANK bANK = db.BANKS.Find(id);
            if (bANK == null)
            {
                return HttpNotFound();
            }
            return View(bANK);
        }

        // POST: BANKs/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "BANK_ID,BANK_NAME")] BANK bANK)
        {
            if (ModelState.IsValid)
            {
                db.Entry(bANK).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(bANK);
        }

        // GET: BANKs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BANK bANK = db.BANKS.Find(id);
            if (bANK == null)
            {
                return HttpNotFound();
            }
            return View(bANK);
        }

        // POST: BANKs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            BANK bANK = db.BANKS.Find(id);
            db.BANKS.Remove(bANK);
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
