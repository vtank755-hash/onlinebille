using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>Active Users - reads IsActive = 1 rows from the Users table.</summary>
    public partial class AdminActiveUsers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "Active Users";

            if (!IsPostBack)
            {
                rptUsers.DataSource = AdminUserData.List("Active");
                rptUsers.DataBind();
            }
        }
    }
}
