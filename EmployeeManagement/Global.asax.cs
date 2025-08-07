using Microsoft.AspNet.FriendlyUrls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace EmployeeManagement
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            RouteTable.Routes.EnableFriendlyUrls();
            System.Web.UI.ScriptManager.ScriptResourceMapping.AddDefinition("jquery", new System.Web.UI.ScriptResourceDefinition
            {
                Path = "~/Scripts/jquery-3.6.0.min.js",    // Path to your jQuery file
                DebugPath = "~/Scripts/jquery-3.6.0.js",
                CdnPath = "https://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.6.0.min.js",
                CdnDebugPath = "https://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.6.0.js"
            });

        }
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en-US";
            var ci = new CultureInfo(lang);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
        }
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;

            if (context != null && context.Session != null &&
                context.User?.Identity?.IsAuthenticated == true &&
                context.Session["UserId"] is int userId)
            {
                // Set roles or other principal info here
                var roles = AuthHelper.GetRoles(userId);

                var identity = (FormsIdentity)context.User.Identity;
                var principal = new System.Security.Principal.GenericPrincipal(identity, roles);
                context.User = principal;
            }
        }

    }
}