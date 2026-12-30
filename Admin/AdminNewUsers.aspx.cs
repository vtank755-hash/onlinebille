using System;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>New Users - the five most recently registered accounts.</summary>
    public partial class AdminNewUsers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "New Users";

            if (!IsPostBack)
            {
                rptUsers.DataSource = AdminUserData.List("New");
                rptUsers.DataBind();
            }
        }
    }
}
