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
using Microsoft.AspNet.Identity.Owin;
using System.Threading.Tasks;
using System.IO;

namespace HRSys.Controllers
{
    [Authorize]
    [OutputCache(Duration = 0)]
    public class EmpController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        // GET: Employes
        public ActionResult Index()
        {

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id= new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
            ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName");
            ViewBag.Managers = db.Employes.ToList();
            ViewBag.Employeslist = db.Employes.Where(x=> DbFunctions.TruncateTime(x.Cr_Date)== DbFunctions.TruncateTime(System.DateTime.Now)).Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            var EmpNumber = db.PrGetEmpNumber().FirstOrDefault();

            ViewBag.EMPLOYEE_NO = EmpNumber.NewNember;
            return View();
        }
        public ActionResult SearhEmp()
        {

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
            ViewBag.EMPLOYMENT_STATUS_ID = new SelectList(db.EMPSTATUS, "EMPSTATUSID", "EMPSTATUSNAME");
            ViewBag.Employeslist = db.Employes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
        public ActionResult Attendees()
        {

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
            ViewBag.Employeslist = db.Employes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
        
        public JsonResult AttendTotalJson(DateTime Fdate,DateTime Tdate,string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, string EMPSTATUSID)
        {
            var model = db.PrReportAttendTotal(Fdate,Tdate, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID,int? GENDER_ID,int? COMPID,int? DIVISIONID,string EMPSTATUSID)
        {
          
            var model = db.Pr_Search_Emp(Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID,  DIVISIONID,  EMPSTATUSID).OrderBy(x=>x.FIRSTNAME).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }

        public ActionResult _EmpList(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, string EMPSTATUSID)
        {

            var model = db.Pr_Search_Emp(Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            ViewBag.Employeslist = model;

            return View();

        }
        public JsonResult GetEmpJson()
        {
            var UserId = User.Identity.GetUserId();
            var model = db.AspNetUsers.Where(x => x.Id == UserId).Select(x=> new {x.FullName,x.Employe.PHOTO,x.Employe.EMAILADDRESS,x.PhoneNumber }).First();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        public void UpdatePhoto(HttpPostedFileBase imgupload)
        {
            string path = Server.MapPath("~/Files/");
            var fileName = Path.GetFileName(imgupload.FileName);
            FileInfo fileInfo = new FileInfo(imgupload.FileName);
            var Savepath = Path.Combine(path, fileInfo.ToString());
            imgupload.SaveAs(Savepath);
            var UserId = int.Parse( User.GetEmpId());
            var Empmodel = db.Employes.Where(x=>x.Employe_Id==UserId).FirstOrDefault();
            Empmodel.PHOTO = "/Files/" + fileInfo.ToString();
            db.SaveChanges();

    

        }
        public ActionResult Contact()
        {
            var UserId = int.Parse(User.GetEmpId());
            var model = db.Employes.Where(x => x.Employe_Id == UserId).FirstOrDefault();
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", model.Social_status_Id);
            return View(model);
        }
        public class SalaryClass
        {
            public int? Month { get; set; }
            public int? Year { get; set; }
            public List<SalaryDetails> DetailList { get; set; }
        }
        public class SalaryDetails
        {

        
       
         
        
            public string ActionName { get; set; }
            public int ActionID { get; set; }
            public decimal? Credit { get; set; }
            public decimal? debit { get; set; }
      

            public Nullable<bool> IsPrivilege { get; set; }
        }
        public PartialViewResult Payslips(int EMPID)
        {
            var Month = System.DateTime.Now.Month;
            var Year = System.DateTime.Now.Year;
            // var model = db.Pr_Get_current__Salary_Details(System.DateTime.Now.Month, System.DateTime.Now.Year, null, null, null, null, null, null, null, null, null, null, null, null, EMPID, null, null, null, null).ToList();
            var ProcessSalary = db.SALARY_PROCESS.Where(x => x.Month == Month && x.Year == Year).Any();
            if(ProcessSalary)
            {
                Month = System.DateTime.Now.AddMonths(-2).Month;
                Year = System.DateTime.Now.AddMonths(-2).Year;

            }
            else
            {
                Month = System.DateTime.Now.AddMonths(-2).Month;
                Year = System.DateTime.Now.AddMonths(-2).Year;

            }
            var model = db.PrGetSalaryProcessDetails(Month, Year, null, null, null, null, null, null, null, null, null, null, null, null, EMPID, null, null, null, null, true).ToList();
            var GropupMonth = model.Select(x => new { x.Month, x.Year }).Distinct();
            var Rmodel = GropupMonth.Select(x => new SalaryClass
            {
               Month= x.Month,
                Year= x.Year,
              DetailList = model.Where(d => d.Month == x.Month && d.Year == x.Year).Select(y=>  new SalaryDetails {ActionName=y.ActionName, Credit = y.Credit,debit=y.debit, IsPrivilege=y.IsPrivilege }).ToList()
                
            }).ToList();
            ViewBag.SalaryList = Rmodel;
            return PartialView (Rmodel);
        }
        [HttpPost]
        public ActionResult Contact(Employe emp)
        {
            var model = db.Employes.Where(x => x.Employe_Id == emp.Employe_Id).FirstOrDefault();
            model.EMAILADDRESS = emp.EMAILADDRESS;
            model.TELEPHONE = emp.TELEPHONE;
            model.Mobile = emp.Mobile;
            model.Social_status_Id = emp.Social_status_Id;
            db.SaveChanges();
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", model.Social_status_Id);
            return View(model);
        }
        public ActionResult EmpPrint(int EmpId)
        {
            ViewBag.EmpInfo = db.FnEmpInfoEmpId(EmpId).First();
            return View();
        }

        public JsonResult AddJobDescription()
        {

            return Json("", JsonRequestBehavior.AllowGet);
        }

        public ActionResult EmpDetails(int id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe Employe = db.Employes.Find(id);
            if (Employe == null)
            {
                return HttpNotFound();
            }
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", Employe.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", Employe.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", Employe.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.eMPLOYEMENTs = db.EMPLOYEMENTs.Where(x => x.EMPID == id).Include(e => e.Department).Include(e => e.Employe).Include(e => e.GRADE_LEVEL).Include(e => e.GRADE_LEVEL1).Include(e => e.JOB_DESCRIPTION).ToList();
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME");
            ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME");
            ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName");
            ViewBag.EmpInfo = db.FnEmpInfoEmpId(id).FirstOrDefault();
            return View(Employe);
          
        }
        [Authorize]
        public ActionResult MyDetails()
        {


            //ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            //ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            //ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            //ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            //ViewBag.eMPLOYEMENTs = db.EMPLOYEMENTs.Where(x => x.EMPID == id).Include(e => e.Department).Include(e => e.Employe).Include(e => e.GRADE_LEVEL).Include(e => e.GRADE_LEVEL1).Include(e => e.JOB_DESCRIPTION).ToList();
            //ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            //ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            //ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME");
            //ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME");
            //ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName");
            var id = int.Parse(User.GetEmpId());
            var Employe = db.Employes.Find(id);
            ViewBag.EmpInfo = db.FnEmpInfoEmpId(id).FirstOrDefault();
            return View(Employe);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EmpDetails([Bind(Include = "EMPID,FIRSTNAME,MIDDLENAME,LASTNAME,ADDRESS,TELEPHONE,EMAILADDRESS,BIRTHDATE,CRDATE,UserId,BLOODTYPEID,PHOTO,MINISTRYCARDNO,MINISTRYCARDTYPE_Id,Employe_NO,CompId,MINISTRYCARDNO_Expire,Nationality_Id,MINISTRYCARDNO_From,Relative_Person_One_Name,Relative_Person_Two_Name,Relative_Person_One_Tel,Relative_Person_Two_Tel,GENDER_ID")] Employe Employe)
        {
            if (ModelState.IsValid)
            {
                db.Entry(Employe).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", Employe.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", Employe.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", Employe.Nationality_Id);
            ViewBag.eMPLOYEMENTs = db.EMPLOYEMENTs.Where(x => x.EMPID == Employe.Employe_Id).Include(e => e.Department).Include(e => e.Employe).Include(e => e.GRADE_LEVEL).Include(e => e.GRADE_LEVEL1).Include(e => e.JOB_DESCRIPTION).ToList();
            return  View(Employe);
        }
        // GET: Employes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe Employe = db.Employes.Find(id);
            if (Employe == null)
            {
                return HttpNotFound();
            }
            return View(Employe);
        }

        // GET: Employes/Create
        public ActionResult Create()
        {
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            return View();
        }
        public void CreateUsers()
        {
            var model = db.FnEmpNotRigisterdUser().ToList();
            foreach (var Employe in model)
            {
                var user = new ApplicationUser { UserName = Employe.EMPLOYEE_NO,FullName=Employe.FIRSTNAME, Email = Employe.EMPLOYEE_NO + "@Dt.com",EMPID=Employe.Employe_Id};
                var result =   UserManager.Create(user, Employe.EMPLOYEE_NO);
                if (result.Succeeded)
                {
                    //SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                    var Emp = db.Employes.Where(x => x.Employe_Id == Employe.Employe_Id).First();
                    Emp.UserId = user.Id;
                    db.SaveChanges();
                   
                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

                    // return RedirectToAction("Index", "Home");
                }
            }
            //return View();
        }

        // POST: Employes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public void Create(Employe Employe,int? JOB_DESCRIPTION_ID,int? DEPT_ID,DateTime? EMPLOYMENT_DATE,int? COMPID,int? DIVISIONID,int? Manager_L1, int? Manager_L2,int? Manager_L3)
        {
            var EmpNumber = db.PrGetEmpNumber().FirstOrDefault();
       
            if (int.Parse(Employe.EMPLOYEE_NO) != EmpNumber.NewNember)
            {
                Employe.EMPLOYEE_NO = EmpNumber.NewNember.ToString();
            }
            if (ModelState.IsValid)
            {
               
                Employe.Cr_UserId= User.Identity.GetUserId();
                Employe.Cr_Date = System.DateTime.Now;
                Employe.HRPolicy = false;
                db.Employes.Add(Employe);
                db.SaveChanges();
                if (DEPT_ID != null)
                {
                    EMPLOYEMENT model = new EMPLOYEMENT();
                    model.DEPT_ID = DEPT_ID;
                    if (JOB_DESCRIPTION_ID != null)
                    model.JOB_DESCRIPTION_ID = JOB_DESCRIPTION_ID;
                    model.EMPLOYMENT_DATE = EMPLOYMENT_DATE;
                    model.EMPID = Employe.Employe_Id;
                    model.IS_USED = true;
                    model.EMPLOYMENT_STATUS_ID = 1;
                    db.EMPLOYEMENTs.Add(model);
                    db.SaveChanges();

                    CreateUsers();

                }

                //if (ModelState.IsValid)
                //{
                //    var user = new ApplicationUser { UserName = Employe.EMPLOYEE_NO, FullName = Employe.FIRSTNAME, Email = Employe.EMPLOYEE_NO + "@Dt.com",EMPID=Employe.Employe_Id };
                //    var result =  UserManager.Create(user, Employe.EMPLOYEE_NO);
                //    if (result.Succeeded)
                //    {
                //         //SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                //        Employe.UserId = user.Id;
                //        db.SaveChanges();
                //        // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                //        // Send an email with this link
                //        // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                //        // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                //        // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

                //        // return RedirectToAction("Index", "Home");
                //    }
                //    //AddErrors(result);
                //}
                if(Manager_L1 !=null)
                {
                    EmpManager Empmanager = new EmpManager();
                    Empmanager.Employe_Id = Employe.Employe_Id;
                    Empmanager.Manager_L1 = Manager_L1;
                    Empmanager.Manager_L2 = Manager_L2;
                    Empmanager.Manager_L3 = Manager_L3;
                    Empmanager.InUse = true;
                    db.EmpManagers.Add(Empmanager);
                    db.SaveChanges();

                }


               
            }
            //return PartialView();
            //ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            //ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            //ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            //ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            //ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            //ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            //ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            //ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            //ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            //ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
            //ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName");
            //ViewBag.Managers = db.Employes.ToList();
            //ViewBag.Employeslist = db.Employes.Where(x => DbFunctions.TruncateTime(x.Cr_Date) == DbFunctions.TruncateTime(System.DateTime.Now)).Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            //return PartialView("Creat");
        }
        public class DIVISIONInfo
        {
            public int? COMPID { get; set; }
            public int? DIVISIONID { get; set; }
            public string DIVISION_NAME { get; set; }
            public List<DEPARTMENTInfo> DEPARTMENT { get; set; }
        }
        public class DEPARTMENTInfo
        {
            public int? DEPT_ID { get; set; }
            public string DEPT_NAME { get; set; }
            

        }
        public JsonResult GetDIVISIONByCompId(int COMPID)
        {
            try
            {
                var model = db.DIVISIONs.Where(x => x.COMPID == COMPID).Select(x => new DIVISIONInfo
                {
                   COMPID= x.COMPID,
                    DIVISIONID=x.DIVISIONID,
                    DIVISION_NAME=x.DIVISION_NAME,
                    DEPARTMENT=db.Departments.Where(m=>m.DIVISIONID== x.DIVISIONID).Select(r=>new DEPARTMENTInfo { DEPT_ID =r.Department_Id , DEPT_NAME =r.Department_Name_Eng }).ToList()

                }).ToList();

                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetDepartment(int DIVISIONID)
        {
            try
            {
                var model = db.Departments.Where(x => x.DIVISIONID == DIVISIONID).Select(x=> new {x.DIVISIONID,x.Department_Name_Eng, x.Department_Id }).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

        }
        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }
        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }
    
        // GET: Employes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe Employe = db.Employes.Find(id);
            if (Employe == null)
            {
                return HttpNotFound();
            }
            var DeparmentCheck = Employe.EMPLOYEMENTs.Where(x => x.EMPID == Employe.Employe_Id && x.IS_USED == true && x.DEPT_ID !=null).Any();
            if (DeparmentCheck)
            {
                var Deparment = Employe.EMPLOYEMENTs.Where(x => x.EMPID == Employe.Employe_Id && x.IS_USED == true).FirstOrDefault();
                var Divition = db.Departments.Where(x => x.Department_Id == Deparment.DEPT_ID).FirstOrDefault();
                var Copany = db.DIVISIONs.Where(x => x.DIVISIONID == Divition.DIVISIONID).FirstOrDefault();
                ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME", Copany.COMPID);
                ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME", Divition.DIVISIONID);
                ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", Deparment.DEPT_ID);
                ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", Deparment.JOB_DESCRIPTION_ID);
            }
            else
            {
                ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
                ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
                ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
                ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            }
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", Employe.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", Employe.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", Employe.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1", Employe.BLOODTYPEID);
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name", Employe.Religion_Id);
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", Employe.Social_status_Id);
            ViewBag.Managers = db.Employes.ToList();
            ViewBag.selectedManager = db.EmpManagers.Where(x=>x.Employe_Id==id & x.InUse==true).FirstOrDefault();
            ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName",Employe.GradeId);
            return View(Employe);
        }
        public ActionResult EmpFullInfo(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe Employe = db.Employes.Find(id);
            if (Employe == null)
            {
                return HttpNotFound();
            }
            var DeparmentCheck = Employe.EMPLOYEMENTs.Where(x => x.EMPID == Employe.Employe_Id && x.IS_USED == true && x.DEPT_ID != null).Any();
            if (DeparmentCheck)
            {
                var Deparment = Employe.EMPLOYEMENTs.Where(x => x.EMPID == Employe.Employe_Id && x.IS_USED == true).FirstOrDefault();
                var Divition = db.Departments.Where(x => x.Department_Id == Deparment.DEPT_ID).FirstOrDefault();
                var Copany = db.DIVISIONs.Where(x => x.DIVISIONID == Divition.DIVISIONID).FirstOrDefault();
                ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME", Copany.COMPID);
                ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME", Divition.DIVISIONID);
                ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", Deparment.DEPT_ID);
                ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", Deparment.JOB_DESCRIPTION_ID);
            }
            else
            {
                ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
                ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
                ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
                ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            }
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", Employe.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", Employe.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", Employe.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1", Employe.BLOODTYPEID);
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name", Employe.Religion_Id);
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", Employe.Social_status_Id);
            ViewBag.Managers = db.Employes.ToList();
            ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName", Employe.GradeId);
            ViewBag.selectedManager = db.EmpManagers.Where(x => x.Employe_Id == id & x.InUse == true).FirstOrDefault();
            ViewBag.EMP_BANK_ACCOUNT = db.EMP_BANK_ACCOUNT.Where(x => x.EMPID == id && x.IS_VALID == true).FirstOrDefault();
            return View(Employe);
        }
        // POST: Employes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Employe Employe, int? JOB_DESCRIPTION_ID, int? DEPT_ID, DateTime? EMPLOYMENT_DATE, int? COMPID, int? DIVISIONID, int? Manager_L1, int? Manager_L2, int? Manager_L3)
        {
            if (Employe.files != null)
            {
                foreach (var file in Employe.files)
                {
                    if (file != null)
                    {
                        if (file.ContentLength > 0)
                        {
                            //var fileName = Path.GetFileName(file.FileName);
                            //string time = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Millisecond.ToString();

                            //FileInfo fileInfo = new FileInfo(file.FileName);
                            //var FileName = time + fileInfo;
                            //var path = Path.Combine(Server.MapPath("~/Files"), FileName);
                            //file.SaveAs(path);
                            //Employe.PHOTO = "~/Files/"+ FileName;

                            string path = Server.MapPath("~/Files/");
                            var fileName = Path.GetFileName(file.FileName);
                            FileInfo fileInfo = new FileInfo(file.FileName);
                            var Savepath = Path.Combine(path, fileInfo.ToString());
                            file.SaveAs(Savepath);

                            Employe.PHOTO = "/Files/" + fileInfo.ToString();
                      
                        }
                    }
                }
            }
            //if (ModelState.IsValid)
            //{
            var Employe_Id=Employe.Employe_Id;
            var EmpData = db.Employes.Where(x => x.Employe_Id == Employe_Id).First();
            if(EmpData.EMPLOYEE_NO!= Employe.EMPLOYEE_NO)
            {
                var CheckNumber = db.Employes.Where(x => x.EMPLOYEE_NO == Employe.EMPLOYEE_NO).Any();
                if(CheckNumber)
                {
                    Employe.EMPLOYEE_NO = EmpData.EMPLOYEE_NO;
                }

            }
            EmpData.ADDRESS = Employe.ADDRESS;
            EmpData.Arabic_Name = Employe.Arabic_Name;
            EmpData.AttendNo = Employe.AttendNo;
            EmpData.BIRTHDATE = Employe.BIRTHDATE;
            EmpData.Border_Number = Employe.Border_Number;
            EmpData.CompId = Employe.CompId;
            EmpData.EMAILADDRESS = Employe.EMAILADDRESS;
            EmpData.EMPLOYEE_NO = Employe.EMPLOYEE_NO;
            EmpData.EMPLOYMENT_DATE = Employe.EMPLOYMENT_DATE;
            EmpData.FIRSTNAME = Employe.FIRSTNAME;
            EmpData.FNameAr = Employe.FNameAr;
            EmpData.GENDER_ID = Employe.GENDER_ID;
            EmpData.Identity_Card_End_Date = Employe.Identity_Card_End_Date;
            EmpData.Identity_Location = Employe.Identity_Location;
            EmpData.Identity_Profession = Employe.Identity_Profession;
            EmpData.LASTNAME = Employe.LASTNAME;
            EmpData.LNameAr = Employe.LNameAr;
            EmpData.MIDDLENAME = Employe.MIDDLENAME;
            EmpData.MINISTRYCARDNO = Employe.MINISTRYCARDNO;
            EmpData.MINISTRYCARDNO_Expire = Employe.MINISTRYCARDNO_Expire;
            EmpData.MINISTRYCARDNO_From = Employe.MINISTRYCARDNO_From;
            EmpData.MINISTRYCARDTYPE_Id = Employe.MINISTRYCARDTYPE_Id;
            EmpData.MNameAr = Employe.MNameAr;
            EmpData.Mobile = Employe.Mobile;
            EmpData.NationalAddress = Employe.NationalAddress;
            EmpData.Nationality_Id = Employe.Nationality_Id;
            EmpData.National_address = Employe.National_address;
            EmpData.Passport_End_Date = Employe.Passport_End_Date;
            EmpData.Passport_No = Employe.Passport_No;
            EmpData.RelationOne = Employe.RelationOne;
            EmpData.RelationTwo = Employe.RelationTwo;
            EmpData.Relative_Person_One_Name = Employe.Relative_Person_One_Name;
            EmpData.Relative_Person_One_Tel = Employe.Relative_Person_One_Tel;
            EmpData.Relative_Person_Two_Name = Employe.Relative_Person_Two_Name;
            EmpData.Relative_Person_Two_Tel = Employe.Relative_Person_Two_Tel;
            EmpData.Religion_Id = Employe.Religion_Id;
            EmpData.Social_status_Id = Employe.Social_status_Id;
            EmpData.TELEPHONE = Employe.TELEPHONE;
            EmpData.GradeId = Employe.GradeId;
            EmpData.HealthInsurance = Employe.HealthInsurance;
            EmpData.GOSINo = Employe.GOSINo;
            if (Employe.PHOTO !=null)
            EmpData.PHOTO = Employe.PHOTO;
            db.SaveChanges();
               
            //}
         
            var Deparment = db.EMPLOYEMENTs.Where(x => x.EMPID == Employe.Employe_Id && x.IS_USED == true).FirstOrDefault();
            if(Deparment ==null|| Deparment.DEPT_ID != DEPT_ID || Deparment.JOB_DESCRIPTION_ID!= JOB_DESCRIPTION_ID)
            {
                db.Pr_Add_EMPLOYEMENT(JOB_DESCRIPTION_ID, DEPT_ID, Employe.EMPLOYMENT_DATE, Employe.Employe_Id, User.Identity.GetUserId());

            }
            var EmpManager = db.EmpManagers.Where(x => x.Employe_Id == Employe.Employe_Id).Any();
            if(EmpManager)
            {
                var UpEmpManager = db.EmpManagers.Where(x => x.Employe_Id == Employe.Employe_Id && x.InUse==true).FirstOrDefault();
                UpEmpManager.Employe_Id = Employe.Employe_Id;
                UpEmpManager.Manager_L1 = Manager_L1;
                UpEmpManager.Manager_L2 = Manager_L2;
                UpEmpManager.Manager_L3 = Manager_L3;
                db.SaveChanges();
            }
            if (Manager_L1 != null && !EmpManager)
            {
                EmpManager Empmanager = new EmpManager();
                Empmanager.Employe_Id = Employe.Employe_Id;
                Empmanager.Manager_L1 = Manager_L1;
                Empmanager.Manager_L2 = Manager_L2;
                Empmanager.Manager_L3 = Manager_L3;
                Empmanager.InUse = true;
                db.EmpManagers.Add(Empmanager);
                db.SaveChanges();

            }
            var EmployeId = EmpData.Employe_Id;
            var UserInfo = db.AspNetUsers.Where(x => x.EMPID == EmployeId).FirstOrDefault();
            if(UserInfo.UserName != EmpData.EMPLOYEE_NO)
            {
                UserInfo.UserName = EmpData.EMPLOYEE_NO;
                db.SaveChanges();
                ForgetPassword(EmpData.EMPLOYEE_NO, EmpData.EMPLOYEE_NO);

            }
            var Divition = db.Departments.Where(x => x.Department_Id == Deparment.DEPT_ID).FirstOrDefault();
            var Copany = db.DIVISIONs.Where(x => x.DIVISIONID == Divition.DIVISIONID).FirstOrDefault();
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", Employe.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", Employe.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", Employe.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1", Employe.BLOODTYPEID);
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name", Employe.Religion_Id);
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", Employe.Social_status_Id);
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME", Copany.COMPID);
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME", Divition.DIVISIONID);
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng", Deparment.DEPT_ID);
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", Deparment.JOB_DESCRIPTION_ID);
            ViewBag.Managers = db.Employes.ToList();
            ViewBag.selectedManager = db.EmpManagers.Where(x => x.Employe_Id == Employe.Employe_Id & x.InUse == true).FirstOrDefault();
            ViewBag.GradeId = new SelectList(db.Grades, "GradeId", "GradeName", Employe.GradeId);
            Employe Model = db.Employes.Find(Employe.Employe_Id);
            return PartialView("Edit", Model);
        }
        public void ForgetPassword(string UserName, string password)
        {
            ApplicationUser user = UserManager.FindByName(UserName);
            user.PasswordHash = UserManager.PasswordHasher.HashPassword(password);
            var model = db.AspNetUsers.Where(x => x.UserName == UserName).First();
            model.PasswordHash = user.PasswordHash;
            db.SaveChanges();
           
        }
        public JsonResult CheckEmpNumber(string EMPLOYEE_NO)
        {
            var model= db.Employes.Where(x=>x.EMPLOYEE_NO== EMPLOYEE_NO).ToList();
            if(model.Count > 0)
            {
                var Data = model.Select(x => new { x.EMPLOYEE_NO, x.Employe_Id, Name = x.FIRSTNAME + ' ' + x.MIDDLENAME + ' ' + x.LASTNAME }).First();
                return Json(new { check=true,data= Data }, JsonRequestBehavior.AllowGet);
            }
            else
            return Json(new { check = false }, JsonRequestBehavior.AllowGet);

        }
        // GET: Employes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Employe Employe = db.Employes.Find(id);
            if (Employe == null)
            {
                return HttpNotFound();
            }
            return View(Employe);
        }

        // POST: Employes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Employe Employe = db.Employes.Find(id);
            db.Employes.Remove(Employe);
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
