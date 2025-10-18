using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace HRSys.Models
{
  
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        public string FullName { get; set; }
        public int? EMPID { get; set; }
        //public string PHOTO { get; set; }
        //public string Dep { get; set; }
        //public string Photo { get; set; }
        //public string TELEPHONE { get; set; }
        //public string Mobile { get; set; }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            //var EmpInfo = db.FnEmpInfoUserId(this.Id).FirstOrDefaultAsync().Result;
            
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            userIdentity.AddClaim(new Claim("FullName", this.FullName));
            userIdentity.AddClaim(new Claim("UserName", this.UserName));
            if(this.EMPID.HasValue)
            userIdentity.AddClaim(new Claim("EMPID",  this.EMPID.Value.ToString()) );
            //userIdentity.AddClaim(new Claim("Dep", EmpInfo.DEPT_NAME));
            //userIdentity.AddClaim(new Claim("Photo", EmpInfo.PHOTO));
            //userIdentity.AddClaim(new Claim("TELEPHONE", EmpInfo.TELEPHONE));
            //userIdentity.AddClaim(new Claim("Mobile", EmpInfo.Mobile));
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}