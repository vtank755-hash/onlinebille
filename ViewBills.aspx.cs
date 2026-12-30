using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// View Bills code-behind. The list is read from the Bills table and can
    /// be filtered by a From/To date range, by Cash/Pending status and by a
    /// customer name or bill number search text.
    /// </summary>
    public partial class ViewBills : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            ((DashboardMaster)Master).ActivateNav("ViewBills");

            if (!IsPostBack)
            {
                BindBills();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindBills();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            ddlStatus.SelectedIndex = 0;
            txtSearch.Text = "";
            BindBills();
        }

        private void BindBills()
        {
            string fromText = txtFromDate.Text.Trim();
            string toText = txtToDate.Text.Trim();

            object fromDate = fromText.Length == 0
                ? DBNull.Value : (object)Db.ParseDate(fromText).Date;
            object toDate = toText.Length == 0
                ? DBNull.Value : (object)Db.ParseDate(toText).Date.AddDays(1);

            string status = ddlStatus.SelectedValue;
            string search = txtSearch.Text.Trim();

            DataTable bills = Db.Query(
                @"SELECT b.BillNo, b.BillDate,
                         ISNULL(c.Name, N'Walk-in Customer') AS Customer,
                         b.GrandTotal, b.PaymentMode
                    FROM dbo.Bills b
                    LEFT JOIN dbo.Customers c ON c.CustomerId = b.CustomerId
                   WHERE (@From IS NULL OR b.BillDate >= @From)
                     AND (@To IS NULL OR b.BillDate < @To)
                     AND (@Status = N'' OR b.PaymentMode = @Status)
                     AND (@Search = N''
                          OR c.Name LIKE N'%' + @Search + N'%'
                          OR b.BillNo LIKE N'%' + @Search + N'%')
                   ORDER BY b.BillDate DESC, b.CreatedOn DESC",
                Db.P("@From", fromDate),
                Db.P("@To", toDate),
                Db.P("@Status", status),
                Db.P("@Search", search));

            DataTable list = new DataTable("AllBills");
            list.Columns.Add("BillNo", typeof(string));
            list.Columns.Add("BillDate", typeof(string));
            list.Columns.Add("Customer", typeof(string));
            list.Columns.Add("AmountText", typeof(string));
            list.Columns.Add("Status", typeof(string));
            list.Columns.Add("BadgeCss", typeof(string));

            foreach (DataRow bill in bills.Rows)
            {
                string mode = Convert.ToString(bill["PaymentMode"]);
                DataRow row = list.NewRow();
                row["BillNo"] = Convert.ToString(bill["BillNo"]);
                row["BillDate"] = Db.FormatDate(bill["BillDate"]);
                row["Customer"] = Convert.ToString(bill["Customer"]);
                row["AmountText"] = Db.ToDecimal(bill["GrandTotal"]).ToString("N0", EnIn());
                row["Status"] = mode;
                row["BadgeCss"] = (mode == "Cash") ? "badge-cash" : "badge-pending";
                list.Rows.Add(row);
            }

            rptBills.DataSource = list;
            rptBills.DataBind();

            lblEmpty.Visible = (list.Rows.Count == 0);
            lblTotalRecords.Text = "Total Records: " + list.Rows.Count;
        }

        private CultureInfo EnIn()
        {
            return CultureInfo.CreateSpecificCulture("en-IN");
        }
    }
}
