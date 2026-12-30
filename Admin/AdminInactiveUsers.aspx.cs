using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>Inactive Users - reads IsActive = 0 rows from the Users table.</summary>
    public partial class AdminInactiveUsers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "Inactive Users";

            if (!IsPostBack)
            {
                rptUsers.DataSource = AdminUserData.List("Inactive");
                rptUsers.DataBind();
            }
        }
    }
}
