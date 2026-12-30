using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// "User Deleted Successfully" page code-behind.
    /// Opened from the red "Delete User" button of AdminDeleteUser.aspx.
    /// STATIC page: it only shows the success message of the design;
    /// "Back to User List" returns to AdminAllUsers.aspx.
    /// Database phase: the confirm page runs DELETE FROM Users first and
    /// then redirects here.
    /// </summary>
    public partial class AdminUserDeleted : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Server-side state management: only for a signed-in admin.
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            // Top bar shows the title of this page (same as the design).
            ((AdminMaster)Master).TopbarTitle = "Delete User";
        }
    }
}
