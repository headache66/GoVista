using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadCustomers();
        }

        private void LoadCustomers()
        {
            lvCustomers.DataSource = ws.GetTheCustomers();
            lvCustomers.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string result = ws.AddCustomerWithUserEmail(
                tbFName.Text.Trim(),
                tbLName.Text.Trim(),
                tbAdress.Text.Trim(),
                tbUserEmail.Text.Trim(),
                tbPassport.Text.Trim()
            );

            tbFName.Text = "";
            tbLName.Text = "";
            tbAdress.Text = "";
            tbUserEmail.Text = "";
            tbPassport.Text = "";

            LoadCustomers();
        }
        protected void lvCustomers_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvCustomers.EditIndex = e.NewEditIndex;
            LoadCustomers();
        }

        protected void lvCustomers_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvCustomers.EditIndex = -1;
            LoadCustomers();
        }

        protected void lvCustomers_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["CustomerId"];

            string newFName = (string)e.NewValues["CustomerFName"];
            string newLName = (string)e.NewValues["CustomerLName"];
            string newAdress = (string)e.NewValues["CustomerAdress"];
            string newUserEmail = (string)e.NewValues["User.UserEmail"];
            string newPassport = (string)e.NewValues["CustomerPassport"];

            string result = ws.UpdateCustomerWithUserEmail(id, newFName, newLName, newAdress, newUserEmail, newPassport);

            lvCustomers.EditIndex = -1;
            LoadCustomers();
        }

        protected void lvCustomers_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["CustomerId"];

            string result = ws.DeleteCustomer(id);

            LoadCustomers();
        }
    }
}