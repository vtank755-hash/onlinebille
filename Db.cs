using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace vivektank1
{
    /// <summary>
    /// Shared ADO.NET helper for the whole site. Every page reads and writes
    /// the OnlineBillingDB.mdf file through the "BillingDB" connection string
    /// in Web.config. All queries are parameterised.
    /// </summary>
    public static class Db
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["BillingDB"].ConnectionString; }
        }

        /// <summary>Creates a parameter, converting null to DBNull.</summary>
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>Runs a SELECT and returns a DataTable.</summary>
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        /// <summary>Runs a scalar SELECT (COUNT, SUM, single value).</summary>
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                con.Open();
                object value = cmd.ExecuteScalar();
                return (value == null || value == DBNull.Value) ? null : value;
            }
        }

        /// <summary>Runs INSERT / UPDATE / DELETE and returns affected rows.</summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int ToInt(object value)
        {
            int result;
            return (value != null && int.TryParse(Convert.ToString(value), out result)) ? result : 0;
        }

        public static decimal ToDecimal(object value)
        {
            decimal result;
            return (value != null && decimal.TryParse(Convert.ToString(value), out result)) ? result : 0m;
        }

        /// <summary>UserId 7 is displayed as USR-007 on the admin pages.</summary>
        public static string DisplayId(int userId)
        {
            return "USR-" + userId.ToString("D3");
        }

        /// <summary>Converts USR-007 back to 7; also accepts a plain integer.</summary>
        public static int ParseId(string displayId)
        {
            if (string.IsNullOrEmpty(displayId)) return 0;
            string text = displayId.Trim();
            int dash = text.IndexOf('-');
            if (dash >= 0) text = text.Substring(dash + 1);
            int result;
            return int.TryParse(text, out result) ? result : 0;
        }

        /// <summary>Parses dates typed in the dd-MMM-yyyy format used by the UI.</summary>
        public static DateTime ParseDate(string text)
        {
            DateTime date;
            if (DateTime.TryParseExact(text, "dd-MMM-yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out date))
            {
                return date;
            }
            if (DateTime.TryParse(text, out date)) return date;
            return DateTime.Today;
        }

        public static string FormatDate(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            DateTime date;
            return DateTime.TryParse(Convert.ToString(value), out date)
                ? date.ToString("dd-MMM-yyyy")
                : Convert.ToString(value);
        }
    }
}
