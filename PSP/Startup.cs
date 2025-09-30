using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(PSP.Startup))]
namespace PSP
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }

    }
}
