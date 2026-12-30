using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>Admin Dashboard - statistics and user list from the Users table.</summary>
    public partial class AdminDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminId"] == null)
            {
                Response.Redirect("~/Admin/AdminLogin.aspx");
                return;
            }

            ((AdminMaster)Master).TopbarTitle = "Admin Dashboard";

            if (IsPostBack) return;

            DataTable stats = Db.Query(
                @"SELECT COUNT(*) AS Total,
                         SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS Active,
                         SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS Inactive,
                         SUM(CASE WHEN CreatedOn >= DATEADD(DAY, -30, GETDATE())
                                  THEN 1 ELSE 0 END) AS NewUsers
                    FROM dbo.Users");

            DataRow row = stats.Rows[0];
            lblTotalUsers.Text = Db.ToInt(row["Total"]).ToString();
            lblActiveUsers.Text = Db.ToInt(row["Active"]).ToString();
            lblInactiveUsers.Text = Db.ToInt(row["Inactive"]).ToString();
            lblNewUsers.Text = Db.ToInt(row["NewUsers"]).ToString();

            DataTable users = AdminUserData.List("All");
            users.Columns.Add("Amount", typeof(string));
            CultureInfo india = CultureInfo.CreateSpecificCulture("en-IN");
            foreach (DataRow user in users.Rows)
            {
                user["Amount"] = "0";
            }

            DataTable amounts = Db.Query(
                @"SELECT b.CreatedBy, ISNULL(SUM(b.GrandTotal), 0) AS Total
                    FROM dbo.Bills b WHERE b.CreatedBy IS NOT NULL
                   GROUP BY b.CreatedBy");
            foreach (DataRow amount in amounts.Rows)
            {
                string id = Db.DisplayId(Db.ToInt(amount["CreatedBy"]));
                foreach (DataRow user in users.Rows)
                {
                    if (Convert.ToString(user["Id"]) == id)
                    {
                        user["Amount"] = Db.ToDecimal(amount["Total"]).ToString("N0", india);
                        break;
                    }
                }
            }

            rptUsers.DataSource = users;
            rptUsers.DataBind();
        }
    }
}
