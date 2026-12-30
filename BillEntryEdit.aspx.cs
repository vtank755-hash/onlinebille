using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace vivektank1
{
    /// <summary>
    /// Edit Bill code-behind. Loads ?bill=BIL-... from the Bills / BillItems
    /// tables, updates both tables in one transaction on "Update Invoice"
    /// and removes the invoice on "Delete Bill".
    /// </summary>
    public partial class BillEntryEdit : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            ((DashboardMaster)Master).ActivateNav("BillEntry");

            if (!IsPostBack)
            {
                LoadCustomers();

                string billNo = (Request.QueryString["bill"] ?? "").Trim();
                if (billNo.Length == 0 || !LoadBill(billNo))
                {
                    lblError.Text = "Bill not found.";
                    lblError.Visible = true;
                    btnUpdate.Enabled = false;
                    btnDelete.Enabled = false;
                }
            }
        }

        private void LoadCustomers()
        {
            ddlCustomer.Items.Clear();
            ddlCustomer.Items.Add(new ListItem("-- Select Customer --", ""));
            DataTable customers = Db.Query(
                "SELECT CustomerId, Name FROM dbo.Customers ORDER BY Name");
            foreach (DataRow row in customers.Rows)
            {
                ddlCustomer.Items.Add(new ListItem(
                    Convert.ToString(row["Name"]),
                    Convert.ToString(row["CustomerId"])));
            }
        }

        private bool LoadBill(string billNo)
        {
            DataTable bills = Db.Query(
                @"SELECT b.BillNo, b.BillDate, b.CustomerId, b.GrandTotal,
                         b.PaymentMode, ISNULL(c.Name, N'') AS Customer,
                         ISNULL(c.Mobile, N'') AS Mobile, ISNULL(c.Address, N'') AS Address
                    FROM dbo.Bills b
                    LEFT JOIN dbo.Customers c ON c.CustomerId = b.CustomerId
                   WHERE b.BillNo = @BillNo",
                Db.P("@BillNo", billNo));

            if (bills.Rows.Count == 0)
            {
                return false;
            }

            DataRow bill = bills.Rows[0];
            txtBillNumber.Text = Convert.ToString(bill["BillNo"]);
            txtBillDate.Text = Db.FormatDate(bill["BillDate"]);
            txtMobile.Text = Convert.ToString(bill["Mobile"]);
            txtAddress.Text = Convert.ToString(bill["Address"]);

            string customerId = Convert.ToString(bill["CustomerId"]);
            if (ddlCustomer.Items.FindByValue(customerId) != null)
            {
                ddlCustomer.SelectedValue = customerId;
            }

            ddlPaymentMode.SelectedValue = (Convert.ToString(bill["PaymentMode"]) == "Cash")
                ? "Cash" : "Pending";

            DataTable lines = Db.Query(
                @"SELECT ItemName, Qty, Rate FROM dbo.BillItems
                   WHERE BillNo = @BillNo ORDER BY ItemId",
                Db.P("@BillNo", billNo));

            int sno = 1;
            foreach (DataRow line in lines.Rows)
            {
                DataRow row = BillRows.NewRow();
                row["Id"] = sno++;
                row["ItemName"] = Convert.ToString(line["ItemName"]);
                row["Qty"] = Db.ToInt(line["Qty"]);
                row["Rate"] = Db.ToDecimal(line["Rate"]);
                BillRows.Rows.Add(row);
            }

            if (BillRows.Rows.Count == 0)
            {
                DataRow row = BillRows.NewRow();
                row["Id"] = 1;
                row["ItemName"] = "";
                row["Qty"] = 1;
                row["Rate"] = 0m;
                BillRows.Rows.Add(row);
            }

            BindItems();
            return true;
        }

        private DataTable BillRows
        {
            get
            {
                DataTable dt = ViewState["BillItems"] as DataTable;
                if (dt == null)
                {
                    dt = new DataTable("BillItems");
                    dt.Columns.Add("Id", typeof(int));
                    dt.Columns.Add("ItemName", typeof(string));
                    dt.Columns.Add("Qty", typeof(int));
                    dt.Columns.Add("Rate", typeof(decimal));
                    ViewState["BillItems"] = dt;
                }
                return dt;
            }
        }

        private void BindItems()
        {
            rptItems.DataSource = BillRows;
            rptItems.DataBind();
            lblGrandTotal.Text = "\u20B9 " + GetGrandTotal().ToString("N2");
        }

        private decimal GetGrandTotal()
        {
            decimal total = 0m;
            foreach (DataRow row in BillRows.Rows)
            {
                total += Convert.ToInt32(row["Qty"]) * Convert.ToDecimal(row["Rate"]);
            }
            return total;
        }

        protected string FormatAmount(object qty, object rate)
        {
            int q = 0;
            decimal r = 0m;
            int.TryParse(Convert.ToString(qty), out q);
            decimal.TryParse(Convert.ToString(rate), out r);
            return "\u20B9 " + (q * r).ToString("N2");
        }

        private void CaptureInputs()
        {
            for (int i = 0; i < rptItems.Items.Count && i < BillRows.Rows.Count; i++)
            {
                TextBox txtName = (TextBox)rptItems.Items[i].FindControl("txtItemName");
                TextBox txtQty = (TextBox)rptItems.Items[i].FindControl("txtQty");
                TextBox txtRate = (TextBox)rptItems.Items[i].FindControl("txtRate");

                DataRow row = BillRows.Rows[i];
                row["ItemName"] = txtName.Text.Trim();

                int qty;
                row["Qty"] = (int.TryParse(txtQty.Text.Trim(), out qty) && qty > 0) ? qty : 1;

                decimal rate;
                row["Rate"] = (decimal.TryParse(txtRate.Text.Trim(), out rate) && rate >= 0) ? rate : 0m;
            }
        }

        protected void ItemField_Changed(object sender, EventArgs e)
        {
            CaptureInputs();
            BindItems();
        }

        protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            CaptureInputs();
            ShowCustomerDetails();
            BindItems();
        }

        private void ShowCustomerDetails()
        {
            int customerId = Db.ToInt(ddlCustomer.SelectedValue);
            if (customerId == 0)
            {
                txtMobile.Text = "";
                txtAddress.Text = "";
                return;
            }

            DataTable customers = Db.Query(
                "SELECT Mobile, Address FROM dbo.Customers WHERE CustomerId = @Id",
                Db.P("@Id", customerId));
            if (customers.Rows.Count > 0)
            {
                txtMobile.Text = Convert.ToString(customers.Rows[0]["Mobile"]);
                txtAddress.Text = Convert.ToString(customers.Rows[0]["Address"]);
            }
        }

        protected void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AddCustomer.aspx");
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            CaptureInputs();

            DataRow row = BillRows.NewRow();
            row["Id"] = BillRows.Rows.Count == 0
                ? 1 : Convert.ToInt32(BillRows.Compute("MAX(Id)", "")) + 1;
            row["ItemName"] = "";
            row["Qty"] = 1;
            row["Rate"] = 0m;
            BillRows.Rows.Add(row);

            BindItems();
        }

        protected void btnDeleteRow_Click(object sender, EventArgs e)
        {
            CaptureInputs();

            int index = ((RepeaterItem)((Control)sender).NamingContainer).ItemIndex;
            if (index >= 0 && index < BillRows.Rows.Count)
            {
                BillRows.Rows.RemoveAt(index);
            }

            if (BillRows.Rows.Count == 0)
            {
                DataRow row = BillRows.NewRow();
                row["Id"] = 1;
                row["ItemName"] = "";
                row["Qty"] = 1;
                row["Rate"] = 0m;
                BillRows.Rows.Add(row);
            }

            BindItems();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ViewBills.aspx");
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            CaptureInputs();

            string billNo = txtBillNumber.Text.Trim();
            if (billNo.Length == 0)
            {
                Response.Redirect("~/ViewBills.aspx");
                return;
            }

            int customerId = Db.ToInt(ddlCustomer.SelectedValue);
            DateTime billDate = Db.ParseDate(txtBillDate.Text.Trim());
            string mode = (ddlPaymentMode.SelectedValue == "Cash") ? "Cash" : "Pending";

            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand update = new SqlCommand(
                            @"UPDATE dbo.Bills
                                 SET BillDate = @Date, CustomerId = @CustomerId,
                                     GrandTotal = @Total, PaymentMode = @Mode
                               WHERE BillNo = @BillNo", con, transaction))
                        {
                            update.Parameters.AddWithValue("@Date", billDate.Date);
                            update.Parameters.AddWithValue("@CustomerId",
                                customerId > 0 ? (object)customerId : DBNull.Value);
                            update.Parameters.AddWithValue("@Total", GetGrandTotal());
                            update.Parameters.AddWithValue("@Mode", mode);
                            update.Parameters.AddWithValue("@BillNo", billNo);
                            update.ExecuteNonQuery();
                        }

                        using (SqlCommand clear = new SqlCommand(
                            "DELETE FROM dbo.BillItems WHERE BillNo = @BillNo", con, transaction))
                        {
                            clear.Parameters.AddWithValue("@BillNo", billNo);
                            clear.ExecuteNonQuery();
                        }

                        foreach (DataRow item in BillRows.Rows)
                        {
                            string name = Convert.ToString(item["ItemName"]).Trim();
                            int qty = Convert.ToInt32(item["Qty"]);
                            decimal rate = Convert.ToDecimal(item["Rate"]);

                            if (name.Length == 0 && rate == 0m) continue;
                            if (name.Length == 0) name = "Item";

                            using (SqlCommand line = new SqlCommand(
                                @"INSERT INTO dbo.BillItems (BillNo, ItemName, Qty, Rate, Amount)
                                  VALUES (@BillNo, @Item, @Qty, @Rate, @Amount)", con, transaction))
                            {
                                line.Parameters.AddWithValue("@BillNo", billNo);
                                line.Parameters.AddWithValue("@Item", name);
                                line.Parameters.AddWithValue("@Qty", qty);
                                line.Parameters.AddWithValue("@Rate", rate);
                                line.Parameters.AddWithValue("@Amount", qty * rate);
                                line.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            Response.Redirect("~/BillDetails.aspx?bill=" + Server.UrlEncode(billNo));
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string billNo = txtBillNumber.Text.Trim();
            if (billNo.Length == 0)
            {
                Response.Redirect("~/ViewBills.aspx");
                return;
            }

            Db.Execute("DELETE FROM dbo.BillItems WHERE BillNo = @BillNo", Db.P("@BillNo", billNo));
            Db.Execute("DELETE FROM dbo.Bills WHERE BillNo = @BillNo", Db.P("@BillNo", billNo));
            Response.Redirect("~/ViewBills.aspx");
        }
    }
}
