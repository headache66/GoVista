using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm7 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadQRs();
        }

        private void LoadQRs()
        {
            lvQRs.DataSource = ws.GetTheQuestRooms();
            lvQRs.DataBind();
        }



        protected void btnAdd_Click(object sender, EventArgs e)
        {



            DateTime newDate = DateTime.ParseExact(
                tbNewDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.AddQuestRoom(
            tbNewName.Text.Trim(),
            int.Parse(tbNewPrice.Text.Trim()),
            int.Parse(tbNewPlaceId.Text.Trim()),
            newDate,
            tbNewDescription.Text.Trim(),
            tbNewImage.Text.Trim(),
            int.Parse(tbNewMinAge.Text.Trim()),
            int.Parse(tbNewMaxAge.Text.Trim()),
            bool.Parse(tbNewAvailable.Text.Trim())
            );

            tbNewName.Text = "";
            tbNewPrice.Text = "";
            tbNewPlaceId.Text = "";
            tbNewDescription.Text = "";
            tbNewImage.Text = "";
            tbNewDate.Text = "";
            tbNewMinAge.Text = "";
            tbNewMaxAge.Text = "";
            tbNewAvailable.Text = "";

            LoadQRs();
        }

        protected void lvQRs_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvQRs.EditIndex = e.NewEditIndex;
            LoadQRs();
        }

        protected void lvQRs_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvQRs.EditIndex = -1;
            LoadQRs();
        }

        protected void lvQRs_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["EventId"];

            string dateStr = e.NewValues["EventDate"].ToString();

            DateTime newDate = DateTime.ParseExact(
                dateStr,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.UpdateQuestRoom(
                id,
                (string)e.NewValues["EventName"],
                int.Parse(e.NewValues["EventPrice"].ToString()),
                int.Parse(e.NewValues["Place.PlaceId"].ToString()),
                newDate,
                (string)e.NewValues["EventDescription"],
                (string)e.NewValues["EventImage"],
                int.Parse(e.NewValues["QRAgeMin"].ToString()),
                int.Parse(e.NewValues["QRAgeMax"].ToString()),
                bool.Parse(e.NewValues["Available"].ToString())

             );

            lvQRs.EditIndex = -1;
            LoadQRs();
        }

        // Delete user
        protected void lvQRs_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["EventId"];

            string result = ws.DeleteQuestRoom(id);

            LoadQRs();
        }
    }
}