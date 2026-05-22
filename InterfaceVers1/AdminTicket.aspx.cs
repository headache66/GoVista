using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class AdminTicket : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadTickets();
        }

        private void LoadTickets()
        {
            lvTickets.DataSource = ws.GetTheTickets();
            lvTickets.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            string result = ws.AddTicket(
                tbNewTypeOfEvent.SelectedValue,
                int.Parse(tbNewEventId.Text.Trim()),
                int.Parse(tbNewCustomerId.Text.Trim())
            );
            
            tbNewCustomerId.Text = "";
            tbNewEventId.Text = "";
            tbNewTypeOfEvent.ClearSelection();

            LoadTickets();
        }

        protected void lvTickets_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvTickets.EditIndex = e.NewEditIndex;
            LoadTickets();
        }

        protected void lvTickets_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvTickets.EditIndex = -1;
            LoadTickets();
        }


        protected void lvTickets_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["TicketId"];

            string result = ws.DeleteTicket(id);

            LoadTickets();
        }
    }
}
