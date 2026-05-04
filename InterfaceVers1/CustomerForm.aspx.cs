using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;

namespace InterfaceVers1
{
    public partial class CustomerForm : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            ErrorMessage.Visible = false;
            if ((MyUser)Session["User"] == null) Response.Redirect("~/SignUp.aspx");
        }
        protected void SaveDetailsButton_Click(object sender, EventArgs e)
        {
            string fname = FName.Text.Trim();
            string lname = LName.Text.Trim();
            string adress = Adress.Text.Trim();
            string passport = Passport.Text.Trim();


            if (string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(lname) || string.IsNullOrEmpty(adress) || string.IsNullOrEmpty(passport))
            {
                ErrorMessage.Text = "All fields must be filled";
                ErrorMessage.Visible = true;
                return;
            }

            MyUser user = (MyUser)Session["User"];

            string isSubmitted = "";

            Customer customer = ws.GetCustomerByUserId(user.UserId);

            if (customer != null)
            {
                isSubmitted = ws.UpdateCustomer(customer.CustomerId, fname, lname, adress, user.UserId, passport);
            }
            else isSubmitted = ws.AddCustomer(fname, lname, adress, user.UserId, passport);

            if (isSubmitted == "Added successfully" || isSubmitted == "Updated successfully")
            {
                Response.Redirect("~/ProfileCustomer.aspx");
            }
            else
            {
                ErrorMessage.Text = "An error occurred. Please try again later.";
                ErrorMessage.Visible = true;
            }
        }
    }
}