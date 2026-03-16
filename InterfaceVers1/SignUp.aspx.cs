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

            //Services.MyUser check = new Services.MyUser();
            //check = ws.GetUserByEmail(email);
            //if (check!= null)
            //{
            //    ErrorMessage.Text = "You already have an account on this email. You should Log in";
            //    ErrorMessage.Visible = true;
            //    return;
            //}

            //bool s = (password.Any(char.IsDigit) && password.Any(char.IsLower) && password.Any(char.IsUpper) && password.Length == 6);
            //if (!s)
            //{
            //    ErrorMessage.Text = "Password must contain 6 symbols: numbers, small and capital letters";
            //    ErrorMessage.Visible = true;
            //    return;
            //}

            //bool isValid = (phonenum.Length == 10 && phonenum.All(char.IsDigit));
            //if (!isValid)
            //{
            //    ErrorMessage.Text = "Phone number must contain 10 numbers with no space between";
            //    ErrorMessage.Visible = true;
            //    return;
            //}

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