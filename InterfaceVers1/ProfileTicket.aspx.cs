using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InterfaceVers1.Services;

namespace InterfaceVers1
{
    public partial class ProfileTicket : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblErrorMessage.Visible = false;
                lblNoTickets.Visible = false;
                btnCustomerInformation.Visible = false;
                if (Session["User"] != null)
                {
                    
                    MyUser user = (MyUser)Session["User"];
                    Customer customer = ws.GetCustomerByUserId(user.UserId);
                    if (customer != null)
                    {
                        hfCustomerId.Value = (ws.GetCustomerByUserId(user.UserId)).CustomerId.ToString();
                        lblNoTickets.Text = "No tickets yet";
                        lblNoTickets.Visible = true;
                    }
                    else
                    {
                        
                        lblErrorMessage.Visible = true;
                        lblErrorMessage.Text = "Fill in the customer information to buy your first ticket!";
                        btnCustomerInformation.Visible = true;
                    }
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int ticketId = int.Parse(btn.CommandArgument);
            string result = ws.DeleteTicket(ticketId);
        }
        protected void CustomerInformationButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CustomerForm.aspx");
        }
    }
}