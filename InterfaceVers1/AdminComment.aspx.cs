using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadComments();
        }

        private void LoadComments()
        {
            lvComments.DataSource = ws.GetTheComments();
            lvComments.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            DateTime newDate = DateTime.ParseExact(
                tbNewDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.AddComment(
                newDate,
                ws.GetUserByEmail(tbNewUserEmail.Text.Trim()).UserId,
                tbNewComment.Text.Trim(),
                int.Parse(tbNewStars.Text.Trim()),
                tbNewTypeOfEvent.SelectedValue,
                int.Parse(tbNewEventId.Text.Trim())
            );

            tbNewDate.Text = "";
            tbNewUserEmail.Text = "";
            tbNewComment.Text = "";
            tbNewStars.Text = "";
            tbNewEventId.Text = "";
            tbNewTypeOfEvent.ClearSelection();

            LoadComments();
        }

        protected void lvComments_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvComments.EditIndex = e.NewEditIndex;
            LoadComments();
        }

        protected void lvComments_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvComments.EditIndex = -1;
            LoadComments();
        }


        // Delete user
        protected void lvComments_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["CommentId"];

            string result = ws.DeleteComment(id);

            LoadComments();
        }
    }
}