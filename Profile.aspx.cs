using System;
using System.Data;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Profile page - shows the signed-in user's details read from the Users
    /// table. The Edit Profile page updates the same row.
    /// </summary>
    public partial class Profile : Page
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
                    string name = Convert.ToString(user["FullName"]);
                    string email = Convert.ToString(user["Email"]);
                    string mobile = Convert.ToString(user["Mobile"]);

                    lblName.Text = name;
                    lblFullName.Text = name;
                    lblEmail.Text = email;
                    lblPhone.Text = mobile;

                    Session["ProfileName"] = name;
                    Session["ProfileEmail"] = email;
                    Session["ProfilePhone"] = mobile;
                }
            }
        }
    }
}
