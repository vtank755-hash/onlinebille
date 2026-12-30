using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>All Users - reads every row of the Users table.</summary>
    public partial class AdminAllUsers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "All Users";

            if (!IsPostBack)
            {
                rptUsers.DataSource = AdminUserData.List("All");
                rptUsers.DataBind();
            }
        }
    }
}
