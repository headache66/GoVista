using System;
using System.Collections.Generic;
using System.Linq;
//using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class LogInVers2 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();
        protected TextBox Email;
        protected TextBox Password;
        //protected Label EmailLabel;
        protected Label ErrorMessage;
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void LogInButton_Click(object sender, EventArgs e)
        {
            string email = Email.Text.Trim();
            string password = Password.Text.Trim();
            if (ws.GetUserByEmail(email) == null)
            {
                ErrorMessage.Text = "* User does not exist";
                ErrorMessage.Visible = true;
                return;
            }


            Services.MyUser user = ws.LogIn(email, password);

            if (user == null)
            {
                ErrorMessage.Text = "* User not found";
                ErrorMessage.Visible = true;
            }

            else
            {
                Session["User"] = user;
                //Session["CurrentUser"] = user;
                //Response.Redirect("~/HomePage.aspx");
             
                    Response.Redirect("HomePage.aspx");
            }

        }
    }
}