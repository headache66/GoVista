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
                int.Parse(tbNewUserId.Text.Trim()),
                tbNewComment.Text.Trim(),
                int.Parse(tbNewStars.Text.Trim()),
                int.Parse(tbNewEventId.Text.Trim()),
                int.Parse(tbNewConcertId.Text.Trim()),
                int.Parse(tbNewQRId.Text.Trim())
            );

            tbNewDate.Text = "";
            tbNewUserId.Text = "";
            tbNewComment.Text = "";
            tbNewStars.Text = "";
            tbNewEventId.Text = "";
            tbNewConcertId.Text = "";
            tbNewQRId.Text = "";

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

        protected void lvComments_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["CommentId"];

            string dateStr = e.NewValues["CommentDate"].ToString();

            DateTime newDate = DateTime.ParseExact(
                dateStr,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture
            );

            string result = ws.UpdateComment(
                id,
                newDate,
                int.Parse(e.NewValues["UserId"].ToString()),
                (string)e.NewValues["CommentContent"] ,
                int.Parse(e.NewValues["CommentStars"].ToString()),
                int.Parse(e.NewValues["EventId"].ToString()),
                int.Parse(e.NewValues["ConcertId"].ToString()),
                int.Parse(e.NewValues["QRId"].ToString())
             );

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