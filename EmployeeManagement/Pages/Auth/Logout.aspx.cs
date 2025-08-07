using System;
using System.Web;
using System.Web.Security;

public partial class Pages_Auth_Logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Clear();
        Response.Redirect("~/Pages/Auth/Login.aspx");
    }
}
