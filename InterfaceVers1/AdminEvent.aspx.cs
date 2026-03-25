using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm5 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadEvents();
        }

        private void LoadEvents()
        {
            lvEvents.DataSource = ws.GetTheEvents();
            lvEvents.DataBind();
        }



        protected void btnAdd_Click(object sender, EventArgs e)
        {
            


            DateTime newDate = DateTime.ParseExact(
                tbNewDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.AddEvent(
            tbNewName.Text.Trim(),
            int.Parse(tbNewPrice.Text.Trim()),
            int.Parse(tbNewPlaceId.Text.Trim()),
            newDate,
            tbNewDescription.Text.Trim(),
            tbNewImage.Text.Trim()
            );

            tbNewName.Text = "";
            tbNewPrice.Text = "";
            tbNewPlaceId.Text = "";
            tbNewDescription.Text = "";
            tbNewImage.Text = "";
            tbNewDate.Text = "";

            LoadEvents();
        }

        protected void lvEvents_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvEvents.EditIndex = e.NewEditIndex;
            LoadEvents();
        }

        protected void lvEvents_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvEvents.EditIndex = -1;
            LoadEvents();
        }

        protected void lvEvents_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["EventId"];

            string dateStr = e.NewValues["EventDate"].ToString();

            DateTime newDate = DateTime.ParseExact(
                dateStr,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.UpdateEvent(
                id,
                (string)e.NewValues["EventName"],
                int.Parse(e.NewValues["EventPrice"].ToString()),
                int.Parse(e.NewValues["Place.PlaceId"].ToString()),
                newDate,
                (string)e.NewValues["EventDescription"],
                (string)e.NewValues["EventImage"]
             );

            lvEvents.EditIndex = -1;
            LoadEvents();
        }

        // Delete user
        protected void lvEvents_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["EventId"];

            string result = ws.DeleteEvent(id);

            LoadEvents();
        }
    }
}