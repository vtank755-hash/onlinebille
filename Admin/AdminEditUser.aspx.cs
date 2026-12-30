using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Edit User page. Reads one Users row and writes the edited values back
    /// with an UPDATE. The Status dropdown maps to the IsActive column.
    /// </summary>
    public partial class AdminEditUser : Page
    {
        private string _userId = "USR-001";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "Edit User";

            _userId = Request.QueryString["id"];
            if (string.IsNullOrEmpty(_userId)) _userId = "USR-001";

            if (!IsPostBack)
            {
                AdminUserData user = AdminUserData.Get(_userId);
                _userId = user.Id;

                txtFullName.Value = user.Name;
                txtEmail.Value = user.Email;
                txtMobile.Value = user.Mobile;
                ddlStatus.Value = user.Status;
                txtAddress.Value = user.Address;
                lblInitials.InnerText = user.Initials;
                lblSub.InnerText = "Update account details and preferences for " + user.Name + ".";
            }

            Uri from = Request.UrlReferrer;
            if (from != null)
            {
                string file = System.IO.Path.GetFileName(from.AbsolutePath);
                string[] listPages =
                {
                    "AdminDashboard.aspx", "AdminUserManagement.aspx",
                    "AdminUserProfile.aspx", "AdminAllUsers.aspx",
                    "AdminActiveUsers.aspx", "AdminInactiveUsers.aspx",
                    "AdminNewUsers.aspx"
                };

                if (Array.Exists(listPages, delegate(string p)
                    { return p.Equals(file, StringComparison.OrdinalIgnoreCase); }))
                {
                    lnkCancel.HRef = file + from.Query;
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            AdminUserData user = AdminUserData.Get(_userId);
            user.Name = txtFullName.Value.Trim();
            user.Email = txtEmail.Value.Trim();
            user.Mobile = txtMobile.Value.Trim();
            user.Status = ddlStatus.Value;
            user.Address = txtAddress.Value.Trim();
            AdminUserData.Save(user);

            Response.Redirect("~/Admin/AdminUserProfile.aspx?id=" + user.Id);
        }
    }
}
