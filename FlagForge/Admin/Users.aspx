<%@ Page Title="Admin - Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="FlagForge.Admin.Users" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Users</h1>
            <p class="muted mb-0">Manage roles and accounts.</p>
        </div>
        <div class="row-between" style="gap:10px;">
            <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Admin/Approvals.aspx") %>">Approvals</a>
            <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Admin/Categories.aspx") %>">Categories</a>
        </div>
    </div>

    <asp:Label ID="lblResult" runat="server" Visible="false" />

    <div class="card" style="margin-top:12px;">
        <table class="table">
            <thead>
                <tr><th>User</th><th>Email</th><th>Role</th><th>Joined</th><th style="text-align:right;">Actions</th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand" OnItemDataBound="rptUsers_ItemDataBound">
                    <ItemTemplate>
                        <tr>
                            <td>
                                <b><%# Server.HtmlEncode((string)Eval("Username")) %></b>
                                <asp:Literal ID="litYou" runat="server" Visible="false" Text=" &middot; <span class='muted'>you</span>" />
                                <div class="muted" style="font-size:12px;"><%# Server.HtmlEncode((string)Eval("DisplayName")) %></div>
                            </td>
                            <td class="muted"><%# Server.HtmlEncode((string)Eval("Email")) %></td>
                            <td><span class="badge badge-cat"><%# Eval("Role") %></span></td>
                            <td class="muted" style="font-size:13px;"><%# ((DateTime)Eval("CreatedAt")).ToString("MMM d, yyyy") %></td>
                            <td style="text-align:right;">
                                <asp:Panel ID="pnlActions" runat="server">
                                    <asp:Button ID="btnRole" runat="server" CssClass="btn btn-ghost btn-sm"
                                        CommandName="ToggleRole" CommandArgument='<%# Eval("UserId") %>' CausesValidation="false"
                                        Text='<%# (string)Eval("Role") == "Admin" ? "Make Member" : "Make Admin" %>' />
                                    <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-ghost btn-sm"
                                        CommandName="DeleteUser" CommandArgument='<%# Eval("UserId") %>' CausesValidation="false"
                                        Text="Delete" OnClientClick="return confirm('Delete this user? This cannot be undone.');" />
                                </asp:Panel>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>

</asp:Content>
