using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// User Profile (User Information) - read-only view of one Users row.
    /// </summary>
    public partial class AdminUserProfile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "User Profile";

            string userId = Request.QueryString["id"];
            if (string.IsNullOrEmpty(userId)) userId = "USR-001";

            AdminUserData user = AdminUserData.Get(userId);
            _id = user.Id;

            txtFullName.Value = user.Name;
            txtEmail.Value = user.Email;
            txtMobile.Value = user.Mobile;
            txtStatus.Value = user.Status;
            txtAddress.Value = user.Address;
            lblInitials.InnerText = user.Initials;
            lblSub.InnerText = "Update account details and preferences for " + user.Name + ".";

            lnkEdit.HRef = "AdminEditUser.aspx?id=" + user.Id;

            Uri from = Request.UrlReferrer;
            if (from != null)
            {
                string file = System.IO.Path.GetFileName(from.AbsolutePath);
                string[] listPages =
                {
                    "AdminDashboard.aspx", "AdminUserManagement.aspx",
                    "AdminAllUsers.aspx", "AdminActiveUsers.aspx",
                    "AdminInactiveUsers.aspx", "AdminNewUsers.aspx"
                };

                if (Array.Exists(listPages, delegate(string p)
                    { return p.Equals(file, StringComparison.OrdinalIgnoreCase); }))
                {
                    lnkBack.HRef = file;
                }
            }
        }

        private string _id;
    }
}
