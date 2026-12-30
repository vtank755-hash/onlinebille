using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Delete User confirmation page. The Delete button removes the row from
    /// the Users table; Cancel returns to the list the admin came from.
    /// </summary>
    public partial class AdminDeleteUser : Page
    {
        private string _userId = "USR-001";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "Delete User";

            _userId = Request.QueryString["id"];
            if (string.IsNullOrEmpty(_userId)) _userId = "USR-001";

            AdminUserData user = AdminUserData.Get(_userId);
            _userId = user.Id;

            lblUserId.InnerText = user.Id;
            lblName.InnerText = user.Name;
            lblEmail.InnerText = user.Email;
            lblMobile.InnerText = user.Mobile;
            lblBills.InnerText = user.Bills;
            lblInitials.InnerText = user.Initials;

            Uri from = Request.UrlReferrer;
            if (from != null)
            {
                string file = System.IO.Path.GetFileName(from.AbsolutePath);
                string[] listPages =
                {
                    "AdminDashboard.aspx", "AdminUserManagement.aspx",
                    "AdminUserProfile.aspx", "AdminEditUser.aspx",
                    "AdminAllUsers.aspx", "AdminActiveUsers.aspx",
                    "AdminInactiveUsers.aspx", "AdminNewUsers.aspx"
                };

                if (Array.Exists(listPages, delegate(string p)
                    { return p.Equals(file, StringComparison.OrdinalIgnoreCase); }))
                {
                    lnkCancel.HRef = file + from.Query;
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            AdminUserData.Delete(_userId);
            Response.Redirect("~/Admin/AdminUserDeleted.aspx");
        }
    }
}
