using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Forgot Password - step 2. The new password is written to the Users
    /// row identified by Session["ResetEmail"]; the temporary session value
    /// is removed immediately afterwards.
    /// </summary>
    public partial class NewPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Dashboard.aspx");
                return;
            }

            string email = Session["ResetEmail"] as string;
            if (string.IsNullOrEmpty(email) && !IsPostBack)
            {
                Response.Redirect("~/ForgotPassword.aspx");
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string email = Session["ResetEmail"] as string;
            if (string.IsNullOrEmpty(email))
            {
                Response.Redirect("~/ForgotPassword.aspx");
                return;
            }

            int updated = Db.Execute(
                "UPDATE dbo.Users SET [Password] = @Password WHERE Email = @Email",
                Db.P("@Password", txtNewPassword.Text.Trim()),
                Db.P("@Email", email));

            if (updated == 0)
            {
                lblError.Text = "The account no longer exists. Please start again.";
                lblError.Visible = true;
                return;
            }

            Session.Remove("ResetEmail");
            Response.Redirect("~/Login.aspx");
        }
    }
}
