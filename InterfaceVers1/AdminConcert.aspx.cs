using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm6 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadConcerts();
        }

        private void LoadConcerts()
        {
            lvConcerts.DataSource = ws.GetTheConcerts();
            lvConcerts.DataBind();
        }



        protected void btnAdd_Click(object sender, EventArgs e)
        {
            


            DateTime newDate = DateTime.ParseExact(
                tbNewDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.AddConcert(
            tbNewName.Text.Trim(),
            int.Parse(tbNewPrice.Text.Trim()),
            int.Parse(tbNewPlaceId.Text.Trim()),
            newDate,
            tbNewDescription.Text.Trim(),
            tbNewImage.Text.Trim(), 
            tbNewPerformer.Text.Trim(),
            int.Parse(tbNewAOT.Text.Trim())
            );

            tbNewName.Text = "";
            tbNewPrice.Text = "";
            tbNewPlaceId.Text = "";
            tbNewDescription.Text = "";
            tbNewImage.Text = "";
            tbNewDate.Text = "";
            tbNewPerformer.Text = "";
            tbNewAOT.Text = "";

            LoadConcerts();
        }

        protected void lvConcerts_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvConcerts.EditIndex = e.NewEditIndex;
            LoadConcerts();
        }

        protected void lvConcerts_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvConcerts.EditIndex = -1;
            LoadConcerts();
        }

        protected void lvConcerts_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["EventId"];

            string dateStr = e.NewValues["EventDate"].ToString();

            DateTime newDate = DateTime.ParseExact(
                dateStr,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.UpdateConcert(
                id,
                (string)e.NewValues["EventName"],
                int.Parse(e.NewValues["EventPrice"].ToString()),
                int.Parse(e.NewValues["Place.PlaceId"].ToString()),
                newDate,
                (string)e.NewValues["EventDescription"],
                (string)e.NewValues["EventImage"],
                (string)e.NewValues["ConcertPerformer"],
                int.Parse(e.NewValues["ConcertAmountOfTickets"].ToString())
             );

            lvConcerts.EditIndex = -1;
            LoadConcerts();
        }

        // Delete user
        protected void lvConcerts_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["EventId"];

            string result = ws.DeleteConcert(id);

            LoadConcerts();
        }
    }
}