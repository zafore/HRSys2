

using Microsoft.AspNet.Identity;
using MVCEncrypt;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

using HRSys.Models;
using System.Net.Mail;

namespace HRSys.Controllers
{

       [OutputCache(NoStore = true, Duration = 0)]
    [Authorize]

    public class RequestsController : Controller
    {

        private saudicor_HREntities db = new saudicor_HREntities();

        //  public SqlConnection myConnection = new SqlConnection("Data Source=.;Initial Catalog=WorkFlow;User ID=test;Password=123;");



        public class FormPost
        {





            public int RequestID { get; set; }
            public int Request_Level_Id { get; set; }
            public int EmployeId { get; set; }

            public string Application_Requirement_Id { get; set; }
            public string S_Value { get; set; }
            public int? S_Shared_Table_Id_Value { get; set; }
            public string S_Date { get; set; }
            public string NewDrop { get; set; }

            public List<string> Application_Req_Details_Id { get; set; }


            public List<HttpPostedFileBase> files { get; set; }

        }
        public class ExpenseDetail
        {
            public System.DateTime ExpenseDate { get; set; }
            public decimal Amount { get; set; }
            public decimal VAT { get; set; }
            public decimal AmountIncludingVAT { get; set; }
            public int CURRENCY_ID { get; set; }
            public string ExpenseType { get; set; }
            public string Description { get; set; }
            public string InvoiceNo { get; set; }

        }
        public class FormPostDetails
        {

        }
        public class ApplicationList
        {
            public int ApplicationId { get; set; }
            public string ApplicationName { get; set; }

        }

        public class ApplicationData
        {




            public int EmpId { get; set; }
            public string FullName { get; set; }
            public int Application_Id { get; set; }
            public string Application_Name_Eng { get; set; }
            public string Application_Name_Ar { get; set; }
            public Nullable<int> Department_Id { get; set; }
            public Nullable<bool> Application_In_Use { get; set; }
            public string Department_Name_Ar { get; set; }
            public string Department_Name_Eng { get; set; }
            public List<ApplicationLevel> ApplicationLevels { get; set; }







        }
        public class ApplicationLevel
        {
            public int Application_Level_Id { get; set; }
            public Nullable<int> Application_Id { get; set; }
            public Nullable<int> Archives_master_Id { get; set; }
            public string Application_Level_Name { get; set; }
            public int Application_Level_Index { get; set; }
            public bool Can_Show_Attach { get; set; }
            public bool Can_End_Request { get; set; }
            public bool Can_Return { get; set; }
            public bool Can_Reject { get; set; }
            public bool Can_Conversion { get; set; }
            public Nullable<bool> Application_Level_InUse { get; set; }
            public Nullable<System.DateTime> Application_Level_Up_Date { get; set; }
            public Nullable<int> Application_Level_Up_EmpId { get; set; }
            public List<LevelAssign> LevelAssigns { get; set; }
            public List<ApplRequirement> Requerments { get; set; }
        }
        public class ApplRequirement
        {
            public int Application_Requirement_Id { get; set; }


            public int Tools_Id { get; set; }
            public bool Is_Required { get; set; }
            public int? Shared_Table_Id { get; set; }
            public string Tool_Name { get; set; }
            public string Column_Name_Value { get; set; }
            public string FixId { get; set; }
            public string FnRun { get; set; }
            public Displaylink Displaylinks { get; set; }
            public IEnumerable<Requerment_Detail> Requerment_Details { get; set; }
            public IEnumerable<Shared_Data> Shared_Datas { get; set; }
            public bool? UseMin { get; set; }
        }
        public class Displaylink
        {


            public int DisplaylinkId { get; set; }
            public string DisplaylinkName { get; set; }
            public string DisplayFunction { get; set; }
        }
        public class Requerment_Detail
        {

            public string Shared_Table_Column { get; set; }
            public string Shared_Table_Name { get; set; }
            public string Shared_Table_Name_displayed { get; set; }
            public string Shared_Table_Value { get; set; }
            public int Application_Req_Details_Id { get; set; }
            public int Application_Requirement_Id { get; set; }
            public string App_Req_D_Value { get; set; }
            public string Img_Url { get; set; }
            public Nullable<bool> Tool_In_Use { get; set; }

        }
        public class LevelAssign
        {
            public int Application_Level_Assigned_Id { get; set; }
            public int Application_Level_Id { get; set; }
            public Nullable<int> Assigned_To_Emp_Id { get; set; }
            public Nullable<int> Assigned_To_Manager_Type_Id { get; set; }

            public Nullable<bool> Assigned_In_Use { get; set; }

        }
        public class Shared_Data
        {

            public string Name { get; set; }
            public string Value_Id { get; set; }
        }
        // GET: Requests
        public ActionResult My_Request()
        {

            int EmpId = int.Parse(User.GetEmpId());
            var requests = db.Requests.Where(x=>x.IsDeleted ==null).Include(r => r.Request_Level).Include(r => r.Request_Status).Include(r => r.Application).Include(r => r.Employe).Include(r => r.Employe).Where(x => x.Assigned_From_Emp_Id == EmpId);
            return View(requests.ToList());

        }
        
        public ActionResult RequestArchive()
        {


            return View();

        }
        public JsonResult SearchRequestArchive(int? Request_ID, string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID, int? Request_Status_Id)
        {
            var EmpId = int.Parse(User.GetEmpId());
            var model = db.PrRequestArchive(Request_ID, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EmpId, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).Where(x => Request_Status_Id == null || Request_Status_Id == x.Request_Status_Id).OrderByDescending(x => x.Request_ID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]

        public ActionResult New_Request()
        {

            ViewBag.Department_Id = new SelectList(db.PrgetDepartmentinWorkFlow(), "Department_Id", "Department_Name_Eng");
            return View();

        }
        [HttpPost]
        public ActionResult New_Request(string ddlRequest)
        {

            Session["appId"] = ddlRequest;

            return RedirectToAction("RequestForm");

        }
        [HttpGet]
        public JsonResult GetApplicationByDepId(int? id)
        { var IsAdmin = false;
            if (User.IsInRole("DepManager") || User.IsInRole("Admin"))
            {
                IsAdmin = true;
            }
            if (id != null)
            {
                var model = db.Applications.Where(x => x.Department_Id == id && x.Application_In_Use == true).Select(x => new ApplicationList
                {
                    ApplicationId = x.Application_Id,
                    ApplicationName = x.Application_Name_Eng

                }
                ).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (IsAdmin)
                {
                    var model = db.Applications.Where(x => x.Application_In_Use == true).Select(x => new ApplicationList
                    {
                        ApplicationId = x.Application_Id,
                        ApplicationName = x.Application_Name_Eng

                    }
                  ).ToList();
                    return Json(model, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var model = db.Applications.Where(x => x.Application_In_Use == true && x.Application_Id != 3027 && x.Application_Id != 3028).Select(x => new ApplicationList
                    {
                        ApplicationId = x.Application_Id,
                        ApplicationName = x.Application_Name_Eng

                    }
             ).ToList();
                    return Json(model, JsonRequestBehavior.AllowGet);
                }
              
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        public PartialViewResult GetRequestForm(int ApplicationId)
        {



            ViewBag.Application_Id = ApplicationId;
            var EmpId = int.Parse(User.GetEmpId());
            ViewBag.EmpId = EmpId;

            var EmpEnfo = db.Employes.Where(x => x.Employe_Id == EmpId).FirstOrDefault();
            var FullName = EmpEnfo.FIRSTNAME + " " + EmpEnfo.LASTNAME + " " + EmpEnfo.EMPLOYEE_NO;
            var Emp_Full_Name = User.GetFullName();
            var modelData = db.Applications.Where(x => x.Application_In_Use == true && x.Application_Id == ApplicationId);
            var Level = db.Application_Levels.Where(x => x.Application_Id == ApplicationId && x.Application_Level_Index == 0 && x.Application_Level_InUse == true).First();

            var model = db.Applications.Where(x => x.Application_In_Use == true && x.Application_Id == ApplicationId)
                   .Select(x => new ApplicationData
                   {

                       Application_Id = x.Application_Id,
                       Application_In_Use = x.Application_In_Use,
                       FullName = FullName,
                       EmpId = EmpId,
                       Application_Name_Ar = x.Application_Name_Ar,
                       Application_Name_Eng = x.Application_Name_Eng,
                       Department_Id = x.Department_Id,
                       Department_Name_Ar = x.Department.Department_Name_Ar,
                       Department_Name_Eng = x.Department.Department_Name_Eng,
                       ApplicationLevels = db.Application_Levels.Where(l => l.Application_Id == x.Application_Id && l.Application_Level_Index == 0 && l.Application_Level_InUse == true).Select(l => new ApplicationLevel
                       {
                           Application_Id = l.Application_Id, Application_Level_Id = l.Application_Level_Id, Application_Level_Index = l.Application_Level_Index, Application_Level_InUse = l.Application_Level_InUse, Application_Level_Name = l.Application_Level_Name, Archives_master_Id = l.Archives_master_Id, Can_Conversion = l.Can_Conversion, Can_End_Request = l.Can_End_Request, Can_Reject = l.Can_Reject, Can_Return = l.Can_Return, Can_Show_Attach = l.Can_Show_Attach,

                           Requerments = db.Application_Requirement.Where(r => r.Application_Level_Id == l.Application_Level_Id && r.In_Start == true && r.Application_Requirement_In_Use == true).OrderBy(d => d.DisplayIndex).Select(r => new ApplRequirement
                           {
                               Application_Requirement_Id = r.Application_Requirement_Id,
                               Column_Name_Value = r.Column_Name_Value,
                               Is_Required = r.Is_Required,
                               Shared_Table_Id = r.Shared_Table_Id,
                               Tools_Id = r.Tools_Id,
                               UseMin = r.UseMin,
                               FixId = r.FixId, FnRun = r.FnRun,
                               Displaylinks = db.DisplayLinks.Where(t => t.DisplaylinkId == r.DisplaylinkId).Select(t => new Displaylink { DisplayFunction = t.DisplayFunction, DisplaylinkId = t.DisplaylinkId, DisplaylinkName = t.DisplaylinkName }).FirstOrDefault(),
                               Requerment_Details = db.Application_Requirement_Details.Where(d => d.Application_Requirement_Id == r.Application_Requirement_Id).Select(d => new Requerment_Detail
                               {
                                   Application_Requirement_Id = d.Application_Requirement_Id,
                                   Application_Req_Details_Id = d.Application_Req_Details_Id,
                                   App_Req_D_Value = d.App_Req_D_Value,


                               }).ToList()
                           }).ToList(),

                           LevelAssigns = db.Application_Level_Assigned.Where(s => s.Application_Level_Id == l.Application_Level_Id && s.Assigned_In_Use == true).Select(s => new LevelAssign { Application_Level_Assigned_Id = s.Application_Level_Assigned_Id, Application_Level_Id = s.Application_Level_Id, Assigned_In_Use = s.Assigned_In_Use, Assigned_To_Emp_Id = s.Assigned_To_Emp_Id, Assigned_To_Manager_Type_Id = s.Assigned_To_Manager_Type_Id }).ToList()
                       }).ToList()
                   }

                             ).ToList();







            ViewBag.directManager = db.EmpManagers.Where(x => x.Employe_Id == EmpId && x.InUse == true).FirstOrDefault();
            ViewBag.ApplicationData = model;
            return PartialView("RequestForm", modelData.ToList());

        }
        public ActionResult WorkFlowReport()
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
            ViewBag.Request_Status_Id= new SelectList(db.Request_Status, "Request_Status_Id", "Request_Status_Eng"); 
            return View();

         

        }
        public JsonResult SearchWorkFlowReport(int? Request_ID, string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID,int? Request_Status_Id)
        {
   
            var model = db.PrAllRequest(Request_ID, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).Where(x=> Request_Status_Id ==null || Request_Status_Id== x.Request_Status_Id).OrderByDescending(x => x.Request_ID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        public PartialViewResult RedirectRequest(int Request_ID, string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {

            var model = db.PrAllRequest(Request_ID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null).OrderByDescending(x => x.Request_ID).First();
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes.Select(x => new { x.Employe_Id, FIRSTNAME = x.FIRSTNAME + " " + x.MIDDLENAME + " " + x.LASTNAME }).ToList(), "Employe_Id", "FIRSTNAME");
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels.Where(x => x.Application_Level_InUse == true && x.Application_Id== model.Application_Id), "Application_Level_Id", "Application_Level_Name");
            return PartialView(model);

        }
        [HttpPost]
        public JsonResult RedirectRequest(int Request_ID, int? Request_Level_Id,int Application_Level_Id,int Assigned_To_Emp_Id)
        {
            var Request = db.Requests.Where(x => x.Request_ID == Request_ID).First();
            Request.Is_End = false;
            Request.IsDeleted = null;
            Request.Request_Status_Id = 4;
            db.SaveChanges();
            if(Request_Level_Id !=null)
            {
                var RequestLevel = db.Request_Level.Where(x => x.Request_Level_Id == Request_Level_Id).First();
                RequestLevel.In_Use = false;
                RequestLevel.Action_Date = System.DateTime.Now.AddHours(9);
                RequestLevel.Request_Details_Status_Id = 3;
            }
            Request_Level NewRequestLevel = new Request_Level();
            NewRequestLevel.Request_ID = Request_ID;
            NewRequestLevel.Application_Level_Id = Application_Level_Id;
            NewRequestLevel.Assigned_To_Emp_Id = Assigned_To_Emp_Id;
            NewRequestLevel.Assigned_Date = System.DateTime.Now.AddHours(9);
            NewRequestLevel.Request_Details_Status_Id = 8;
            NewRequestLevel.In_Use = true;
            db.Request_Level.Add(NewRequestLevel);
            db.SaveChanges();


            var model = db.PrAllRequest(Request_ID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null).OrderBy(x => x.FullName).OrderByDescending(x => x.Request_ID).ToList();
            ViewBag.Assigned_To_Emp_Id = new SelectList(db.Employes.Select(x => new { x.Employe_Id, FIRSTNAME = x.FIRSTNAME + " " + x.MIDDLENAME + " " + x.LASTNAME }).ToList(), "Employe_Id", "FIRSTNAME");
            ViewBag.Application_Level_Id = new SelectList(db.Application_Levels.Where(x => x.Application_Level_InUse == true && x.Application_Id == Request.Application_Id), "Application_Level_Id", "Application_Level_Name");
            return Json(model,JsonRequestBehavior.AllowGet);


        }

        [HttpPost]
        public ActionResult RequestForm(List<FormPost> collection, int Application_Id, int Assigned_To_Emp_Id, List<ExpenseDetail> TbExpenseDetails)
        {

            int EmployeId = int.Parse(User.GetEmpId());

            var Emp_Full_Name = User.GetFullName();
            var modelData = db.Applications.Where(x => x.Application_In_Use == true && x.Application_Id == Application_Id);
            Request model = new Models.Request();
            model.Application_Id = Application_Id;
            model.Is_Complate = false;
            model.Is_End = false;
            model.Request_Date = System.DateTime.Now.AddHours(9);
            model.Request_Status_Id = 2;
            model.Assigned_From_Emp_Id = EmployeId;
            db.Requests.Add(model);
            db.SaveChanges();

            int RequestID = model.Request_ID;
            int Application_Requirement_Id;
            int applicationLevel;
            var Expenses = TbExpenseDetails.Where(x => x.ExpenseType != null).ToList();
            if (Expenses.Count > 0)
            {
                var Vatinfo = db.Vats.Where(x => x.VatInUse == true).FirstOrDefault();
                TbExpense addExp = new TbExpense();
                addExp.Request_ID = RequestID;
                db.TbExpenses.Add(addExp);
                db.SaveChanges();

                foreach (var item in Expenses)
                {
                    TbExpenseDetail Expdetails = new TbExpenseDetail();
                    Expdetails.ExpenseType = item.ExpenseType;
                    Expdetails.ExpenseId = addExp.ExpenseId;
                    Expdetails.Amount = item.Amount;
                    Expdetails.VatID = Vatinfo.VatID;
                    Expdetails.ExpenseDate = item.ExpenseDate;
                    Expdetails.InvoiceNo = item.InvoiceNo;
                    Expdetails.AmountIncludingVAT = item.AmountIncludingVAT;
                 
                    Expdetails.VAT = item.VAT;
                    db.TbExpenseDetails.Add(Expdetails);
                    db.SaveChanges();

                }
            }



            var appLevel = (from e in db.Application_Levels where e.Application_Id == Application_Id && e.Application_Level_Index == 0 select e).First();
            applicationLevel = appLevel.Application_Level_Id;
            Request_Level AddRequestLevel = new Request_Level();
            AddRequestLevel.Request_ID = RequestID;
            AddRequestLevel.Assigned_Date = System.DateTime.Now.AddHours(9);
            AddRequestLevel.Request_Details_Status_Id = 5;
            AddRequestLevel.Application_Level_Id = appLevel.Application_Level_Id;
            AddRequestLevel.Assigned_To_Emp_Id = EmployeId;
            AddRequestLevel.In_Use = false;

            db.Request_Level.Add(AddRequestLevel);
            db.SaveChanges();
            var NextLevel = db.Fu_Next_Level(Application_Id, 0).First();
            Request_Level AddNextLevel = new Request_Level();
            AddNextLevel.Request_ID = RequestID;
            AddNextLevel.Assigned_Date = System.DateTime.Now.AddHours(9);
            AddNextLevel.Assigned_To_Emp_Id = Assigned_To_Emp_Id;
            AddNextLevel.Request_Details_Status_Id = 8;
            AddNextLevel.Application_Level_Id = NextLevel.Application_Level_Id;
            AddNextLevel.In_Use = true;
            db.Request_Level.Add(AddNextLevel);
            db.SaveChanges();
            var AssignToList = db.Pr_Add_Level_Assign(appLevel.Application_Level_Id, EmployeId, AddNextLevel.Request_Level_Id).ToList();



            var LevelName = db.Application_Levels.Where(x => x.Application_Level_Id == NextLevel.Application_Level_Id).FirstOrDefault();
            var EmpInfo = db.Employes.Where(x => x.Employe_Id == EmployeId).First();
            var RequesterName = EmpInfo.FIRSTNAME + " " + EmpInfo.LASTNAME + "  " + EmpInfo.EMPLOYEE_NO + "-" + model.Request_ID;
            var body = "New Request waiting for you from " + RequesterName + " Request for " + LevelName.Application.Application_Name_Eng;
            var subject = "New Request waiting for you from " + RequesterName;
            foreach (var item in AssignToList)
            {
                AddWorkFlowNotification(subject, body, EmployeId, item.Assigned_To_Emp_Id.Value);
            }

            body = "Your Request No. " + model.Request_ID + " Request for " + LevelName.Application.Application_Name_Eng + " is Pending ";
            subject = "Your Request No. " + model.Request_ID + " Request for " + LevelName.Application.Application_Name_Eng + " is Pending ";
            AddWorkFlowNotification(subject, body, null, EmployeId);
            int Request_Level_Id = AddRequestLevel.Request_Level_Id;
            var Requestmodel = (from e in db.Request_Level where e.Request_Level_Id == Request_Level_Id select e).First();
            int Application_Level_Index = Requestmodel.Application_Levels.Application_Level_Index;
            foreach (var x in collection)
            {
                Application_Requirement_Id = int.Parse(x.Application_Requirement_Id);
                int? Application_Req_Details_Id = null;
                int? S_Shared_Table_Id_Value = null;
                int? sharedTableId = null;
                int? NewDrop = null;
                if (x.S_Shared_Table_Id_Value != null)
                {
                    S_Shared_Table_Id_Value = x.S_Shared_Table_Id_Value;
                    sharedTableId = db.Application_Requirement.Where(m => m.Application_Requirement_Id == Application_Requirement_Id).First().Shared_Table.Shared_Table_Id;


                }

                DateTime? S_Date = null;
                if (x.S_Date != null)
                    S_Date = DateTime.Parse(x.S_Date);
                if (x.NewDrop != null)
                    NewDrop = int.Parse(x.NewDrop);

              var Request_Details =db.Pr_Add_Request_Details(Application_Requirement_Id, RequestID, NewDrop, sharedTableId, x.S_Shared_Table_Id_Value.ToString(), x.S_Value, S_Date, Request_Level_Id).First();

                if (x.Application_Req_Details_Id != null)
                {
                    foreach (var Details in x.Application_Req_Details_Id.Select((value, index) => new { value, index }))
                    {
                        // Details.value
                        Check_List_Details CkD = new Check_List_Details();
                        CkD.Application_Requirement_Id = Application_Requirement_Id;
                        CkD.Check_List_Value = int.Parse(Details.value);
                        CkD.Request_ID = RequestID;
                        db.Check_List_Details.Add(CkD);
                        db.SaveChanges();

                    }


                }
                if (x.files != null)
                {
                    foreach (var file in x.files)
                    {
                        if (file != null)
                        {
                            if (file.ContentLength > 0)
                            {
                                var fileName = Path.GetFileName(file.FileName);
                                string time = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Millisecond.ToString();

                                FileInfo fileInfo = new FileInfo(file.FileName);
                                var FileName = time + fileInfo;

                                var path = Path.Combine(Server.MapPath("~/Files/Request"), FileName);
                                file.SaveAs(path);
                                db.Pr_Add_Request_Details_Attach(Request_Details.Request_Details_Id, RequestID, Application_Requirement_Id, FileName, file.FileName, System.DateTime.Now, EmployeId, Request_Level_Id);


                            }
                        }
                    }
                }

            }
        

    






            //    db.Pr_Request_Level_Process(Application_Id, RequestID, 0, applicationLevel, 5, Request_Level_Id, EmployeId);

            return RedirectToAction("My_Request");

       

            
            


        }
        public bool AddWorkFlowNotification(string NotificationSubject, string NotificationBody,int? FromEmp,int ToEmp)
        {
            try
            {
                var Emp = db.Employes.Where(x => x.Employe_Id == ToEmp).First();
                var URL = "<a href ='http://hr.dt-apps.com/'>http://hr.dt-apps.com/</a>";
                 Notification model = new Models.Notification();
                model.NotificationAppId = 2;
                model.InUse = true;
                model.NotificationSubject = NotificationSubject;
                model.NotificationBody = NotificationBody+" " + URL;
                model.CrEmpID = FromEmp;
                model.CrDate = DateTime.Now.AddHours(9);
                model.SendEmail = true;
                model.ControllerName = "Requests";
                model.PageName = "My_Inbox";
                db.Notifications.Add(model);
                db.SaveChanges();
                Notifier Notifier = new Notifier();
                Notifier.NotificationId = model.NotificationId;
                Notifier.EmpId = ToEmp;
                Notifier.IsRead = false;
                db.Notifiers.Add(Notifier);
                db.SaveChanges();

                if (Emp.EMAILADDRESS != null)
                {
                   bool Resul= SendEmail(Emp.EMAILADDRESS, model.NotificationSubject, model.NotificationBody);
                    if(Resul)
                    {
                        var isSend = db.Notifiers.Where(x => x.NotifierId == Notifier.NotifierId).First();
                        isSend.IsSend = true;
                        db.SaveChanges();

                    }
                        }
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }

        }
        public bool SendEmail(string Email, string Subject, string Body)
        {

            MailMessage msg = new MailMessage();

            //new MailAddress(
            msg.To.Add(Email);


            msg.From = new MailAddress("Notification@desert-technologies.com");
            msg.Subject = Subject;
            msg.Body = Body ;
            msg.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("Notification@desert-technologies.com", "techDes_951@");
            //mySmtpClient.Credentials = New System.Net.NetworkCredential("email@domain.com", "password", "domain.com")
            // client.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
            client.Port = 25;

            client.Host = "smtp.office365.com";
            //client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.EnableSsl = true;

            try
            {
                client.Send(msg);
                //lblText.Text = "Message Sent Succesfully";
                return true;
            }
            catch (Exception ex)
            {
                return false;
                // lblText.Text = ex.ToString();
            }

        }
    
    // GET: Requests/Details/5

    public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Request request = db.Requests.Find(id);
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }

        // GET: Requests/Create
        public ActionResult Create()
        {
            ViewBag.Request_Status_Id = new SelectList(db.Request_Status, "Request_Status_Id", "Request_Status_Eng");
            ViewBag.Assigned_From_Emp_Id = new SelectList(db.Employes, "Employe_Id", "Emp_F_Name");
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng");
            return View();
        }

        // POST: Requests/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public ActionResult Create([Bind(Include = "Request_ID,Application_Id,Assigned_From_Emp_Id,Request_Status_Id,Request_Date,End_Date,Is_End,Is_Complate,Complate_Date")] Request request)
        {
            
                if (ModelState.IsValid)
                {
                    db.Requests.Add(request);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }

                ViewBag.Request_Status_Id = new SelectList(db.Request_Status, "Request_Status_Id", "Request_Status_Eng", request.Request_Status_Id);
                ViewBag.Assigned_From_Emp_Id = new SelectList(db.Employes, "Employe_Id", "Emp_F_Name", request.Assigned_From_Emp_Id);
                ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", request.Application_Id);
                return View(request);
            
         
        }

        // GET: Requests/Edit/5
        public ActionResult Edit(int? id)
        {
           if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Request request = db.Requests.Find(id);
                if (request == null)
                {
                    return HttpNotFound();
                }
                ViewBag.Request_Status_Id = new SelectList(db.Request_Status, "Request_Status_Id", "Request_Status_Eng", request.Request_Status_Id);
                ViewBag.Assigned_From_Emp_Id = new SelectList(db.Employes, "Employe_Id", "Emp_F_Name", request.Assigned_From_Emp_Id);
                ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", request.Application_Id);
                return View(request);
           
        }

        // POST: Requests/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Request_ID,Application_Id,Assigned_From_Emp_Id,Request_Status_Id,Request_Date,End_Date,Is_End,Is_Complate,Complate_Date")] Request request)
        {
            if (ModelState.IsValid)
            {
                //db.Entry(request).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Request_Status_Id = new SelectList(db.Request_Status, "Request_Status_Id", "Request_Status_Eng", request.Request_Status_Id);
            ViewBag.Assigned_From_Emp_Id = new SelectList(db.Employes, "Employe_Id", "Emp_F_Name", request.Assigned_From_Emp_Id);
            ViewBag.Application_Id = new SelectList(db.Applications, "Application_Id", "Application_Name_Eng", request.Application_Id);
            return View(request);
        }

        // GET: Requests/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Request request = db.Requests.Find(id);
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }

        // POST: Requests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Request request = db.Requests.Find(id);
            db.Requests.Remove(request);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public JsonResult GetSharedTable(int id)
        {
            var shareid = (from e in db.Application_Requirement where e.Application_Requirement_Id == id select e).First().Shared_Table_Id;
         var model=   db.Pr_Shared_Tabel_Data().Where(q => q.Shared_Table_Id == shareid).OrderBy(x=>x.Drop_Name);
            return Json(model, JsonRequestBehavior.AllowGet);

        }
      
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult My_Request_Details(int AppId)
        {
            var request_Level = db.Request_Level.Where(x => x.Request_ID == AppId && x.Application_Levels.Application_Level_InUse==true).Include(r => r.Application_Levels).Include(r => r.Request);
            return View(request_Level.ToList());
        }

        public PartialViewResult My_Request_DetailsView(int AppId)
        {
            var request_Level = db.Request_Level.Where(x => x.Request_ID == AppId).Include(r => r.Application_Levels).Include(r => r.Request);
            return PartialView("My_Request_Details", request_Level.ToList());
        }
        public ActionResult My_Inbox()
        {
           
                int EmpId = int.Parse(User.GetEmpId());
               var  requests = db.Pr_User_Inbox(EmpId).ToList();
                return View(requests);
            
          
        }
        [Authorize]
        public JsonResult InboxCount()
        {

            int EmpId = int.Parse(User.GetEmpId());
            var requests = db.Pr_User_Inbox(EmpId).Count();
            return Json(new{CountRequest=requests},JsonRequestBehavior.AllowGet);
           

        }
        [MVCDecryptFilter(secret = "mySecret")]
        public ActionResult Request_Process(int ReqLevel ,int Request_ID)
        {
           
                var Request_Level_View = db.Request_Level.Where(x => x.Request_Level_Id == ReqLevel).Include(r => r.Application_Levels).Include(r => r.Employe).Include(r => r.Employe1).Include(r => r.Request);
                var Application_Level_Id = Request_Level_View.First().Application_Level_Id;
                var ActionR = db.Application_Levels.Where(x => x.Application_Level_Id == Application_Level_Id);
            var nextLevelIndex = ActionR.First().Application_Level_Index ;
            var NexLevel = db.Fu_Next_Level(ActionR.First().Application_Id, nextLevelIndex).FirstOrDefault();
             ViewBag.NextLevel = NexLevel;
            if (NexLevel != null)
            {
                var NextLeveleAssgin = db.Application_Level_Assigned.Where(x => x.Application_Level_Id == NexLevel.Application_Level_Id && x.Assigned_In_Use == true).ToList();
                ViewBag.NextLeveleAssgin = NextLeveleAssgin;
            }
            else
            {
                ViewBag.NextLeveleAssgin = null;
            }
           
         
            ViewBag.ActionR = ActionR;
         ViewBag.Request_Level_Id = ReqLevel;
           ViewBag.FirstLevel= db.Request_Level.Where(x => x.Request_ID == Request_ID ).Include(r => r.Application_Levels).Include(r => r.Employe).Include(r => r.Employe1).Include(r => r.Request).ToList();
            var Request_Level = db.Request_Level.Where(x => x.Request_ID == Request_ID).Include(r => r.Application_Levels).Include(r => r.Employe).Include(r => r.Employe1).Include(r => r.Request).ToList();
            return View(Request_Level_View);
         
           
        }
        [HttpPost]
        public ActionResult Level_Post(List<FormPost> collection,int? ActionStatus,int? Assigned_To_Emp_Id,int Request_Level_Id)
        {
         


                int Application_Requirement_Id;
          
                int? Application_Req_Details_Id = null;
                int? S_Shared_Table_Id_Value = null;
                int? sharedTableId = null;
                int? NewDrop = null;
                int? EmployeId = null;
            if (collection != null)
            {
                foreach (var x in collection)
                {
                    Application_Requirement_Id = int.Parse(x.Application_Requirement_Id);
                    Request_Level_Id = int.Parse(x.Request_Level_Id.ToString());
                    EmployeId = int.Parse(x.EmployeId.ToString());
                    if (x.S_Shared_Table_Id_Value != 0)
                    {
                        S_Shared_Table_Id_Value = x.S_Shared_Table_Id_Value;
                        //   sharedTableId = db.Application_Requirement.Where(m => m.Application_Requirement_Id == Application_Requirement_Id && m.Shared_Table_Id== S_Shared_Table_Id_Value).First().Shared_Table.Shared_Table_Id;


                    }
                    DateTime? S_Date = null;
                    if (x.S_Date != null)
                        S_Date = DateTime.Parse(x.S_Date);
                    if (x.NewDrop != null)
                        NewDrop = int.Parse(x.NewDrop);

                   var Request_Details = db.Pr_Add_Request_Details(Application_Requirement_Id, x.RequestID, NewDrop, sharedTableId, x.S_Shared_Table_Id_Value.ToString(), x.S_Value, S_Date, x.Request_Level_Id).FirstOrDefault();

                    if (x.Application_Req_Details_Id != null)
                    {
                        foreach (var Details in x.Application_Req_Details_Id.Select((value, index) => new { value, index }))
                        {
                            // Details.value
                            Check_List_Details CkD = new Check_List_Details();
                            CkD.Application_Requirement_Id = Application_Requirement_Id;
                            CkD.Check_List_Value = int.Parse(Details.value);
                            CkD.Request_ID = x.RequestID;
                            db.Check_List_Details.Add(CkD);
                            db.SaveChanges();

                        }


                    }
                    if (x.files != null)
                    {
                        foreach (var file in x.files)
                        {

                            if (file !=null)
                            {
                                var fileName = Path.GetFileName(file.FileName);
                                string time = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Millisecond.ToString();

                                FileInfo fileInfo = new FileInfo(file.FileName);
                                var FileName = time + fileInfo;

                                var path = Path.Combine(Server.MapPath("~/Files/Request"), FileName);
                                file.SaveAs(path);
                                db.Pr_Add_Request_Details_Attach(Request_Details.Request_Details_Id, x.RequestID, Application_Requirement_Id, FileName, file.FileName, System.DateTime.Now.AddHours(9), x.EmployeId, x.Request_Level_Id);


                            }

                        }
                    }
                    }
                }
            
                var modelData = db.Request_Level.Where(x => x.Request_Level_Id == Request_Level_Id).First();
            modelData.In_Use = false;
            modelData.Action_Date = System.DateTime.Now.AddHours(9);
            modelData.Request_Details_Status_Id = ActionStatus;
            db.SaveChanges();
            var Application_Level_Id = modelData.Application_Level_Id.Value;
            var Request_ID = modelData.Request_ID.Value;
            var Assigned_From_Emp_Id = modelData.Request.Assigned_From_Emp_Id.Value;
            var Applicationlevel = db.Application_Levels.Where(x => x.Application_Level_Id == Application_Level_Id).FirstOrDefault();
            if (Applicationlevel.ProcuderName != null && ActionStatus == 5)
              Runprocedure(Assigned_From_Emp_Id, Request_ID, Application_Level_Id);
            if (ActionStatus == 5)
            {
                var LevelData = db.Application_Levels.Where(x => x.Application_Level_Id == modelData.Application_Level_Id).FirstOrDefault();
                //    db.Pr_Request_Level_Process(modelData.Request.Application_Id, modelData.Request_ID, modelData.Application_Levels.Application_Level_Index, modelData.Application_Level_Id, ActionStatus, modelData.Request_Level_Id, EmployeId);
                var NextLevel = db.Fu_Next_Level(LevelData.Application_Id, LevelData.Application_Level_Index).FirstOrDefault();

                if (NextLevel != null)
                {
                    Request_Level AddNextLevel = new Request_Level();
                    AddNextLevel.Request_ID = modelData.Request_ID;
                    AddNextLevel.Assigned_Date = System.DateTime.Now.AddHours(9);
                    AddNextLevel.Assigned_To_Emp_Id = Assigned_To_Emp_Id;
                    AddNextLevel.Request_Details_Status_Id = 8;
                    AddNextLevel.Application_Level_Id = NextLevel.Application_Level_Id;
                    AddNextLevel.In_Use = true;
                    db.Request_Level.Add(AddNextLevel);
                    db.SaveChanges();
                    var Request = db.Requests.Where(x => x.Request_ID == modelData.Request_ID).First();
                    Request.Is_End = true;
                    Request.Request_Status_Id = 4;
                    db.SaveChanges();
                    var LevelName = db.Application_Levels.Where(x => x.Application_Level_Id == AddNextLevel.Application_Level_Id).FirstOrDefault();
                    var EmpInfo = db.Employes.Where(x => x.Employe_Id == Request.Assigned_From_Emp_Id).First();
                    var RequesterName = EmpInfo.FIRSTNAME + " " + EmpInfo.LASTNAME + "  " + EmpInfo.EMPLOYEE_NO + "-" + AddNextLevel.Request.Request_ID;
                    var body = "New Request waiting for you from " + RequesterName + " Request for " + LevelName.Application.Application_Name_Eng;
                    var subject = "New Request waiting for you from " + RequesterName;
                    AddWorkFlowNotification(subject, body,  Request.Assigned_From_Emp_Id.Value, Assigned_To_Emp_Id.Value);

                    if (LevelName.HiddenLevel != true)
                    {
                        body = "Your Request No. " + AddNextLevel.Request.Request_ID + " Request for " + LevelName.Application.Application_Name_Eng + " is " + modelData.Request_Details_Status.Request_Details_Status_Eng;
                        subject = "Your Request No. " + AddNextLevel.Request.Request_ID + " is " + modelData.Request_Details_Status.Request_Details_Status_Eng;
                        AddWorkFlowNotification(subject, body, null, Request.Assigned_From_Emp_Id.Value);
                    }
                    //AddWorkFlowNotification(LevelName, Request.Assigned_From_Emp_Id.Value, Assigned_To_Emp_Id.Value);
                }
                else
                {
                    var Request = db.Requests.Where(x => x.Request_ID == modelData.Request_ID).First();
                    Request.Is_End = true;
                    Request.Request_Status_Id = 5;
                    db.SaveChanges();
                    var body = "Your Request No. " + Request.Request_ID + " Request for " + Request.Application.Application_Name_Eng + "  " + Request.Request_Status.Request_Status_Eng;
                    var subject = "Your Request No. " + Request.Request_ID + "  " + Request.Request_Status.Request_Status_Eng;
                    AddWorkFlowNotification(subject, body, null, Request.Assigned_From_Emp_Id.Value);

                }
            }else
            {
                var Request = db.Requests.Where(x => x.Request_ID == modelData.Request_ID).First();
                Request.Is_End = true;
                Request.Request_Status_Id = 5;
                db.SaveChanges();
                var body = "Your Request No. " + Request.Request_ID + " Request for " + Request.Application.Application_Name_Eng + "  " + modelData.Request_Details_Status.Request_Details_Status_Eng;
                var subject = "Your Request No. " + Request.Request_ID + "  " + modelData.Request_Details_Status.Request_Details_Status_Eng;
                AddWorkFlowNotification(subject, body, null, Request.Assigned_From_Emp_Id.Value);

            }
      
         
            return RedirectToAction("My_Inbox");

        }
        public void Runprocedure(int EmpId, int Request_ID, int Application_Level_Id)
        {
            DataTable dt = new DataTable();
            var Level = db.Application_Levels.Where(x => x.Application_Level_Id == Application_Level_Id).FirstOrDefault();
            var LevelDetail = db.ApplicationProcuderDetails.Where(x => x.Application_Level_Id == Application_Level_Id).ToList();
            var Details = db.FnRequest_Details(Request_ID).Where(x=>x.S_Value !=null).ToList();
            foreach (var item in LevelDetail)
            {
                dt.Columns.Add(item.ColumnName, typeof(string));
            }
            DataRow row = dt.NewRow();
            foreach (var item in LevelDetail)
            {
                string Value = Details.Where(x => x.Application_Requirement_Id == item.Application_Requirement_Id).Select(m => m.S_Value.ToString()).FirstOrDefault().ToString();
                row[item.ColumnName] = Value;
                
            }
            dt.Rows.Add(row);
            var parameter = new SqlParameter("@InsertTable", SqlDbType.Structured);
            if (dt.Rows.Count > 0)
            {
               
                parameter.TypeName = Level.TBName;
                parameter.Value = dt;

            }

            var PEmpId = new SqlParameter("@EmpId", SqlDbType.NVarChar);
            PEmpId.Value = EmpId;
            var PRequest_ID = new SqlParameter("@Request_ID", SqlDbType.NVarChar);
            PRequest_ID.Value = Request_ID;
  
            if (dt.Rows.Count > 0)
            {
                string Exqu = "exec " + Level.ProcuderName + " @InsertTable,@EmpId,@Request_ID";
                db.Database.ExecuteSqlCommand(Exqu, parameter, PEmpId, PRequest_ID);
            }
            else
            {
                string Exqu = "exec " + Level.ProcuderName + " @EmpId,@Request_ID";
                db.Database.ExecuteSqlCommand(Exqu, PEmpId, PRequest_ID);
            }
        }

        public PartialViewResult AddExpense()
        {
            ViewBag.CURRENCY_ID = new SelectList(db.CURRENCies.Where(x => x.Is_Valid == true), "CURRENCY_ID", "CUR_NAME");
            return PartialView();
        }
        public PartialViewResult GetRequirementOrder(int Request_Id)
        {
            var model = db.PrGetRequirementOrderDetail(Request_Id).ToList();
            ViewBag.RequirementOrders = model.First();
            ViewBag.RequirementOrderDetail = model;
            return PartialView();
        }

        public PartialViewResult ExpenseDetails(int Request_ID)
        {
            var ExpenseId = db.TbExpenses.Where(x => x.Request_ID == Request_ID).Select(x=>x.ExpenseId).FirstOrDefault();
            var model = db.TbExpenseDetails.Where(x => x.ExpenseId == ExpenseId).ToList();
            return PartialView(model);
        }
        public JsonResult DeleteRequest(int RequestID)
        {
            var model = db.Requests.Where(x => x.Request_ID == RequestID).First();
            model.IsDeleted = true;
            model.DeletedDate = System.DateTime.Now;
            model.DeletedUser = User.GetEmpId();
            db.SaveChanges();
            var Result = db.PrAllRequest(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null).OrderBy(x => x.FullName).ToList();
            return Json(Result, JsonRequestBehavior.AllowGet);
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
