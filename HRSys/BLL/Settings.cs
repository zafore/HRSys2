using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRSys.BLL
{
    public class RoleType
    {
        public int Role_Type_Id { get; set; }
        public string Role_Type_Name { get; set; }
        public List<Roleclass> RoleList { get; set; }

    }
    public class Roleclass
    {
        public int Id { get; set; }
        public string NameAr { get; set; }

    }
    public class EmpGroup
    {

        public int Department_Id { get; set; }
        public int Section_Id { get; set; }
        public string Department_Name { get; set; }
        public string Section_Name { get; set; }
        public List<Emp> EmpList { get; set; }
    }
    public class Emp
    {
        public int EmployeeID { get; set; }
        public string Employee_Name { get; set; }
        public long Employee_Number { get; set; }


    }
}