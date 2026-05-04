using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;

namespace InterfaceVers1
{
    public partial class ProfileHomePage : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["User"] != null)
                {
                    MyUser user = (MyUser)Session["User"];
                    lblNick.Text = user.UserNick;
                    lblEmail.Text = user.UserEmail;
                    lblPhoneNum.Text = user.UserPhoneNum;
                }
                else
                {
                    Response.Redirect("~/LogInVers2.aspx");
                }
            }
        }
    }
}