using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadVisas();
        }

        private void LoadVisas()
        {
            lvVisas.DataSource = ws.GetTheVisas();
            lvVisas.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            DateTime newDate = DateTime.ParseExact(
                tbNewDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.AddVisa(
                tbNewCardNum.Text.Trim(),
                newDate,
                int.Parse(tbNewCustomerId.Text.Trim())
            );

            tbNewDate.Text = "";
            tbNewCardNum.Text = "";
            tbNewCustomerId.Text = "";

            LoadVisas();
        }

        protected void lvVisas_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvVisas.EditIndex = e.NewEditIndex;
            LoadVisas();
        }

        protected void lvVisas_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvVisas.EditIndex = -1;
            LoadVisas();
        }

        protected void lvVisas_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["VisaId"];

            string dateStr = e.NewValues["VisaCardDate"].ToString();

            DateTime newDate = DateTime.ParseExact(
                dateStr,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.UpdateVisa(
                id,
                e.NewValues["VisaCardNum"].ToString(),
                newDate,
                int.Parse(e.NewValues["CustomerId"].ToString())
             );

            lvVisas.EditIndex = -1;
            LoadVisas();
        }

        // Delete user
        protected void lvVisas_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["VisaId"];

            string result = ws.DeleteVisa(id);

            LoadVisas();
        }
    }
}