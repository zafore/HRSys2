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
using System.IO;

namespace HRSys.Controllers
{
    [OutputCache(Duration = 0)]
    [Authorize]
    public class Employe_Info_AttachController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Employe_Info_Attach
        public ActionResult Index(int id)
        {
            ViewBag.Employe_Id = id;
            var employe_Info_Attach = db.Employe_Info_Attach.Where(x=>x.Employe_Id==id).Include(e => e.Employe).Include(e => e.AttachmentsType);
            ViewBag.AttachList = employe_Info_Attach.ToList();
            ViewBag.AttachTypeId = new SelectList(db.AttachmentsTypes, "AttachTypeId", "AttachTypeName");
            return View();
        }

        // GET: Employe_Info_Attach/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe_Info_Attach employe_Info_Attach = db.Employe_Info_Attach.Find(id);
            if (employe_Info_Attach == null)
            {
                return HttpNotFound();
            }
            return View(employe_Info_Attach);
        }

        // GET: Employe_Info_Attach/Create
        public ActionResult Create()
        {
            ViewBag.Employe_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME");
            ViewBag.AttachTypeId = new SelectList(db.AttachmentsTypes, "AttachTypeId", "AttachTypeName");
            return View();
        }

        // POST: Employe_Info_Attach/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( Employe_Info_Attach employe_Info_Attach, HttpPostedFileBase Attach_Path)
        {
            if (ModelState.IsValid)
            {
                string path = Server.MapPath("~/Files/");
                var fileName = Path.GetFileName(Attach_Path.FileName);
                FileInfo fileInfo = new FileInfo(Attach_Path.FileName);
                var Savepath = Path.Combine(path, fileInfo.ToString());
                Attach_Path.SaveAs(Savepath);
             
              
                var userId = int.Parse(User.GetEmpId());
                employe_Info_Attach.Cr_Date = System.DateTime.Now;
                employe_Info_Attach.Cr_EmpId = userId;
                employe_Info_Attach.Attach_Path = "/Files/" + fileInfo.ToString();
                db.Employe_Info_Attach.Add(employe_Info_Attach);
                db.SaveChanges();
          
            }

            ViewBag.Employe_Id = employe_Info_Attach.Employe_Id;
            var employeInfoAttach = db.Employe_Info_Attach.Where(x => x.Employe_Id == employe_Info_Attach.Employe_Id).Include(e => e.Employe).Include(e => e.AttachmentsType);
            ViewBag.AttachList = employeInfoAttach.ToList();
       
            ViewBag.AttachTypeId = new SelectList(db.AttachmentsTypes, "AttachTypeId", "AttachTypeName");
            return PartialView("Index");
        }

        public void UpdatePhoto(HttpPostedFileBase imgupload)
        {
           



        }
        // GET: Employe_Info_Attach/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe_Info_Attach employe_Info_Attach = db.Employe_Info_Attach.Find(id);
            if (employe_Info_Attach == null)
            {
                return HttpNotFound();
            }
            ViewBag.Employe_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", employe_Info_Attach.Employe_Id);
            ViewBag.AttachTypeId = new SelectList(db.AttachmentsTypes, "AttachTypeId", "AttachTypeName", employe_Info_Attach.AttachTypeId);
            return View(employe_Info_Attach);
        }

        // POST: Employe_Info_Attach/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Employe_Info_Attach_Id,Employe_Id,Attach_Name,Attach_Path,Note,Cr_EmpId,Cr_Date,Up_EmpId,Up_Date,AttachTypeId")] Employe_Info_Attach employe_Info_Attach)
        {
            if (ModelState.IsValid)
            {
                db.Entry(employe_Info_Attach).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Employe_Id = new SelectList(db.Employes, "Employe_Id", "FIRSTNAME", employe_Info_Attach.Employe_Id);
            ViewBag.AttachTypeId = new SelectList(db.AttachmentsTypes, "AttachTypeId", "AttachTypeName", employe_Info_Attach.AttachTypeId);
            return View(employe_Info_Attach);
        }

        // GET: Employe_Info_Attach/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe_Info_Attach employe_Info_Attach = db.Employe_Info_Attach.Find(id);
            if (employe_Info_Attach == null)
            {
                return HttpNotFound();
            }
            return View(employe_Info_Attach);
        }

        // POST: Employe_Info_Attach/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Employe_Info_Attach employe_Info_Attach = db.Employe_Info_Attach.Find(id);
            db.Employe_Info_Attach.Remove(employe_Info_Attach);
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
