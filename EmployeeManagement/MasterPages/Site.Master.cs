using System;
using System.Web;
using System.Web.UI;
using EmployeeManagement.Controls;
//using System;
//using System.Web;
//using System.Web.UI;

namespace EmployeeManagement.MasterPages
{
    public partial class Site : MasterPage
    {
        //public string PageLang
        //{
        //    get
        //    {
        //        HttpCookie langCookie = Request.Cookies["lang"];
        //        return langCookie != null ? langCookie.Value : "en-US";
        //    }
        //}

        //public string PageDir
        //{
        //    get
        //    {
        //        return PageLang == "ar-AE" ? "rtl" : "ltr";
        //    }
        //}

        //public string PageTheme
        //{
        //    get
        //    {
        //        HttpCookie themeCookie = Request.Cookies["theme"];
        //        return themeCookie != null ? themeCookie.Value : "light";
        //    }
        //}

        protected string PageLang => Request.Cookies["lang"]?.Value ?? "en-US";
        protected string PageDir => (Request.Cookies["lang"]?.Value == "ar-AE") ? "rtl" : "ltr";
        protected string PageTheme => Request.Cookies["theme"]?.Value ?? "light";
        protected void Page_Load(object sender, EventArgs e)
        {
            // Optional logic if needed
        }

        protected void ToggleTheme(object sender, EventArgs e)
        {
            string current = PageTheme;
            string newTheme = current == "dark" ? "light" : "dark";

            HttpCookie themeCookie = new HttpCookie("theme", newTheme);
            themeCookie.Expires = DateTime.Now.AddYears(1);
            Response.Cookies.Add(themeCookie);

            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void ToggleLanguage(object sender, EventArgs e)
        {
            string current = PageLang;
            string newLang = current == "ar-AE" ? "en-US" : "ar-AE";

            HttpCookie langCookie = new HttpCookie("lang", newLang);
            langCookie.Expires = DateTime.Now.AddYears(1);
            Response.Cookies.Add(langCookie);

            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
