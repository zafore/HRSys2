using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(HRSys.Startup))]
namespace HRSys
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
