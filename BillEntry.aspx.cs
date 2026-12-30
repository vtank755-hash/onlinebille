using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace vivektank1
{
    /// <summary>
    /// Bill Entry code-behind. Customers and their details come from the
    /// Customers table; saving an invoice writes the Bills and BillItems
    /// rows in one SQL transaction. The item grid itself stays in ViewState
    /// while the invoice is being composed.
    /// </summary>
    public partial class BillEntry : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            DashboardMaster shell = (DashboardMaster)Master;
            shell.ActivateNav("BillEntry");
            shell.WelcomePrefix = "Active Session:";

            if (!IsPostBack)
            {
                txtBillNumber.Text = GenerateBillNo();
                txtBillDate.Text = DateTime.Today.ToString("dd-MMM-yyyy");

                DataRow row = BillRows.NewRow();
                row["Id"] = 1;
                row["ItemName"] = "";
                row["Qty"] = 1;
                row["Rate"] = 1500m;
                BillRows.Rows.Add(row);

                LoadCustomers();

                string preselect = Request.QueryString["cust"];
                if (!string.IsNullOrEmpty(preselect)
                    && ddlCustomer.Items.FindByValue(preselect) != null)
                {
                    ddlCustomer.SelectedValue = preselect;
                }

                ShowCustomerDetails();
                BindItems();
            }
        }

        /// <summary>Customer dropdown is filled from the database.</summary>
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

        /// <summary>Bill number that is not used by any saved bill.</summary>
        private string GenerateBillNo()
        {
            string stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            Random rnd = new Random();
            string billNo;

            do
            {
                billNo = "BIL-" + stamp + "-" + rnd.Next(0, 10000).ToString("D4");
            }
            while (BillNoExists(billNo));

            return billNo;
        }

        private bool BillNoExists(string billNo)
        {
            object found = Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Bills WHERE BillNo = @BillNo",
                Db.P("@BillNo", billNo));
            return Db.ToInt(found) > 0;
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

        protected void ItemField_Changed(object sender, EventArgs e)
        {
            CaptureInputs();
            BindItems();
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
            UpdateTotal();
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

        private void UpdateTotal()
        {
            lblGrandTotal.Text = "\u20B9 " + GetGrandTotal().ToString("N2");
        }

        protected string FormatAmount(object qty, object rate)
        {
            int q = 0;
            decimal r = 0m;
            int.TryParse(Convert.ToString(qty), out q);
            decimal.TryParse(Convert.ToString(rate), out r);
            return "\u20B9 " + (q * r).ToString("N2");
        }

        protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            CaptureInputs();
            ShowCustomerDetails();
        }

        /// <summary>Auto-fills Mobile and Address from the selected customer row.</summary>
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
                ? 1
                : Convert.ToInt32(BillRows.Compute("MAX(Id)", "")) + 1;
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

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/BillEntry.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            CaptureInputs();
            UpdateTotal();

            string billNo = txtBillNumber.Text.Trim();
            if (billNo.Length == 0)
            {
                billNo = GenerateBillNo();
            }

            if (BillNoExists(billNo))
            {
                billNo = GenerateBillNo();
            }

            int customerId = Db.ToInt(ddlCustomer.SelectedValue);
            DateTime billDate = Db.ParseDate(txtBillDate.Text.Trim());
            string paymentMode = (ddlPaymentMode.SelectedValue == "Cash") ? "Cash" : "Pending";
            int createdBy = Db.ToInt(Session["UserId"]);
            decimal grandTotal = GetGrandTotal();

            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand bill = new SqlCommand(
                            @"INSERT INTO dbo.Bills
                                (BillNo, BillDate, CustomerId, GrandTotal, PaymentMode, CreatedBy, CreatedOn)
                              VALUES (@BillNo, @BillDate, @CustomerId, @Total, @Mode, @CreatedBy, GETDATE())",
                            con, transaction))
                        {
                            bill.Parameters.AddWithValue("@BillNo", billNo);
                            bill.Parameters.AddWithValue("@BillDate", billDate.Date);
                            bill.Parameters.AddWithValue("@CustomerId",
                                customerId > 0 ? (object)customerId : DBNull.Value);
                            bill.Parameters.AddWithValue("@Total", grandTotal);
                            bill.Parameters.AddWithValue("@Mode", paymentMode);
                            bill.Parameters.AddWithValue("@CreatedBy",
                                createdBy > 0 ? (object)createdBy : DBNull.Value);
                            bill.ExecuteNonQuery();
                        }

                        foreach (DataRow item in BillRows.Rows)
                        {
                            string name = Convert.ToString(item["ItemName"]).Trim();
                            int qty = Convert.ToInt32(item["Qty"]);
                            decimal rate = Convert.ToDecimal(item["Rate"]);

                            if (name.Length == 0 && rate == 0m)
                            {
                                continue;
                            }
                            if (name.Length == 0)
                            {
                                name = "Item";
                            }

                            using (SqlCommand line = new SqlCommand(
                                @"INSERT INTO dbo.BillItems
                                    (BillNo, ItemName, Qty, Rate, Amount)
                                  VALUES (@BillNo, @Item, @Qty, @Rate, @Amount)",
                                con, transaction))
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

            Response.Redirect("~/Dashboard.aspx?saved=1&bill=" + Server.UrlEncode(billNo));
        }
    }
}
