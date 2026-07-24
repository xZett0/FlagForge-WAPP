<%@ Page Title="Admin - Approvals" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Approvals.aspx.cs" Inherits="FlagForge.Admin.Approvals" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Challenge approvals</h1>
            <p class="muted mb-0">Review submissions before they go live.</p>
        </div>
        <div class="row-between" style="gap:10px;">
            <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Admin/Users.aspx") %>">Users</a>
            <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Admin/Categories.aspx") %>">Categories</a>
        </div>
    </div>

    <asp:Label ID="lblResult" runat="server" Visible="false" />

    <div class="muted" style="font-size:13px;margin:12px 0;"><asp:Literal ID="litCount" runat="server" /></div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">Nothing is waiting for review right now.</p>
    </asp:Panel>

    <asp:Repeater ID="rptPending" runat="server" OnItemCommand="rptPending_ItemCommand">
        <ItemTemplate>
            <div class="card" style="margin-bottom:16px;">
                <div class="row-between" style="align-items:flex-start;">
                    <h3 class="mt-0 mb-0"><%# Server.HtmlEncode((string)Eval("Title")) %></h3>
                    <span class="mono" style="color:var(--primary);font-weight:700;"><%# Eval("BasePoints") %> pts</span>
                </div>
                <div style="display:flex;gap:8px;margin:10px 0;">
                    <span class="badge badge-<%# ((string)Eval("Difficulty")).ToLower() %>"><%# Eval("Difficulty") %></span>
                    <span class="badge badge-cat"><%# Server.HtmlEncode((string)Eval("CategoryName")) %></span>
                </div>
                <div class="muted" style="font-size:13px;margin-bottom:10px;">
                    by <%# Server.HtmlEncode((string)Eval("CreatorName")) %>
                    &middot; submitted <%# ((DateTime)Eval("CreatedAt")).ToString("MMM d, yyyy") %>
                </div>
                <div style="white-space:pre-wrap;line-height:1.6;margin-bottom:12px;"><%# Server.HtmlEncode((string)Eval("Description")) %></div>
                <asp:Literal ID="litFile" runat="server" Text='<%# BuildFileLink(Eval("FilePath")) %>' />

                <div class="field" style="margin-top:12px;">
                    <asp:TextBox ID="txtReason" runat="server" CssClass="input" placeholder="Reason (required to reject)" MaxLength="300" />
                </div>
                <div style="display:flex;gap:10px;">
                    <asp:Button runat="server" CssClass="btn btn-primary" Text="Approve"
                        CommandName="Approve" CommandArgument='<%# Eval("ChallengeId") %>' CausesValidation="false" />
                    <asp:Button runat="server" CssClass="btn btn-ghost" Text="Reject"
                        CommandName="Reject" CommandArgument='<%# Eval("ChallengeId") %>' CausesValidation="false" />
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

</asp:Content>
