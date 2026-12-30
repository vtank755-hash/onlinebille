using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Register page code-behind. The new account is inserted into the Users
    /// table with Role = 'User' and IsActive = 1. Duplicate e-mail addresses
    /// are rejected before the INSERT.
    /// </summary>
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["UserId"] != null)
            {
                Response.Redirect("~/Dashboard.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string password = txtPassword.Text.Trim();

            object exists = Db.Scalar("SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email",
                                      Db.P("@Email", email));
            if (Db.ToInt(exists) > 0)
            {
                ShowError("This email address is already registered. Please login instead.");
                return;
            }

            Db.Execute(@"INSERT INTO dbo.Users
                            (FullName, Email, Mobile, [Password], Role, IsActive, CreatedOn)
                         VALUES (@Name, @Email, @Mobile, @Password, N'User', 1, GETDATE())",
                       Db.P("@Name", fullName),
                       Db.P("@Email", email),
                       Db.P("@Mobile", mobile),
                       Db.P("@Password", password));

            Response.Redirect("~/Login.aspx");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
