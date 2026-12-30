<%@ Page Title="Delete User" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDeleteUser.aspx.cs" Inherits="vivektank1.AdminDeleteUser" %>

<%-- Delete User confirmation page - opened from the delete (trash) button of
     the admin user lists (AdminDeleteUser.aspx?id=USR-003).
     STATIC page: shows the user that would be removed and the warning text.
     "Delete User" does NOT delete anything yet; "Cancel" goes back.
     Database phase: wire "Delete User" to DELETE FROM Users (ADO.NET). --%>
<asp:Content ID="DeleteUserContent" ContentPlaceHolderID="AdminContent" runat="server">

    <%-- ======================= DELETE USER CARD ======================== --%>
    <div class="admin-delete-card">

        <%-- ---------------------- WARNING ICON ------------------------ --%>
        <span class="admin-delete-icon">
            <svg viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
                <path d="M12 2 1 21h22L12 2zm1 14h-2v2h2v-2zm0-7h-2v5h2V9z" />
            </svg>
        </span>

        <h2 class="admin-delete-title">Delete User</h2>
        <p class="admin-delete-sub">Are you sure you want to delete this user?</p>

        <%-- ------------- THE USER THAT WOULD BE REMOVED --------------- --%>
        <div class="admin-delete-user-box">

            <div class="admin-delete-user">
                <span class="admin-delete-avatar" ID="lblInitials" runat="server">VT</span>
                <span class="admin-delete-user-info">
                    <span class="admin-delete-id" ID="lblUserId" runat="server">USR-003</span>
                    <span class="admin-delete-name" ID="lblName" runat="server">vivek tank</span>
                    <span class="admin-delete-email" ID="lblEmail" runat="server">vtank@email.com</span>
                </span>
            </div>

            <div class="admin-delete-meta">
                <span class="admin-delete-meta-item">
                    <span class="admin-delete-meta-label">Mobile Number</span>
                    <span class="admin-delete-meta-value" ID="lblMobile" runat="server">9876543212</span>
                </span>
                <span class="admin-delete-meta-item">
                    <span class="admin-delete-meta-label">Total Bills</span>
                    <span class="admin-delete-meta-value" ID="lblBills" runat="server">12</span>
                </span>
            </div>

        </div>

        <%-- ---------------------- WARNING NOTE ------------------------ --%>
        <p class="admin-delete-note">
            <span class="admin-delete-note-icon">i</span>
            <span>This action may permanently remove the user's account and associated
                information. This process cannot be undone.</span>
        </p>

        <%-- ------------------ CANCEL / DELETE USER -------------------- --%>
        <div class="admin-delete-actions">
            <a class="admin-delete-cancel" ID="lnkCancel" runat="server" href="AdminDashboard.aspx">Cancel</a>
            <asp:Button ID="btnDelete" runat="server" Text="Delete User"
                CssClass="admin-delete-confirm" CausesValidation="false"
                OnClientClick="return confirm('Permanently delete this user?');"
                OnClick="btnDelete_Click" />
        </div>

    </div>

</asp:Content>
