using System;
using System.Data;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Edit Profile code-behind. The Personal Information card is filled
    /// from the Users table and "Save Changes" writes the values back.
    /// </summary>
    public partial class EditProfile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            ((DashboardMaster)Master).ActivateNav("Profile");

            if (!IsPostBack)
            {
                int userId = Db.ToInt(Session["UserId"]);
                DataTable users = Db.Query(
                    @"SELECT FullName, Email, Mobile FROM dbo.Users WHERE UserId = @Id",
                    Db.P("@Id", userId));

                if (users.Rows.Count > 0)
                {
                    DataRow user = users.Rows[0];
                    txtFullName.Text = Convert.ToString(user["FullName"]);
                    txtEmail.Text = Convert.ToString(user["Email"]);
                    txtPhone.Text = Convert.ToString(user["Mobile"]);
                    lblNameDisplay.Text = Convert.ToString(user["FullName"]);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int userId = Db.ToInt(Session["UserId"]);
            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtPhone.Text.Trim();

            object duplicate = Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email AND UserId <> @Id",
                Db.P("@Email", email),
                Db.P("@Id", userId));

            if (Db.ToInt(duplicate) > 0)
            {
                lblNameDisplay.Text = name + " (email already in use - not saved)";
                return;
            }

            Db.Execute(
                @"UPDATE dbo.Users
                     SET FullName = @Name, Email = @Email, Mobile = @Mobile
                   WHERE UserId = @Id",
                Db.P("@Name", name),
                Db.P("@Email", email),
                Db.P("@Mobile", mobile),
                Db.P("@Id", userId));

            Session["UserName"] = name;
            Session["ProfileName"] = name;
            Session["ProfileEmail"] = email;
            Session["ProfilePhone"] = mobile;
            lblNameDisplay.Text = name;

            Response.Redirect("~/Profile.aspx");
        }
    }
}
