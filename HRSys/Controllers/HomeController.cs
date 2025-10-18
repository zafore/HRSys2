using HRSys.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace HRSys.Controllers
{
    [Authorize]
    [OutputCache(Duration = 0)]
    public class HomeController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        private dtappsc1_PresentEntities dbAttend = new dtappsc1_PresentEntities();
        [Authorize]
        public ActionResult Index()
        {
            try
            {
                var EmpId = int.Parse(User.GetEmpId());
                var Emp = db.Employes.Where(x => x.Employe_Id == EmpId).FirstOrDefault();
                var LoginData = db.UserLogs.Where(x => x.Employe_Id == EmpId).Any();
                if (LoginData)
                {
                    if (Emp.HRPolicy == true)
                    {

                        //if (Request.IsAuthenticated || User.IsInRole("Admin") || (User.IsInRole("ReportManager") || User.IsInRole("HRAdmin")))
                        //{

                        //    return RedirectToAction("Index", "Dashboard");
                        //}
                        //else
                        return RedirectToAction("MyDetails", "Emp");
                        //return RedirectToAction("MyDashboard", "Dashboard");
                    }
                    else
                        return RedirectToAction("Policy", "Account");

                }
                else
                    return RedirectToAction("ResetPassword", "Account");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Login", "Account");
            }
    
}
        

public PartialViewResult GetNotification()
        {
            try
            {
                var EmpId = int.Parse(User.GetEmpId());
                var model = db.PrGetNotification(EmpId).ToList();
                return PartialView(model);
            }
            catch(Exception ex)
            {
                return null;

            }
        }
        
        public ActionResult Clear()
        {
            var EmpId = int.Parse(User.GetEmpId());
            var Notifiction = db.Notifiers.Where(x=>x.EmpId== EmpId).ToList();
            foreach(var item in Notifiction)
            {
                item.IsRead = true;
                db.SaveChanges();
            }
            return RedirectToAction("Index");

        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        public ActionResult IdAlert()
        {
            var model = db.PrGetIdAlert().ToList() ;
            ViewBag.ListData= model;
            return View();

        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}