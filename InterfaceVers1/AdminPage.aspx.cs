using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;

namespace InterfaceVers1
{
    public partial class WebForm8 : System.Web.UI.Page
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (Session["User"] == null)
            {
                Response.Redirect("~/LogInVers2.aspx");
                return;
            }

            MyUser currentUser = (MyUser)Session["User"];

            if (currentUser.UserPermission != 1)
            {
                Response.Redirect("~/HomePage.aspx");
                return;
            }
            else
            {
                Response.Redirect("~/AdminUsers.aspx");
                return;
            }
        }
    }
}