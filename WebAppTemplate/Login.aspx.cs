using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppTemplate
{
    public partial class Login : System.Web.UI.Page
    {
        public string msg = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Form["submit"] != null)
            {
                string username = Request.Form["username"];
                string password = Request.Form["password"];
                // Simple authentication logic (for demonstration purposes only)
                if (username == "admin" && password == "1234")
                {
                    Response.Redirect("Home.aspx");//להעביר עמוד מיוחד למשתמש
                }
                else
                {
                    msg = "Invalid username or password.";
                }
            }   
        }
    }
}