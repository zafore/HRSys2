using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HRSys.Models;
using System.IO;

namespace HRSys.Controllers
{
    [OutputCache(Duration = 0)]
    [Authorize]
    public class Family_MembersController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Family_Members
        public ActionResult Index(int EmpId)
        {
            ViewBag.Employe_Id = EmpId;
            ViewBag.FamilyList = db.Family_Members.Where(x => x.EMPID == EmpId).ToList();

            ViewBag.GenderId = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name");

            ViewBag.Relative_TypeId = new SelectList(db.RelativeTypes, "Relative_TypeId", "RelativeTypeName");
            //ViewBag.RelativeTypes = db.RelativeTypes.ToList();
            return View();
        }
        public ActionResult List(int EmpId)
        {
            ViewBag.Employe_Id = EmpId;
            ViewBag.FamilyList = db.Family_Members.Where(x => x.EMPID == EmpId).ToList();

            ViewBag.GenderId = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name");

            ViewBag.Relative_TypeId = new SelectList(db.RelativeTypes, "Relative_TypeId", "RelativeTypeName");
            //ViewBag.RelativeTypes = db.RelativeTypes.ToList();
            return View();
        }
        // GET: Family_Members/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Family_Members family_Members = db.Family_Members.Find(id);
            if (family_Members == null)
            {
                return HttpNotFound();
            }
            return View(family_Members);
        }
        public ActionResult CreateNew(int EmpId)
        {
            ViewBag.Employe_Id = EmpId;
            ViewBag.FamilyList = db.Family_Members.Where(x => x.EMPID == EmpId).ToList();
            ViewBag.GenderId = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name");

            ViewBag.Relative_TypeId = new SelectList(db.RelativeTypes, "Relative_TypeId", "RelativeTypeName");
            return View();
        }

        // GET: Family_Members/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Family_Members/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( Family_Members family_Members, HttpPostedFileBase files, HttpPostedFileBase PassportAttach)
        {
            if (ModelState.IsValid)
            {
                if (files.ContentLength > 0)
                {
                    string path = Server.MapPath("~/Files/FamilyMember/");
                    var fileName = Path.GetFileName(files.FileName);
                    FileInfo fileInfo = new FileInfo(files.FileName);
                    var Savepath = Path.Combine(path, fileInfo.ToString());
                    files.SaveAs(Savepath);

                    family_Members.MemberAttach = "/Files/FamilyMember/" + fileInfo.ToString();
                }
                if (PassportAttach.ContentLength > 0)
                {
                    string path = Server.MapPath("~/Files/FamilyMember/");
                    var fileName = Path.GetFileName(PassportAttach.FileName);
                    FileInfo fileInfo = new FileInfo(PassportAttach.FileName);
                    var Savepath = Path.Combine(path, PassportAttach.ToString());
                    PassportAttach.SaveAs(Savepath);
                    family_Members.PassportAttach = "/Files/FamilyMember/" + fileInfo.ToString();

                }
                    db.Family_Members.Add(family_Members);
                db.SaveChanges();
                
            }

            return RedirectToAction("Index",new { EmpId=family_Members.EMPID });
        }

        // GET: Family_Members/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Family_Members family_Members = db.Family_Members.Find(id);
            if (family_Members == null)
            {
                return HttpNotFound();
            }
            return View(family_Members);
        }

        // POST: Family_Members/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Family_member_Id,FullName,EMPID,IdCardNo,Relative_Relation")] Family_Members family_Members)
        {
            if (ModelState.IsValid)
            {
                db.Entry(family_Members).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(family_Members);
        }

        // GET: Family_Members/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Family_Members family_Members = db.Family_Members.Find(id);
            if (family_Members == null)
            {
                return HttpNotFound();
            }
            return View(family_Members);
        }

        // POST: Family_Members/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Family_Members family_Members = db.Family_Members.Find(id);
            db.Family_Members.Remove(family_Members);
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
