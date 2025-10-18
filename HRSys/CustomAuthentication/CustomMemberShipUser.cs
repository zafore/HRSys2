

using System;

using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace CustomAuthenticationMVC.CustomAuthentication
{
    public class CustomMembershipUser : MembershipUser
    {
        #region User Properties

        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long Employee_Number { get; set; }
        public string NT_User { get; set; }
        public int? Department_Id { get; set; }
        public ICollection<AspNetUserRole> Roles { get; set; }

        #endregion

        public CustomMembershipUser(Employee user):base("CustomMembership", user.NT_User, user.EmployeeID, user.Email, string.Empty, string.Empty, true, false, DateTime.Now, DateTime.Now, DateTime.Now, DateTime.Now, DateTime.Now)
        {
            UserId = user.EmployeeID;
            FirstName = user.Employee_Name;
            LastName = user.Employee_Name;
            Roles = user.AspNetUserRoles;
            Employee_Number = user.Employee_Number;
            NT_User = user.NT_User;
            Department_Id= user.Emp_Location.Where(x => x.Emp_Location_In_USe == true).Select(x=>x.Department_Id).FirstOrDefault();
        }

        public CustomMembershipUser()
        {
        }
    }
}