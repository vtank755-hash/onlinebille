using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Manage Users page code-behind.
    /// Opened from the "Manage Users" button of the admin sidebar.
    /// Shows every registered user with the View / Edit / Delete buttons.
    /// Static design page: the search box, filter and "Add User" button are
    /// display only; the row icons navigate to the other admin pages.
    /// Database phase: fill the table with ADO.NET from SQL Server.
    /// </summary>
    public partial class AdminUserManagement : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Server-side state management: only for a signed-in admin.
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            // Top bar shows the title of this page instead of "Admin Dashboard".
            ((AdminMaster)Master).TopbarTitle = "Manage Users";

            // Database phase: SELECT the users (paged) and bind the GridView.
        }
    }
}
