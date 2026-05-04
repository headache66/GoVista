using System;
using System.Linq;

//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class SignUp : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();
        protected TextBox Email;
        protected TextBox Password;
        protected TextBox Nick;
        protected TextBox PhoneNum;
        protected Label ErrorMessage;

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void SignUpButton_Click(object sender, EventArgs e)
        {
            string email = Email.Text.Trim();
            string password = Password.Text.Trim();
            string nick = Nick.Text.Trim();
            string phonenum = PhoneNum.Text.Trim();


            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(nick) || string.IsNullOrEmpty(phonenum))
            {
                ErrorMessage.Text = "All fields must be filled";
                ErrorMessage.Visible = true;
                return;
            }

            if (ws.GetUserByEmail(email) != null)
            {
                ErrorMessage.Text = "There is alredy account using this email. Sign Up or check your email adress.";
                ErrorMessage.Visible = true;
                return;
            }

            Services.MyUser user = new Services.MyUser();
            string isRegistered = ws.AddUser(nick, password, email, phonenum, 0);
            user = ws.GetUserByEmail(email);


            if (isRegistered == "Added successfully")
            {
                Session["JustSignedUp"] = true;
                //Session["CurrentUser"] = user;
                Session["User"] = user;
                Response.Redirect("~/HomePage.aspx");
            }
            else
            {
                ErrorMessage.Text = "Registration failed. Please try again.";
                ErrorMessage.Visible = true;
            }
        }

    }
}