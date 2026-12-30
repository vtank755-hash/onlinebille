using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Dashboard code-behind. Summary cards and the Recent Bills table are
    /// computed from the Bills table in OnlineBillingDB.
    /// </summary>
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            ((DashboardMaster)Master).ActivateNav("Dashboard");

            if (!IsPostBack)
            {
                BindRecentBills();
            }

            ShowSavedToast();
        }

        private void ShowSavedToast()
        {
            if (Request.QueryString["saved"] == "1")
            {
                string billNo = Request.QueryString["bill"];
                if (!string.IsNullOrEmpty(billNo))
                {
                    pnlToast.Visible = true;
                    lblToastMsg.Text = "Bill " + billNo + " is saved and shown in Recent Bills.";
                }
            }
        }

        private void BindRecentBills()
        {
            DataTable bills = Db.Query(
                @"SELECT TOP 6 b.BillNo, b.BillDate,
                         ISNULL(c.Name, N'Walk-in Customer') AS Customer,
                         b.GrandTotal, b.PaymentMode
                    FROM dbo.Bills b
                    LEFT JOIN dbo.Customers c ON c.CustomerId = b.CustomerId
                   ORDER BY b.BillDate DESC, b.CreatedOn DESC");

            DataTable recent = RecentTable();
            foreach (DataRow bill in bills.Rows)
            {
                AddRow(recent,
                    bill["BillNo"],
                    Db.FormatDate(bill["BillDate"]),
                    bill["Customer"],
                    Db.ToDecimal(bill["GrandTotal"]),
                    Convert.ToString(bill["PaymentMode"]));
            }

            rptRecentBills.DataSource = recent;
            rptRecentBills.DataBind();

            DataTable totals = Db.Query(
                @"SELECT COUNT(*) AS Bills,
                         ISNULL(SUM(GrandTotal), 0) AS Total,
                         ISNULL(SUM(CASE WHEN PaymentMode = N'Cash'
                                         THEN GrandTotal ELSE 0 END), 0) AS Paid
                    FROM dbo.Bills");

            DataRow row = totals.Rows[0];
            lblTotalBills.Text = Db.ToInt(row["Bills"]).ToString("N0", EnIn());
            lblTotalAmount.Text = "\u20B9 " + Db.ToDecimal(row["Total"]).ToString("N0", EnIn());
            lblPaidAmount.Text = "\u20B9 " + Db.ToDecimal(row["Paid"]).ToString("N0", EnIn());
        }

        private DataTable RecentTable()
        {
            DataTable dt = new DataTable("RecentBills");
            dt.Columns.Add("BillNo", typeof(string));
            dt.Columns.Add("BillDate", typeof(string));
            dt.Columns.Add("Customer", typeof(string));
            dt.Columns.Add("AmountText", typeof(string));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("BadgeCss", typeof(string));
            return dt;
        }

        private void AddRow(DataTable dt, object billNo, object date,
                            object customer, decimal amount, string status)
        {
            DataRow row = dt.NewRow();
            row["BillNo"] = billNo;
            row["BillDate"] = date;
            row["Customer"] = customer;
            row["AmountText"] = amount.ToString("N0", EnIn());
            row["Status"] = status;
            row["BadgeCss"] = (status == "Pending") ? "badge-pending" : "badge-cash";
            dt.Rows.Add(row);
        }

        private CultureInfo EnIn()
        {
            return CultureInfo.CreateSpecificCulture("en-IN");
        }
    }
}
