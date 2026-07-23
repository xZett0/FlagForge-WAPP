<%@ Page Title="Write-ups" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="FlagForge.WriteUps.List" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Write-ups</h1>
            <p class="muted mb-0">Solution walkthroughs for challenges people have solved.</p>
        </div>
        <a class="btn btn-primary" href="<%= ResolveUrl("~/WriteUps/Create.aspx") %>">Write one</a>
    </div>

    <div class="card" style="margin-bottom:18px;">
        <div style="display:grid;grid-template-columns:2fr 1fr 1fr auto;gap:12px;align-items:end;">
            <div class="field mb-0">
                <label>Search by challenge or title</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="input" />
            </div>
            <div class="field mb-0">
                <label>Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="input" />
            </div>
            <div class="field mb-0">
                <label>Author</label>
                <asp:TextBox ID="txtAuthor" runat="server" CssClass="input" />
            </div>
            <div class="field mb-0">
                <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-primary" Text="Apply" OnClick="btnFilter_Click" />
            </div>
        </div>
        <div style="display:flex;gap:12px;align-items:center;margin-top:12px;">
            <asp:LinkButton ID="lnkClear" runat="server" CssClass="muted" Text="Clear filters" OnClick="lnkClear_Click" style="margin-left:auto;font-size:13px;" />
        </div>
    </div>

    <div class="muted" style="font-size:13px;margin-bottom:12px;"><asp:Literal ID="litCount" runat="server" /></div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">No write-ups match. Try clearing the filters, or be the first to publish one for a challenge you solved.</p>
    </asp:Panel>

    <asp:Repeater ID="rptWriteUps" runat="server">
        <HeaderTemplate><div class="grid grid-2"></HeaderTemplate>
        <ItemTemplate>
            <a class="card" style="text-decoration:none;display:block;" href='<%# ResolveUrl("~/WriteUps/Detail.aspx?id=" + Eval("WriteUpId")) %>'>
                <h3 class="mt-0 mb-0" style="color:var(--text);"><%# Server.HtmlEncode((string)Eval("Title")) %></h3>
                <div class="muted" style="font-size:13px;margin:8px 0;">for <%# Server.HtmlEncode((string)Eval("ChallengeTitle")) %></div>
                <div class="row-between">
                    <span class="muted" style="font-size:13px;">by <%# Server.HtmlEncode((string)Eval("AuthorName")) %></span>
                    <span class="muted" style="font-size:12px;"><%# ((DateTime)Eval("CreatedAt")).ToString("MMM d, yyyy") %></span>
                </div>
            </a>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

</asp:Content>
