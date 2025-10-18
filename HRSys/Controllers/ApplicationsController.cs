
using Microsoft.AspNet.Identity;
using MVCEncrypt;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;

using System.Text;
using System.Web.Mvc;

using HRSys.Models;
using HRSys.Controllers;

namespace WorkFlow.Controllers
{

    [OutputCache(Duration = 0)]
    [Authorize]
    public class ApplicationsController : Controller
    {

        public class values
        {

            public string LeveleId { get; set; }
            
        }
        
            public class LevelAss
        {
            public int? level_ID { get; set; }
            public int? Emp_ID { get; set; }
            public string Emp_Name { get; set; }
            public string Department { get; set; }
            public string ManagerType { get; set; }
            public bool? InUse { get; set; }
        }
        public class Shared
        {
            public int Shared_Table_Id { get; set; }
            public string Shared_Table_Column { get; set; }
            public string Shared_Table_Name { get; set; }
            public string Shared_Table_Value { get; set; }



        }

        public class Employe
        {
            public int Employe_Id { get; set; }
            public string Emp_Full_Name { get; set; }

            


        }
        public class levelRequermentDetails
        {
           
            public string App_Req_D_Value { get; set; }
            public bool? inUse { get; set; }
            public int? Application_Req_Details_Id { get; set; }
            



        }
        public class Manager_Type_list
        {
            public int Manager_Type_Id { get; set; }
            public string Manager_Type_Eng { get; set; }




        }

        
        private saudicor_HREntities db = new saudicor_HREntities();




        // GET: Applications
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult Index()
        {

          

            var applications = db.Applications.Include(a => a.Department).Include(a => a.Section);
                return View(applications.ToList());
           
        }

        // GET: Applications/Details/5
       [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application application = db.Applications.Find(id);
            if (application == null)
            {
                return HttpNotFound();
            }
            return View(application);
        }

        // GET: Applications/Create
        public ActionResult Create()
        {
       
                ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
                ViewBag.Section_Id = new SelectList(db.Sections, "Section_Id", "Section_Name_Eng");
                return View();
         
        }

        // POST: Applications/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public ActionResult Create([Bind(Include = "Application_Id,Application_Name_Eng,Application_Name_Ar,Department_Id,Section_Id,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id,Application_In_Use,Is_Active")] Application application)
        {

               
           
                if (ModelState.IsValid)
                {
                    application.Cr_Date = System.DateTime.Now;
                    application.Application_In_Use = false;
                    application.Cr_Emp_Id = User.Identity.GetUserId() ;
                    db.Applications.Add(application);
                    db.SaveChanges();
                    Application_Levels FirstAp = new Application_Levels();
                    FirstAp.Application_Id = application.Application_Id;
                    FirstAp.Application_Level_Index = 0;
                    FirstAp.Application_Level_InUse = true;
                    FirstAp.Application_Level_Name = "Request Details";
                    FirstAp.Can_Conversion = false;
                    FirstAp.Can_End_Request = true;
                    FirstAp.Can_Reject = false;
                    FirstAp.Can_Return = false;
                    FirstAp.Can_Show_Attach = true;
                    db.Application_Levels.Add(FirstAp);
                    db.SaveChanges();


                    const string StringToEncode = "He=llo+Wo/rld";

                    return RedirectToAction("Index");

                }

                ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", application.Department_Id);
                ViewBag.Section_Id = new SelectList(db.Sections, "Section_Id", "Section_Name_Eng", application.Section_Id);
                return View(application);
        
        
        }

        // GET: Applications/Edit/5

        public ActionResult Edit(int AppId)
        {
       
            if (AppId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application application = db.Applications.Find(AppId);
            if (application == null)
            {
                return HttpNotFound();
            }
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", application.Department_Id);
            ViewBag.Section_Id = new SelectList(db.Sections, "Section_Id", "Section_Name_Eng", application.Section_Id);
            ViewBag.Tools_Id = new SelectList(db.Tools.Where (x=>x.Tool_In_Use==true), "Tools_Id", "Tool_Name", application.Section_Id);
            ViewBag.Shared_Table_Id = new SelectList(db.Shared_Table, "Shared_Table_Id", "Shared_Table_Name_displayed", application);
         var Application_Level_Id= db.Application_Levels.Where(x => x.Application_Id == AppId ).First().Application_Level_Id;
            ViewBag.Application_Level_Id = Application_Level_Id;
            ViewBag.application_Requirement = db.Application_Requirement.Where(x => x.Application_Level_Id == Application_Level_Id && x.In_Start==true).ToList();
            return View(application);
        }
        [HttpPost]
        
        public ActionResult Add_AppReq(Application_Requirement App_R)
        {
            if (App_R.Column_Name_Value != null)
            {
                var EmpId = User.GetEmpId();

                App_R.Cr_Date = System.DateTime.Now;
                App_R.Application_Requirement_In_Use =true ;
                App_R.In_Start = true;
                App_R.Cr_Emp_Id = int.Parse(EmpId);
                if (App_R.Tools_Id != 5 && App_R.Tools_Id != 7)
                    App_R.Shared_Table_Id = null;
                if (App_R.Tools_Id !=10)
                    App_R.DisplaylinkId = null;
                db.Application_Requirement.Add(App_R);
                db.SaveChanges();

            }
      

            return RedirectToAction("Edit",new { AppId = App_R.Application_Id});
        }
        [HttpGet]
        public JsonResult Requirment_Satus(int? Application_Requirement_Id)
        {
            var model = (from e in db.Application_Requirement where e.Application_Requirement_Id == Application_Requirement_Id select e).First();
            if (model.Application_Requirement_In_Use)
                model.Application_Requirement_In_Use = false;
            else
                model.Application_Requirement_In_Use = true;
            db.SaveChanges();
            return Json(Application_Requirement_Id, JsonRequestBehavior.AllowGet);

         //   return Redirect(HttpContext.Request.UrlReferrer.AbsoluteUri);
        }

        [HttpPost]
        public JsonResult Add_AppReq_Level(Application_Requirement App_R)
        {
            if (App_R.Column_Name_Value != null)
            {

                App_R.Cr_Date = System.DateTime.Now;
                App_R.Application_Requirement_In_Use = true;
                App_R.In_Start = false;
                App_R.Cr_Emp_Id = int.Parse( User.GetEmpId());
                if (App_R.Tools_Id != 5 && App_R.Tools_Id != 7)
                    App_R.Shared_Table_Id = null;
                db.Application_Requirement.Add(App_R);
              
                db.SaveChanges();

            }


            return Json(App_R.Application_Id, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult Get_AppReq_level(int id)
        {
            var model = (from e in db.Fu_Application_Requirement() where e.Application_Level_Id == id select e).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
      
        [HttpPost]
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult Add_AppLevel(Application_Levels App_L)
        {
        
        
            if (App_L.Application_Level_Name != null)
            {
              

                var model = (from e in db.Application_Levels where e.Application_Id == App_L.Application_Id && e.Application_Level_Index !=0 select e).ToList();
                App_L.Application_Level_Index = model.Count + 1;
                App_L.Application_Level_InUse = true;
                db.Application_Levels.Add(App_L);
                db.SaveChanges();

            }
            

            return Redirect(HttpContext.Request.UrlReferrer.AbsoluteUri);
          
        }
        
      
        [HttpPost]
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult Update_AppLevel(Application_Levels App_L)
        {

            if (App_L.Can_Conversion != null)
            {

                var model = (from e in db.Application_Levels where e.Application_Level_Id == App_L.Application_Level_Id select e).First();
                model.Can_Conversion = App_L.Can_Conversion;
                model.Can_End_Request = App_L.Can_End_Request;
                model.Can_Reject = App_L.Can_Reject;
                model.Can_Return = App_L.Can_Return;
                model.Can_Show_Attach = App_L.Can_Show_Attach;
                model.Application_Level_InUse = App_L.Application_Level_InUse;
                model.Application_Level_Index = App_L.Application_Level_Index;
                model.Application_Level_Up_Date = System.DateTime.Now;
                model.Application_Level_Up_EmpId =  int.Parse(User.GetEmpId())  ;
                db.SaveChanges();
                ViewBag.SuccessMessage = "<p>Success!</p>";
                //return RedirectToAction("Edit/" + model.Application_Id);
                return Redirect(HttpContext.Request.UrlReferrer.AbsoluteUri);
            }

            return null;
             
        }
       [HttpGet]
        [MVCDecryptFilter(secret = "mySecret")]
        public int ChangeEmpAss(int id)
        {
            var userid = User.GetEmpId();
            if (id != null)
            {

                var model = db.Application_Level_Assigned.Where(x => x.Application_Level_Assigned_Id == id).First();
                if (model.Assigned_In_Use == true)
                {
                    model.Assigned_In_Use = false;
                    model.Up_Date = System.DateTime.Now;
                    model.Up_Emp_Id = userid;

                }
                else
                {

                    model.Assigned_In_Use = true;
                    model.Up_Date = System.DateTime.Now;
                    model.Up_Emp_Id =userid;

                }
                db.SaveChanges();
                return model.Application_Level_Id;
            }

            return 0;
        }
        // POST: Applications/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult Edit([Bind(Include = "Application_Id,Application_Name_Eng,Application_Name_Ar,Department_Id,Section_Id,Cr_Date,Cr_Emp_Id,Up_Date,Up_Emp_Id,Application_In_Use,Is_Active")] Application application)
        {
      
            if (ModelState.IsValid)
            {
              //  db.Entry(application).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Department_Id = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", application.Department_Id);
            ViewBag.Section_Id = new SelectList(db.Sections, "Section_Id", "Section_Name_Eng", application.Section_Id);
            ViewBag.Application_Requirement = db.Application_Requirement.Where(x => x.Application_Id == application.Application_Id).ToList();
            ViewBag.Application_Levels = db.Application_Levels.Where(x => x.Application_Id == application.Application_Id).ToList().OrderByDescending(x => x.Application_Level_Index);
            return View(application);
        }

        // GET: Applications/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Application application = db.Applications.Find(id);
            if (application == null)
            {
                return HttpNotFound();
            }
            return View(application);
        }
        public JsonResult GetLevelassign(int id)
        { var EmpId = int.Parse(User.GetEmpId());
            var model = db.Fu_Get_Application_Level_Assigned(id, EmpId).Select(x => new LevelAss
            {
                level_ID = x.Application_Level_Assigned_Id
            , Emp_Name = x.Emp_Full_Name,
                Emp_ID = x.Assigned_To_Emp_Id,
                InUse = x.Assigned_In_Use,
                ManagerType = x.Manager_Type_Eng



            });
         return   Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetEmpByDep(int id)
        {
            var model = db.EMPLOYEMENTs.Where(e => e.DEPT_ID == id && e.IS_USED==true && e.EMPLOYMENT_STATUS_ID==1).Select(x => new Employe
            {
               
             Employe_Id=   x.EMPID.Value,
              Emp_Full_Name=  x.Employe.FIRSTNAME


            }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetManagerType()
        {
            var model = db.Manager_Types.Where(x=>x.ManagerType_In_Use==true).Select(x => new Manager_Type_list
            {

                Manager_Type_Eng = x.Manager_Type_Eng,
                Manager_Type_Id = x.Manager_Type_Id


            }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        // POST: Applications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Application application = db.Applications.Find(id);
            db.Applications.Remove(application);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
      
        public JsonResult GetDropDownTable()
        {

            var model = (from e in db.Shared_Table select e).Select(x => new Shared
            {
                Shared_Table_Id = x.Shared_Table_Id,
                Shared_Table_Column = x.Shared_Table_Column,
                Shared_Table_Name = x.Shared_Table_Name,
                Shared_Table_Value = x.Shared_Table_Value
            }).ToList();
           return  Json(model, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult Add_Level_Assigned(Application_Level_Assigned AssLevel)
        {
            AssLevel.Cr_Date = System.DateTime.Now;
            AssLevel.Assigned_In_Use = true;
            AssLevel.Cr_Emp_Id = User.GetEmpId();
           
            db.Application_Level_Assigned.Add(AssLevel);

            db.SaveChanges();
            var model = (from e in db.Application_Levels where e.Application_Level_Id == AssLevel.Application_Level_Id select e).First();
            //return RedirectToAction("Edit/" + model.Application_Id);
            return Redirect(HttpContext.Request.UrlReferrer.AbsoluteUri);

        }
        [HttpGet]
        public JsonResult levelRequirement(int id)
        {
            var model = (from e in db.Application_Requirement_Details where e.Application_Requirement_Id == id  select e).Select(x => new levelRequermentDetails
            {
                App_Req_D_Value=x.App_Req_D_Value,
                inUse= x.Application_Req_Details_In_Use,
                Application_Req_Details_Id = x.Application_Req_Details_Id

            }

            ).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public int AddRequirement_Details(Application_Requirement_Details DataV)
        {
            DataV.Cr_Date = System.DateTime.Now;
            DataV.Cr_Emp_Id = int.Parse(Session["EmpId"].ToString());
            DataV.Application_Req_Details_In_Use = true;
            db.Application_Requirement_Details.Add(DataV);
            db.SaveChanges();
            return DataV.Application_Req_Details_Id;

        }

        
                   [HttpGet]
        public int Change_Requirement_Details_status(int? id)
        {

            if (id != null)
            {

                var model = db.Application_Requirement_Details.Where(x => x.Application_Req_Details_Id == id).First();
                if (model.Application_Req_Details_In_Use == true)
                {
                    model.Application_Req_Details_In_Use = false;
                    model.Up_Date = System.DateTime.Now;
                    model.Up_Emp_Id = int.Parse(Session["EmpId"].ToString());

                }
                else
                {

                    model.Application_Req_Details_In_Use = true;
                    model.Up_Date = System.DateTime.Now;
                    model.Up_Emp_Id = int.Parse(Session["EmpId"].ToString());

                }
                db.SaveChanges();
                return model.Application_Requirement_Id;
            }

            return 0;
        }
        [HttpGet]
        public string LevelIndex( string values)
        {
            // LevelList.LevelLists
            int RowData = 1;
            var fooArray = values.Split(',');
            foreach (var item in fooArray)
            {
                if (item != "")
                {
                    var Level_Id = int.Parse(item.ToString());

                    var model = (from e in db.Application_Levels where e.Application_Level_Id == Level_Id select e).First();
                    model.Application_Level_Index = RowData;
                  
                    db.SaveChanges();
                    RowData = RowData + 1;
                }
            

            }
            return "Done RowIndex";
        }
        [HttpGet]
        [MVCDecryptFilter(secret = "mySecret")]
        public JsonResult UpdateStatusLeveleRequerment(int id)
        {
            var model = (from e in db.Application_Requirement where e.Application_Requirement_Id == id select e).First();
            if (model.Application_Requirement_In_Use)
                model.Application_Requirement_In_Use = false;
            else
                model.Application_Requirement_In_Use = true;
            model.Up_Date = System.DateTime.Now;
            model.Up_Emp_Id = int.Parse(Session["EmpId"].ToString());
            db.SaveChanges();
            return Json(model.Application_Level_Id, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult change_Application_status(int id)
        {
            string Msg = "";
            var model = (from e in db.Applications where e.Application_Id == id select e).First();
            if (model.Application_In_Use)
            {
                model.Application_In_Use = false;
                Msg = "Done";
            }
            else
            {
                model.Application_In_Use = true;
                Msg = "Done";
                //var levelCount = db.Fu_level_Not_Assigned(id).ToList();
                //  if (levelCount.Count == 0)
                //  {
                //      model.Application_In_Use = true;
                //      Msg = "Done";
                //  }
                //  else
                //  {
                //      Msg = " there Level Not assigned to anyone !!!";

                //  }

            }
            db.SaveChanges();
            ViewBag.Message = Msg;
            return Json( Msg,JsonRequestBehavior.AllowGet);

           // return Redirect(HttpContext.Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult Substitutional()
        {
            ViewBag.ListSub = db.SubstitutionalEmps.ToList().OrderBy(x=>x.SubstitutionalEmpId).ToList();
            return View();
        }
        [HttpPost]
        public ActionResult Substitutional(SubstitutionalEmp Emp)
        {
            Emp.CrDate = DateTime.Now;
            Emp.CrUserId = int.Parse(User.GetEmpId());
            db.SubstitutionalEmps.Add(Emp);
            db.SaveChanges();
            return Redirect("Substitutional");
      
        }
        public ActionResult DeleteSubstitutional(int SubstitutionalEmpId)
        {
           var  model= db.SubstitutionalEmps.Where(x=>x.SubstitutionalEmpId== SubstitutionalEmpId).FirstOrDefault();
            db.SubstitutionalEmps.Remove(model);
            db.SaveChanges();
            return Redirect("Substitutional");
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
