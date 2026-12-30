using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Forgot Password - step 1. The e-mail is checked against the Users
    /// table before the New Password page is opened; the address is carried
    /// over in Session["ResetEmail"].
    /// </summary>
    public partial class ForgotPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Dashboard.aspx");
            }
        }

        protected void btnForgotPassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string email = txtEmail.Text.Trim();
            object found = Db.Scalar("SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email",
                                     Db.P("@Email", email));

            if (Db.ToInt(found) == 0)
            {
                lblError.Text = "No account was found for this email address.";
                lblError.Visible = true;
                return;
            }

            Session["ResetEmail"] = email;
            Response.Redirect("~/NewPassword.aspx");
        }
    }
}
