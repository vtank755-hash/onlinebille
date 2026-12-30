using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;

namespace vivektank1
{
    /// <summary>
    /// Bill Details code-behind. The invoice and its line items are read
    /// from the Bills / BillItems tables. The page also offers Print (browser
    /// print dialog) and Download (a self-contained HTML invoice file).
    /// </summary>
    public partial class BillDetails : Page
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
                ShowBill();
            }
        }

        private void ShowBill()
        {
            string billNo = (Request.QueryString["bill"] ?? "").Trim();
            if (billNo.Length == 0)
            {
                ShowNotFound();
                return;
            }

            DataTable bills = Db.Query(
                @"SELECT b.BillNo, b.BillDate,
                         ISNULL(c.Name, N'Walk-in Customer') AS Customer,
                         ISNULL(c.Mobile, N'') AS Mobile,
                         ISNULL(c.Address, N'') AS Address,
                         b.PaymentMode, b.GrandTotal
                    FROM dbo.Bills b
                    LEFT JOIN dbo.Customers c ON c.CustomerId = b.CustomerId
                   WHERE b.BillNo = @BillNo",
                Db.P("@BillNo", billNo));

            if (bills.Rows.Count == 0)
            {
                ShowNotFound();
                return;
            }

            DataRow bill = bills.Rows[0];
            lblBillNo.Text = Convert.ToString(bill["BillNo"]);
            lblDate.Text = Db.FormatDate(bill["BillDate"]);
            lblCustomer.Text = Convert.ToString(bill["Customer"]);
            lblMobile.Text = Convert.ToString(bill["Mobile"]);
            lblAddress.Text = Convert.ToString(bill["Address"]);
            SetStatus(Convert.ToString(bill["PaymentMode"]));

            DataTable items = ItemTable();
            DataTable lines = Db.Query(
                @"SELECT ItemName, Qty, Rate, Amount
                    FROM dbo.BillItems WHERE BillNo = @BillNo ORDER BY ItemId",
                Db.P("@BillNo", billNo));

            foreach (DataRow line in lines.Rows)
            {
                AddItemRow(items, line["ItemName"], line["Qty"], line["Rate"], line["Amount"]);
            }

            lblNoItems.Visible = (items.Rows.Count == 0);
            BindItems(items, Db.ToDecimal(bill["GrandTotal"]));
        }

        private void SetStatus(string status)
        {
            string word = (status == "Cash") ? "Cash" : "Pending";
            lblMode.Text = word;
            lblStatus.Text = word;
            lblStatus.CssClass = (word == "Cash") ? "badge badge-cash" : "badge badge-pending";
        }

        private void ShowNotFound()
        {
            pnlCard.Visible = false;
            lblNotFound.Visible = true;
        }

        private void BindItems(DataTable items, decimal total)
        {
            rptItems.DataSource = items;
            rptItems.DataBind();

            lblSubtotal.Text = total.ToString("N2", EnIn());
            lblGrandTotal.Text = total.ToString("N2", EnIn());
        }

        private DataTable ItemTable()
        {
            DataTable dt = new DataTable("BillDetailItems");
            dt.Columns.Add("Sno", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Qty", typeof(object));
            dt.Columns.Add("RateText", typeof(string));
            dt.Columns.Add("AmountText", typeof(string));
            return dt;
        }

        private void AddItemRow(DataTable dt, object name, object qty,
                                object rate, object amount)
        {
            DataRow row = dt.NewRow();
            row["Sno"] = dt.Rows.Count + 1;
            row["ItemName"] = Convert.ToString(name);
            row["Qty"] = Convert.ToInt32(qty);

            decimal r = Db.ToDecimal(rate);
            decimal a = Db.ToDecimal(amount);
            row["RateText"] = r.ToString("N2", EnIn());
            row["AmountText"] = a.ToString("N2", EnIn());
            dt.Rows.Add(row);
        }

        private CultureInfo EnIn()
        {
            return CultureInfo.CreateSpecificCulture("en-IN");
        }

        /// <summary>Writes the invoice as a downloadable HTML file.</summary>
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            string billNo = (Request.QueryString["bill"] ?? "").Trim();
            if (billNo.Length == 0)
            {
                return;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<!DOCTYPE html><html><head><meta charset='utf-8'>");
            html.Append("<title>Bill ").Append(HttpUtility.HtmlEncode(billNo)).Append("</title>");
            html.Append("<style>body{font-family:Arial,sans-serif;margin:32px;color:#222}");
            html.Append("h1{font-size:22px}table{border-collapse:collapse;width:100%;margin-top:18px}");
            html.Append("th,td{border:1px solid #ccc;padding:8px;text-align:left}");
            html.Append("th{background:#f2f2f2}.total{font-size:18px;font-weight:bold;margin-top:18px}");
            html.Append("</style></head><body>");
            html.Append("<h1>Online Billing System - Invoice</h1>");
            html.Append("<p><b>Bill No:</b> ").Append(HttpUtility.HtmlEncode(lblBillNo.Text)).Append("</p>");
            html.Append("<p><b>Date:</b> ").Append(HttpUtility.HtmlEncode(lblDate.Text)).Append("</p>");
            html.Append("<p><b>Customer:</b> ").Append(HttpUtility.HtmlEncode(lblCustomer.Text)).Append("</p>");
            html.Append("<p><b>Mobile:</b> ").Append(HttpUtility.HtmlEncode(lblMobile.Text)).Append("</p>");
            html.Append("<p><b>Address:</b> ").Append(HttpUtility.HtmlEncode(lblAddress.Text)).Append("</p>");
            html.Append("<p><b>Payment Mode:</b> ").Append(HttpUtility.HtmlEncode(lblMode.Text)).Append("</p>");
            html.Append("<table><thead><tr><th>#</th><th>Item</th><th>Qty</th>");
            html.Append("<th>Rate</th><th>Amount</th></tr></thead><tbody>");

            DataTable lines = Db.Query(
                @"SELECT ItemName, Qty, Rate, Amount
                    FROM dbo.BillItems WHERE BillNo = @BillNo ORDER BY ItemId",
                Db.P("@BillNo", billNo));

            int sno = 1;
            foreach (DataRow line in lines.Rows)
            {
                html.Append("<tr><td>").Append(sno++).Append("</td><td>")
                    .Append(HttpUtility.HtmlEncode(Convert.ToString(line["ItemName"])))
                    .Append("</td><td>").Append(Convert.ToInt32(line["Qty"]))
                    .Append("</td><td>").Append(Db.ToDecimal(line["Rate"]).ToString("N2", EnIn()))
                    .Append("</td><td>").Append(Db.ToDecimal(line["Amount"]).ToString("N2", EnIn()))
                    .Append("</td></tr>");
            }

            html.Append("</tbody></table>");
            html.Append("<p class='total'>Grand Total: &#8377; ")
                .Append(HttpUtility.HtmlEncode(lblGrandTotal.Text)).Append("</p>");
            html.Append("</body></html>");

            string fileName = "Bill_" + billNo.Replace(" ", "_") + ".html";
            fileName = fileName.Replace("/", "_").Replace("\\", "_").Replace(":", "_");

            Response.Clear();
            Response.ContentType = "text/html";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.Write(html.ToString());
            Response.End();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ViewBills.aspx");
        }
    }
}
