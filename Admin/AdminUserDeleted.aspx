<%@ Page Title="User Deleted" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AdminUserDeleted.aspx.cs" Inherits="vivektank1.AdminUserDeleted" %>

<%-- "User Deleted Successfully" page - opened when the admin presses the
     red "Delete User" button on AdminDeleteUser.aspx.
     STATIC design page: shows the success message of the design; the
     "Back to User List" button returns to the user list.
     Database phase: the delete page runs the DELETE, then redirects here. --%>
<asp:Content ID="UserDeletedContent" ContentPlaceHolderID="AdminContent" runat="server">

    <%-- ================== USER DELETED SUCCESS CARD =================== --%>
    <div class="admin-deleted-card">

        <%-- --------------------- GREEN CHECK ------------------------- --%>
        <span class="admin-deleted-icon">
            <span class="admin-deleted-icon-core">
                <svg viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
                    <path d="M9 16.17 4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z" />
                </svg>
            </span>
        </span>

        <h2 class="admin-deleted-title">User Deleted Successfully</h2>

        <p class="admin-deleted-text">The selected user account and all associated
            information have been permanently removed from the system.</p>

        <%-- ------------------- BACK TO USER LIST --------------------- --%>
        <a class="admin-deleted-back" href="AdminAllUsers.aspx">Back to User List</a>

    </div>

</asp:Content>
