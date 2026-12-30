using System;
using System.Data;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Login page code-behind. Credentials are checked against the Users
    /// table of OnlineBillingDB through the shared Db helper. Only active
    /// accounts can sign in; the signed-in user is kept in Session.
    /// </summary>
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["UserId"] != null)
            {
                Response.Redirect("~/Dashboard.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            DataTable users = Db.Query(
                @"SELECT UserId, FullName, Email, Role, IsActive
                    FROM dbo.Users
                   WHERE Email = @Email AND [Password] = @Password",
                Db.P("@Email", email),
                Db.P("@Password", password));

            if (users.Rows.Count == 0)
            {
                ShowError("Invalid email or password.");
                return;
            }

            if (!Convert.ToBoolean(users.Rows[0]["IsActive"]))
            {
                ShowError("This account is inactive. Please contact the administrator.");
                return;
            }

            DataRow user = users.Rows[0];
            Session["UserId"] = Convert.ToInt32(user["UserId"]);
            Session["UserName"] = Convert.ToString(user["FullName"]);
            Session["Email"] = Convert.ToString(user["Email"]);
            Session["Role"] = Convert.ToString(user["Role"]);

            Response.Redirect("~/Dashboard.aspx");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
