using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;


namespace InterfaceVers1
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //if (IsPostBack)
            //{
            //    string eventTarget = Request["__EVENTTARGET"];
            //    if (eventTarget == "MasterAction")
            //    {
            //        Session.Clear();

            //        Response.Redirect("CatalogPageVers2.aspx");
            //        //lnkAdmin.Visible = true;
            //        //Console.Write("hello");
            //    }
            //}

            lnkAdmin.Visible = false;
            btnLogout.Visible = false;
            btnProfile.Visible = false;

            if (Session["User"] != null)
            {
                btnLogout.Visible = true;
                btnSignup.Visible = false;
                btnLogin.Visible = false;
                btnProfile.Visible = true;

                MyUser currentUser = (MyUser)Session["User"];

                if (currentUser.UserPermission == 1)
                {
                    lnkAdmin.Visible = true;
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();  
            Session.Abandon();   

            Response.Redirect("HomePage.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {

            Response.Redirect("LogInVers2.aspx");
        }

        protected void btnSignup_Click(object sender, EventArgs e)
        {

            Response.Redirect("SignUp.aspx");
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {

            Response.Redirect("ProfileCustomer.aspx");
        }

        protected void SendToHomePage (object sender, EventArgs e)
        {
            Response.Redirect("HomePage.aspx");
        }
        protected void SendToSingUp (object sender, EventArgs e)
        {
            Response.Redirect("SignUp.aspx");
        }
    }
}