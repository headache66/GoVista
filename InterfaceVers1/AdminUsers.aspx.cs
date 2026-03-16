using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InterfaceVers1
{
    public partial class AdminUsers : System.Web.UI.Page
    {
        Services.WebService ws = new Services.WebService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadUsers();
        }

        private void LoadUsers()
        {
            lvUsers.DataSource = ws.GetTheUsers(); 
            lvUsers.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string result = ws.AddUser(
                tbNewNick.Text.Trim(),
                tbNewPassword.Text.Trim(),
                tbNewEmail.Text.Trim(),
                tbNewPhone.Text.Trim(),
                int.Parse(tbNewPermission.Text.Trim())
            );

            tbNewNick.Text = "";
            tbNewPassword.Text = "";
            tbNewEmail.Text = "";
            tbNewPhone.Text = "";
            tbNewPermission.Text = "";

            LoadUsers();
        }

        protected void lvUsers_ItemEditing(object sender, System.Web.UI.WebControls.ListViewEditEventArgs e)
        {
            lvUsers.EditIndex = e.NewEditIndex;
            LoadUsers();
        }

        protected void lvUsers_ItemCanceling(object sender, System.Web.UI.WebControls.ListViewCancelEventArgs e)
        {
            lvUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void lvUsers_ItemUpdating(object sender, System.Web.UI.WebControls.ListViewUpdateEventArgs e)
        {
            int id = (int)e.Keys["UserId"];

            string newNick = (string)e.NewValues["UserNick"];
            string newPass = (string)e.NewValues["UserPassword"];
            string newEmail = (string)e.NewValues["UserEmail"];
            string newPhone = (string)e.NewValues["UserPhoneNum"];
            int newPerm = int.Parse(e.NewValues["UserPermission"].ToString());

            string result = ws.UpdateUser(id, newNick, newPass, newEmail, newPhone, newPerm);

            lvUsers.EditIndex = -1;
            LoadUsers();
        }

        // Delete user
        protected void lvUsers_ItemDeleting(object sender, System.Web.UI.WebControls.ListViewDeleteEventArgs e)
        {
            int id = (int)e.Keys["UserId"];

            string result = ws.DeleteUser(id);

            LoadUsers();
        }
    }
}