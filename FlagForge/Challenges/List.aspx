<%@ Page Title="Challenges" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="FlagForge.Challenges.List" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Challenges</h1>
            <p class="muted mb-0">Find a flag, submit it, earn points.</p>
        </div>
        <a class="btn btn-primary" href="<%= ResolveUrl("~/Challenges/Create.aspx") %>">Submit a challenge</a>
    </div>

    <div class="card" style="margin-bottom:18px;">
        <div style="display:grid;grid-template-columns:2fr 1fr 1fr 1fr auto;gap:12px;align-items:end;">
            <div class="field mb-0">
                <label>Search by name</label>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="input" />
            </div>
            <div class="field mb-0">
                <label>Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="input" />
            </div>
            <div class="field mb-0">
                <label>Difficulty</label>
                <asp:DropDownList ID="ddlDifficulty" runat="server" CssClass="input">
                    <asp:ListItem Value="All">All</asp:ListItem>
                    <asp:ListItem Value="Easy">Easy</asp:ListItem>
                    <asp:ListItem Value="Medium">Medium</asp:ListItem>
                    <asp:ListItem Value="Hard">Hard</asp:ListItem>
                    <asp:ListItem Value="Insane">Insane</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="field mb-0">
                <label>Creator</label>
                <asp:TextBox ID="txtCreator" runat="server" CssClass="input" />
            </div>
            <div class="field mb-0">
                <asp:Button ID="btnFilter" runat="server" CssClass="btn btn-primary" Text="Apply" OnClick="btnFilter_Click" />
            </div>
        </div>
        <div style="display:flex;gap:12px;align-items:center;margin-top:12px;">
            <span class="muted" style="font-size:13px;">Sort by</span>
            <asp:DropDownList ID="ddlSort" runat="server" CssClass="input" style="max-width:200px;" AutoPostBack="true" OnSelectedIndexChanged="ddlSort_Changed">
                <asp:ListItem Value="newest">Newest</asp:ListItem>
                <asp:ListItem Value="points">Highest points</asp:ListItem>
                <asp:ListItem Value="solves">Most solved</asp:ListItem>
                <asp:ListItem Value="title">Name (A-Z)</asp:ListItem>
            </asp:DropDownList>
            <asp:LinkButton ID="lnkClear" runat="server" CssClass="muted" Text="Clear filters" OnClick="lnkClear_Click" style="margin-left:auto;font-size:13px;" />
        </div>
    </div>

    <div class="muted" style="font-size:13px;margin-bottom:12px;"><asp:Literal ID="litCount" runat="server" /></div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">No challenges match. Try clearing the filters, or be the first to submit one.</p>
    </asp:Panel>

    <asp:Repeater ID="rptChallenges" runat="server">
        <HeaderTemplate><div class="grid grid-2"></HeaderTemplate>
        <ItemTemplate>
            <a class="card" style="text-decoration:none;display:block;" href='<%# ResolveUrl("~/Challenges/Detail.aspx?id=" + Eval("ChallengeId")) %>'>
                <div class="row-between" style="align-items:flex-start;">
                    <h3 class="mt-0 mb-0" style="color:var(--text);"><%# Server.HtmlEncode((string)Eval("Title")) %></h3>
                    <%# (bool)Eval("SolvedByCurrentUser") ? "<span class='badge badge-easy'>Solved</span>" : "" %>
                </div>
                <div style="display:flex;gap:8px;margin:10px 0;">
                    <span class="badge badge-<%# ((string)Eval("Difficulty")).ToLower() %>"><%# Eval("Difficulty") %></span>
                    <span class="badge badge-cat"><%# Server.HtmlEncode((string)Eval("CategoryName")) %></span>
                </div>
                <div class="row-between">
                    <span class="muted" style="font-size:13px;">by <%# Server.HtmlEncode((string)Eval("CreatorName")) %></span>
                    <span class="mono" style="color:var(--primary);font-weight:700;"><%# Eval("BasePoints") %> pts</span>
                </div>
                <div class="muted" style="font-size:12px;margin-top:6px;"><%# Eval("SolveCount") %> solve(s)</div>
            </a>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

</asp:Content>
