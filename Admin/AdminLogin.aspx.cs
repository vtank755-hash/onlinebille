using System;
using System.Data;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Admin Login - authenticates against the Users table where Role =
    /// 'Admin'. Only active admin accounts are accepted. Supports ReturnUrl.
    /// </summary>
    public partial class AdminLogin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["AdminId"] != null)
            {
                Response.Redirect(GetSafeReturnUrl());
            }

            if (!IsPostBack)
            {
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    ViewState["ReturnUrl"] = returnUrl;
                }
            }
        }

        protected void btnAdminLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string email = txtAdminEmail.Text.Trim();
            string password = txtAdminPassword.Text.Trim();

            DataTable admins = Db.Query(
                @"SELECT UserId, FullName, Email, IsActive
                    FROM dbo.Users
                   WHERE Email = @Email AND [Password] = @Password AND Role = N'Admin'",
                Db.P("@Email", email),
                Db.P("@Password", password));

            if (admins.Rows.Count == 0)
            {
                LogLoginAttempt(email, false);
                ShowError("Invalid admin credentials.");
                return;
            }

            if (!Convert.ToBoolean(admins.Rows[0]["IsActive"]))
            {
                ShowError("This admin account is inactive. Please contact the administrator.");
                return;
            }

            DataRow admin = admins.Rows[0];
            Session["AdminId"] = Convert.ToInt32(admin["UserId"]);
            Session["AdminName"] = Convert.ToString(admin["FullName"]);
            Session["AdminRole"] = "Admin";

            LogLoginAttempt(email, true);
            Response.Redirect(GetSafeReturnUrl());
        }

        private string GetSafeReturnUrl()
        {
            string returnUrl = ViewState["ReturnUrl"] as string;
            if (string.IsNullOrEmpty(returnUrl))
            {
                return "~/Admin/AdminDashboard.aspx";
            }
            if (returnUrl.StartsWith("~/Admin/") || returnUrl.StartsWith("/Admin/"))
            {
                return returnUrl;
            }
            return "~/Admin/AdminDashboard.aspx";
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void LogLoginAttempt(string email, bool success)
        {
            System.Diagnostics.Debug.WriteLine("[AUDIT] Admin login: " + email
                + " - " + (success ? "SUCCESS" : "FAILED")
                + " - IP: " + Request.UserHostAddress);
        }
    }
}
