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
    public class EMP_BANK_ACCOUNTController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: EMP_BANK_ACCOUNT
        public ActionResult Index(int EmpId)
        {
            var eMP_BANK_ACCOUNT = db.EMP_BANK_ACCOUNT.Where(x=>x.EMPID == EmpId);
            return View(eMP_BANK_ACCOUNT.ToList());
        }

        // GET: EMP_BANK_ACCOUNT/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMP_BANK_ACCOUNT eMP_BANK_ACCOUNT = db.EMP_BANK_ACCOUNT.Find(id);
            if (eMP_BANK_ACCOUNT == null)
            {
                return HttpNotFound();
            }
            return View(eMP_BANK_ACCOUNT);
        }

        // GET: EMP_BANK_ACCOUNT/Create
        public ActionResult Create()
        {
            ViewBag.BANK_ID = new SelectList(db.BANKS, "BANK_ID", "BANK_NAME");
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
            ViewBag.UP_USERID = new SelectList(db.USERACCOUNTs, "USERID", "USERNAME");
            return View();
        }

        // POST: EMP_BANK_ACCOUNT/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
 
        public void AddEmpBank( EMP_BANK_ACCOUNT eMP_BANK_ACCOUNT)
        {
            if (ModelState.IsValid)
            {
                eMP_BANK_ACCOUNT.IS_VALID = true;
                eMP_BANK_ACCOUNT.CR_DATE = System.DateTime.Now;
                eMP_BANK_ACCOUNT.CR_USERID = User.Identity.GetUserId();
                db.EMP_BANK_ACCOUNT.Add(eMP_BANK_ACCOUNT);
                db.SaveChanges();
                var model = db.EMP_BANK_ACCOUNT.Where(x => x.EMPID == eMP_BANK_ACCOUNT.EMPID && x.EMP_BANK_ACCOUNT_ID != eMP_BANK_ACCOUNT.EMP_BANK_ACCOUNT_ID && x.IS_VALID==true).FirstOrDefault();
                if (model != null)
                {
                    model.IS_VALID = false;
                    db.SaveChanges();
                }
            }

           
         
        }

        // GET: EMP_BANK_ACCOUNT/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMP_BANK_ACCOUNT eMP_BANK_ACCOUNT = db.EMP_BANK_ACCOUNT.Find(id);
            if (eMP_BANK_ACCOUNT == null)
            {
                return HttpNotFound();
            }
            ViewBag.BANK_ID = new SelectList(db.BANKS, "BANK_ID", "BANK_NAME", eMP_BANK_ACCOUNT.BANK_ID);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", eMP_BANK_ACCOUNT.EMPID);
            ViewBag.UP_USERID = new SelectList(db.USERACCOUNTs, "USERID", "USERNAME", eMP_BANK_ACCOUNT.UP_USERID);
            return View(eMP_BANK_ACCOUNT);
        }

        // POST: EMP_BANK_ACCOUNT/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EMP_BANK_ACCOUNT_ID,EMPID,BANK_ID,IS_VALID,CR_DATE,CR_USERID,UP_DATE,UP_USERID,EMP_ACCOUNT_NO")] EMP_BANK_ACCOUNT eMP_BANK_ACCOUNT)
        {
            if (ModelState.IsValid)
            {
                db.Entry(eMP_BANK_ACCOUNT).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BANK_ID = new SelectList(db.BANKS, "BANK_ID", "BANK_NAME", eMP_BANK_ACCOUNT.BANK_ID);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", eMP_BANK_ACCOUNT.EMPID);
            ViewBag.UP_USERID = new SelectList(db.USERACCOUNTs, "USERID", "USERNAME", eMP_BANK_ACCOUNT.UP_USERID);
            return View(eMP_BANK_ACCOUNT);
        }

        // GET: EMP_BANK_ACCOUNT/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMP_BANK_ACCOUNT eMP_BANK_ACCOUNT = db.EMP_BANK_ACCOUNT.Find(id);
            if (eMP_BANK_ACCOUNT == null)
            {
                return HttpNotFound();
            }
            return View(eMP_BANK_ACCOUNT);
        }

        // POST: EMP_BANK_ACCOUNT/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            EMP_BANK_ACCOUNT eMP_BANK_ACCOUNT = db.EMP_BANK_ACCOUNT.Find(id);
            db.EMP_BANK_ACCOUNT.Remove(eMP_BANK_ACCOUNT);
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
