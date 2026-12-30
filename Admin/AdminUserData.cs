using System;
using System.Data;

namespace vivektank1
{
    /// <summary>
    /// Admin user record. Every value is read from (or written to) the Users
    /// table of OnlineBillingDB. The Status field is derived from IsActive:
    /// 1 = Active, 0 = Inactive. Admin user lists bind directly to List().
    /// </summary>
    public class AdminUserData
    {
        public string Id;
        public string Name;
        public string Email;
        public string Mobile;
        public string Status;
        public string Address;
        public string Bills;
        public string RegDate;
        public string Initials;
        public string AvatarCss;

        private static readonly string[] Avatars =
            { "admin-avatar-blue", "admin-avatar-green", "admin-avatar-purple" };

        public AdminUserData()
        {
        }

        private AdminUserData(DataRow row)
        {
            int id = Db.ToInt(row["UserId"]);
            Id = Db.DisplayId(id);
            Name = Convert.ToString(row["FullName"]);
            Email = Convert.ToString(row["Email"]);
            Mobile = Convert.ToString(row["Mobile"]);
            Status = Convert.ToBoolean(row["IsActive"]) ? "Active" : "Inactive";
            Address = (row.Table.Columns.Contains("Address") && row["Address"] != DBNull.Value)
                ? Convert.ToString(row["Address"]) : "";
            Bills = row.Table.Columns.Contains("Bills") ? Db.ToInt(row["Bills"]).ToString() : "0";
            RegDate = Db.FormatDate(row["CreatedOn"]);
            Initials = MakeInitials(Name);
            AvatarCss = Avatars[Math.Abs(id) % Avatars.Length];
        }

        private static string MakeInitials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "-";
            string[] parts = name.Trim().Split(' ');
            if (parts.Length >= 2 && parts[0].Length > 0 && parts[parts.Length - 1].Length > 0)
            {
                return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
            }
            return name.Substring(0, 1).ToUpper();
        }

        /// <summary>Rows for an admin list: Active, Inactive, New or All.</summary>
        public static DataTable List(string filter)
        {
            string where = "";
            string top = "";
            string order = "u.UserId";

            if (filter == "Active") where = "WHERE u.IsActive = 1";
            else if (filter == "Inactive") where = "WHERE u.IsActive = 0";
            else if (filter == "New") { top = "TOP 5 "; order = "u.CreatedOn DESC"; }

            string sql =
                @"SELECT " + top + @"u.UserId, u.FullName, u.Email, u.Mobile, u.IsActive,
                         u.Address, u.CreatedOn,
                         (SELECT COUNT(*) FROM dbo.Bills b WHERE b.CreatedBy = u.UserId) AS Bills
                    FROM dbo.Users u " + where + @"
                   ORDER BY " + order;

            DataTable source = Db.Query(sql);
            DataTable result = new DataTable("AdminUsers");
            result.Columns.Add("Id", typeof(string));
            result.Columns.Add("Name", typeof(string));
            result.Columns.Add("Email", typeof(string));
            result.Columns.Add("Mobile", typeof(string));
            result.Columns.Add("RegDate", typeof(string));
            result.Columns.Add("Status", typeof(string));
            result.Columns.Add("StatusCss", typeof(string));
            result.Columns.Add("Initials", typeof(string));
            result.Columns.Add("AvatarCss", typeof(string));
            result.Columns.Add("Bills", typeof(string));
            result.Columns.Add("Address", typeof(string));

            foreach (DataRow row in source.Rows)
            {
                AdminUserData user = new AdminUserData(row);
                DataRow item = result.NewRow();
                item["Id"] = user.Id;
                item["Name"] = user.Name;
                item["Email"] = user.Email;
                item["Mobile"] = user.Mobile;
                item["RegDate"] = user.RegDate;
                item["Status"] = user.Status;
                item["StatusCss"] = (user.Status == "Active")
                    ? "admin-badge-active" : "admin-badge-inactive";
                item["Initials"] = user.Initials;
                item["AvatarCss"] = user.AvatarCss;
                item["Bills"] = user.Bills;
                item["Address"] = user.Address;
                result.Rows.Add(item);
            }
            return result;
        }

        /// <summary>Reads one user by its USR-### display id.</summary>
        public static AdminUserData Get(string id)
        {
            int userId = Db.ParseId(id);
            DataTable rows = Db.Query(
                @"SELECT u.UserId, u.FullName, u.Email, u.Mobile, u.IsActive,
                         u.Address, u.CreatedOn,
                         (SELECT COUNT(*) FROM dbo.Bills b WHERE b.CreatedBy = u.UserId) AS Bills
                    FROM dbo.Users u WHERE u.UserId = @Id",
                Db.P("@Id", userId));

            if (rows.Rows.Count == 0)
            {
                rows = Db.Query(
                    @"SELECT TOP 1 u.UserId, u.FullName, u.Email, u.Mobile, u.IsActive,
                             u.Address, u.CreatedOn,
                             (SELECT COUNT(*) FROM dbo.Bills b WHERE b.CreatedBy = u.UserId) AS Bills
                        FROM dbo.Users u ORDER BY u.UserId");
            }
            return rows.Rows.Count == 0 ? new AdminUserData() : new AdminUserData(rows.Rows[0]);
        }

        /// <summary>Updates the editable profile fields of one user.</summary>
        public static void Save(AdminUserData user)
        {
            int id = Db.ParseId(user.Id);
            if (id <= 0) return;

            Db.Execute(
                @"UPDATE dbo.Users
                     SET FullName = @Name, Email = @Email, Mobile = @Mobile,
                         Address = @Address,
                         IsActive = @Active
                   WHERE UserId = @Id",
                Db.P("@Name", user.Name),
                Db.P("@Email", user.Email),
                Db.P("@Mobile", user.Mobile),
                Db.P("@Address", user.Address),
                Db.P("@Active", user.Status == "Active" ? 1 : 0),
                Db.P("@Id", id));
        }

        /// <summary>Deletes a user (old bills become walk-in bills).</summary>
        public static void Delete(string id)
        {
            int userId = Db.ParseId(id);
            if (userId <= 0) return;
            Db.Execute("UPDATE dbo.Bills SET CreatedBy = NULL WHERE CreatedBy = @Id",
                       Db.P("@Id", userId));
            Db.Execute("DELETE FROM dbo.Users WHERE UserId = @Id", Db.P("@Id", userId));
        }
    }
}
