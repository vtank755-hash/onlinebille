using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace vivektank1
{
    /// <summary>
    /// Add / manage customers. New customers and edits are written to the
    /// Customers table in OnlineBillingDB; the list below the form supports
    /// edit and delete. Bill Entry reads the same table for its dropdown.
    /// </summary>
    public partial class AddCustomer : Page
    {
        private const int BASE_ID = 1048;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            DashboardMaster shell = (DashboardMaster)Master;
            shell.ActivateNav("Customers");
            shell.WelcomePrefix = "Active Session:";

            if (!IsPostBack)
            {
                int id = Db.ToInt(Request.QueryString["id"]);
                if (id > 0)
                {
                    LoadCustomer(id);
                }
                else
                {
                    lblCustId.Text = "Auto ID: " + NextId();
                }
            }

            BindCustomers();
        }

        /// <summary>Next display code: CST-1048, CST-1049, ...</summary>
        private string NextId()
        {
            DataTable table = Db.Query("SELECT CustId FROM dbo.Customers");
            int max = BASE_ID - 1;
            foreach (DataRow row in table.Rows)
            {
                string code = Convert.ToString(row["CustId"]);
                int dash = code.LastIndexOf('-');
                int number;
                if (dash >= 0 && int.TryParse(code.Substring(dash + 1), out number) && number > max)
                {
                    max = number;
                }
            }
            return "CST-" + (max + 1);
        }

        private void LoadCustomer(int id)
        {
            DataTable table = Db.Query(
                "SELECT CustomerId, CustId, Name, Mobile, Address FROM dbo.Customers WHERE CustomerId = @Id",
                Db.P("@Id", id));

            if (table.Rows.Count == 0)
            {
                lblMessage.Text = "Customer not found.";
                lblMessage.Visible = true;
                return;
            }

            DataRow row = table.Rows[0];
            hdnCustomerId.Value = Convert.ToString(row["CustomerId"]);
            lblCustId.Text = "Editing: " + Convert.ToString(row["CustId"]);
            txtName.Text = Convert.ToString(row["Name"]);
            txtMobile.Text = Convert.ToString(row["Mobile"]);
            txtAddress.Text = Convert.ToString(row["Address"]);
            btnSave.Text = "✓ Update Customer";
            btnDelete.Visible = true;
        }

        private void BindCustomers()
        {
            rptCustomers.DataSource = Db.Query(
                @"SELECT CustomerId, CustId, Name, Mobile, Address
                    FROM dbo.Customers ORDER BY CustomerId");
            rptCustomers.DataBind();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AddCustomer.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string name = txtName.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string address = txtAddress.Text.Trim();
            int id = Db.ToInt(hdnCustomerId.Value);

            if (id > 0)
            {
                Db.Execute(
                    @"UPDATE dbo.Customers
                         SET Name = @Name, Mobile = @Mobile, Address = @Address
                       WHERE CustomerId = @Id",
                    Db.P("@Name", name),
                    Db.P("@Mobile", mobile),
                    Db.P("@Address", address),
                    Db.P("@Id", id));

                Response.Redirect("~/AddCustomer.aspx?saved=1");
                return;
            }

            string custId = NextId();
            Db.Execute(
                @"INSERT INTO dbo.Customers (CustId, Name, Mobile, Address, CreatedOn)
                  VALUES (@CustId, @Name, @Mobile, @Address, GETDATE())",
                Db.P("@CustId", custId),
                Db.P("@Name", name),
                Db.P("@Mobile", mobile),
                Db.P("@Address", address));

            object newId = Db.Scalar(
                "SELECT CustomerId FROM dbo.Customers WHERE CustId = @CustId",
                Db.P("@CustId", custId));
            Response.Redirect("~/BillEntry.aspx?cust=" + Db.ToInt(newId));
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteCustomer(Db.ToInt(hdnCustomerId.Value));
            Response.Redirect("~/AddCustomer.aspx");
        }

        protected void rptCustomers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                DeleteCustomer(Db.ToInt(e.CommandArgument));
                lblMessage.Text = "Customer deleted.";
                lblMessage.Visible = true;
                BindCustomers();
            }
        }

        /// <summary>Detaches any old bills before removing the customer row.</summary>
        private void DeleteCustomer(int id)
        {
            if (id <= 0) return;
            Db.Execute("UPDATE dbo.Bills SET CustomerId = NULL WHERE CustomerId = @Id", Db.P("@Id", id));
            Db.Execute("DELETE FROM dbo.Customers WHERE CustomerId = @Id", Db.P("@Id", id));
        }
    }
}
