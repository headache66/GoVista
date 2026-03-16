using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadPlaces();
        }

        private void LoadPlaces()
        {
            lvPlaces.DataSource = ws.GetThePlaces();
            lvPlaces.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            

            string result = ws.AddPlace(
                tbNewCity.Text.Trim(),
                tbNewAdress.Text.Trim(),
                tbNewContacts.Text.Trim(),
                tbNewImage.Text.Trim()
            );

            tbNewCity.Text = "";
            tbNewAdress.Text = "";
            tbNewContacts.Text = "";
            tbNewImage.Text = "";

            LoadPlaces();
        }

        protected void lvPlaces_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvPlaces.EditIndex = e.NewEditIndex;
            LoadPlaces();
        }

        protected void lvPlaces_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvPlaces.EditIndex = -1;
            LoadPlaces();
        }

        protected void lvPlaces_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["PlaceId"];


            string result = ws.UpdatePlace(
                id,
                (string)e.NewValues["PlaceCity"].ToString(),
                (string)e.NewValues["PlaceAdress"],
                (string)e.NewValues["PlaceContacts"].ToString(),
                (string)e.NewValues["PlaceImage"].ToString()
             );

            lvPlaces.EditIndex = -1;
            LoadPlaces();
        }

        // Delete user
        protected void lvPlaces_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["PlaceId"];

            string result = ws.DeletePlace(id);

            LoadPlaces();
        }
    }
}