<%@ Page Title="Admin - Categories" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="FlagForge.Admin.Categories" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Categories</h1>
            <p class="muted mb-0">Add, rename, or remove challenge categories.</p>
        </div>
        <div class="row-between" style="gap:10px;">
            <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Admin/Approvals.aspx") %>">Approvals</a>
            <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Admin/Users.aspx") %>">Users</a>
        </div>
    </div>

    <asp:Label ID="lblResult" runat="server" Visible="false" />

    <div class="grid grid-2" style="align-items:start;">
        <div class="card">
            <h3 class="mt-0"><asp:Literal ID="litFormTitle" runat="server" Text="New category" /></h3>
            <asp:ValidationSummary runat="server" CssClass="notice notice-error"
                HeaderText="Please fix the following:" DisplayMode="BulletList" />
            <asp:HiddenField ID="hfEditId" runat="server" Value="0" />

            <div class="field">
                <label>Name</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="input" MaxLength="60" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" Display="Dynamic" CssClass="err" ErrorMessage="Enter a category name." />
            </div>
            <div class="field">
                <label>Slug</label>
                <asp:TextBox ID="txtSlug" runat="server" CssClass="input mono" MaxLength="60" placeholder="e.g. web" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSlug" Display="Dynamic" CssClass="err" ErrorMessage="Enter a slug." />
                <p class="muted" style="font-size:12px;margin-top:6px;">Lowercase letters, numbers and hyphens only.</p>
            </div>
            <div style="display:flex;gap:10px;">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Add category" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-ghost" Text="Cancel" Visible="false" CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>

        <div class="card">
            <table class="table">
                <thead>
                    <tr><th>Name</th><th>Slug</th><th>Challenges</th><th style="text-align:right;">Actions</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand" OnItemDataBound="rptCategories_ItemDataBound">
                        <ItemTemplate>
                            <tr>
                                <td><%# Server.HtmlEncode((string)Eval("Name")) %></td>
                                <td class="mono muted"><%# Server.HtmlEncode((string)Eval("Slug")) %></td>
                                <td class="muted"><asp:Literal ID="litCount" runat="server" /></td>
                                <td style="text-align:right;">
                                    <asp:Button runat="server" CssClass="btn btn-ghost btn-sm" Text="Edit"
                                        CommandName="EditCat" CommandArgument='<%# Eval("CategoryId") %>' CausesValidation="false" />
                                    <asp:Button runat="server" CssClass="btn btn-ghost btn-sm" Text="Delete"
                                        CommandName="DeleteCat" CommandArgument='<%# Eval("CategoryId") %>' CausesValidation="false"
                                        OnClientClick="return confirm('Delete this category?');" />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

</asp:Content>
