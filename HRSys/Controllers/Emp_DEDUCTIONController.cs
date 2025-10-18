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
    public class Emp_DEDUCTIONController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Emp_DEDUCTION
        public ActionResult Index()
        {
            var emp_DEDUCTION = db.Emp_DEDUCTION.Include(e => e.AspNetUser).Include(e => e.DEDUCTION_MAST).Include(e => e.Employe);
            return View(emp_DEDUCTION.ToList());
        }
        public JsonResult GetEmpDEDUCTION(Emp_DEDUCTION emp_DEDUCTION)
        {
            try
            {
                var model = db.Pr_Get_Emp_DEDUCTION(emp_DEDUCTION.EMPID).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult AddEmpDEDUCTION(Emp_DEDUCTION emp_DEDUCTION,int DEDUCTIONType,DateTime? DEDUCTIONForMonth )
        {
            try
            { var userid = User.Identity.GetUserId();
                if (DEDUCTIONType == 1)
                {
                    var model = db.Pr_Add_Emp_DEDUCTION(emp_DEDUCTION.EMPID, emp_DEDUCTION.DEDUCTION_MAST_Id, userid, emp_DEDUCTION.DED_AMOUNT).ToList();
                }
                else
                {
                    var getDate = DateTime.Parse(DEDUCTIONForMonth.ToString());
                    db.Pr_Add_Emp_DEDUCTION_Temp(emp_DEDUCTION.EMPID, emp_DEDUCTION.DEDUCTION_MAST_Id, userid, emp_DEDUCTION.DED_AMOUNT, getDate.Month, getDate.Year, null);
                }
                    var Rmodel = db.Pr_Get_Emp_DEDUCTION(emp_DEDUCTION.EMPID).ToList();
                return Json(Rmodel, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        // GET: Emp_DEDUCTION/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emp_DEDUCTION emp_DEDUCTION = db.Emp_DEDUCTION.Find(id);
            if (emp_DEDUCTION == null)
            {
                return HttpNotFound();
            }
            return View(emp_DEDUCTION);
        }

        // GET: Emp_DEDUCTION/Create
        public ActionResult Create()
        {
            ViewBag.CR_USERID = new SelectList(db.AspNetUsers, "Id", "Email");
            ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME");
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME");
            return View();
        }

        // POST: Emp_DEDUCTION/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DEDUCTION_AMOUNT_ID,EMPID,DEDUCTION_MAST_Id,IS_USED,CR_DATE,CR_USERID,DED_AMOUNT")] Emp_DEDUCTION emp_DEDUCTION)
        {
            if (ModelState.IsValid)
            {
                db.Emp_DEDUCTION.Add(emp_DEDUCTION);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CR_USERID = new SelectList(db.AspNetUsers, "Id", "Email", emp_DEDUCTION.CR_USERID);
            ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME", emp_DEDUCTION.DEDUCTION_MAST_Id);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", emp_DEDUCTION.EMPID);
            return View(emp_DEDUCTION);
        }

        // GET: Emp_DEDUCTION/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emp_DEDUCTION emp_DEDUCTION = db.Emp_DEDUCTION.Find(id);
            if (emp_DEDUCTION == null)
            {
                return HttpNotFound();
            }
            ViewBag.CR_USERID = new SelectList(db.AspNetUsers, "Id", "Email", emp_DEDUCTION.CR_USERID);
            ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME", emp_DEDUCTION.DEDUCTION_MAST_Id);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", emp_DEDUCTION.EMPID);
            return View(emp_DEDUCTION);
        }

        // POST: Emp_DEDUCTION/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DEDUCTION_AMOUNT_ID,EMPID,DEDUCTION_MAST_Id,IS_USED,CR_DATE,CR_USERID,DED_AMOUNT")] Emp_DEDUCTION emp_DEDUCTION)
        {
            if (ModelState.IsValid)
            {
                db.Entry(emp_DEDUCTION).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CR_USERID = new SelectList(db.AspNetUsers, "Id", "Email", emp_DEDUCTION.CR_USERID);
            ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME", emp_DEDUCTION.DEDUCTION_MAST_Id);
            ViewBag.Employe_Id = new SelectList(db.Employes, "EMPID", "FIRSTNAME", emp_DEDUCTION.EMPID);
            return View(emp_DEDUCTION);
        }

        // GET: Emp_DEDUCTION/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Emp_DEDUCTION emp_DEDUCTION = db.Emp_DEDUCTION.Find(id);
            if (emp_DEDUCTION == null)
            {
                return HttpNotFound();
            }
            return View(emp_DEDUCTION);
        }

        // POST: Emp_DEDUCTION/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Emp_DEDUCTION emp_DEDUCTION = db.Emp_DEDUCTION.Find(id);
            db.Emp_DEDUCTION.Remove(emp_DEDUCTION);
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
