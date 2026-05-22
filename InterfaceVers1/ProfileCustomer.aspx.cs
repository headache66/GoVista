using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;

namespace InterfaceVers1
{
    public partial class ProfileCustomer : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ErrorMessage.Visible = false;
                if (Session["User"] != null)
                {
                    MyUser user = (MyUser)Session["User"];
                    //lblNick.Text = user.UserNick;
                    //lblEmail.Text = user.UserEmail;
                    //lblPhoneNum.Text = user.UserPhoneNum;
                    hfUserId.Value = user.UserId.ToString();
                    if (ws.GetCustomerByUserId(user.UserId) != null)
                    {
                        Customer customer = ws.GetCustomerByUserId(user.UserId);
                        lblFName.Text = "First Name: " + customer.CustomerFName;
                        lblLName.Text = "Last Name: " + customer.CustomerLName;
                        lblAdress.Text = "Adress: " + customer.CustomerAdress;
                        lblPassport.Text = "Passpost: " + customer.CustomerPassport;
                        btnCustomerInformation.Text = "Change Customer Information";
                    }
                    else
                    {
                        ErrorMessage.Visible = true;
                        btnCustomerInformation.Text = "Fill In Customer Information";
                        ErrorMessage.Text = "You still haven't filled your customer information";
                    }
                }
                else
                {
                    Response.Redirect("~/LogInVers2.aspx");
                }
            }
        }
        protected void CustomerInformationButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CustomerForm.aspx");
        }

    }
}