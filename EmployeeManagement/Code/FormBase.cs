using System.Globalization;
using System.Threading;
using System.Web.UI;

namespace EmployeeManagement.Code
{
    public class FormBase : Page
    {
        protected override void InitializeCulture()
        {
            string lang = Session["Lang"] as string ?? "en-US";
            CultureInfo ci = new CultureInfo(lang);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }
    }
}


