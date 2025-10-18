using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSys.Controllers
{
    [AllowAnonymous]
    public class AttendController : Controller
    {
        // GET: Attend
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult PostData(List<AttendData> AttendData)
        {
         var tt=   AttendData.Count();
            return Json(new { Rows= tt }, JsonRequestBehavior.AllowGet);
        }
        public class AttendData
        {
            public int machinID { get; set; }
            public string EmpNumber { get; set; }
            public DateTime AttendDate { get; set; }
            public DateTime AttendTime { get; set; }

        }
   
    }
}