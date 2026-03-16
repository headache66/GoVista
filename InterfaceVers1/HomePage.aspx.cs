using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;

namespace InterfaceVers1
{
    public partial class HomePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Aaa.Text = "Hi, guest! Sign up if you still have no account or Log in if you alredy have it!";
            Aaa.Visible = true;
            if (Session["User"] != null)
            {
                Aaa.Text = "Welcome back, " + ((MyUser)Session["User"]).UserNick + "!";
                Aaa.Visible = true;


            }
            if (Session["JustSignedUp"] != null && (bool)Session["JustSignedUp"])
            {
                Aaa.Text = "Hello, " + ((MyUser)Session["User"]).UserNick + "! We are glad to see a new user!";
                Aaa.Visible = true;
            }
        }
    }
}