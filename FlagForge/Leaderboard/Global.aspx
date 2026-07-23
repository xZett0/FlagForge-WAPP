<%@ Page Title="Leaderboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Global.aspx.cs" Inherits="FlagForge.Leaderboard.Global" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Leaderboard</h1>
            <p class="muted mb-0">Ranked by points. Reach a score first to break ties.</p>
        </div>
        <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Leaderboard/Category.aspx") %>">By category</a>
    </div>

    <div class="card" style="margin-bottom:18px;">
        <div style="display:flex;gap:12px;align-items:center;">
            <span class="muted" style="font-size:13px;">Show</span>
            <asp:DropDownList ID="ddlRange" runat="server" CssClass="input" style="max-width:200px;" AutoPostBack="true" OnSelectedIndexChanged="ddlRange_Changed">
                <asp:ListItem Value="all">All time</asp:ListItem>
                <asp:ListItem Value="month">This month</asp:ListItem>
            </asp:DropDownList>
            <span class="muted" style="font-size:13px;margin-left:auto;"><asp:Literal ID="litCount" runat="server" /></span>
        </div>
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">No solves recorded yet. Be the first on the board.</p>
    </asp:Panel>

    <asp:Panel ID="pnlBoard" runat="server">
        <div class="card">
            <table class="table">
                <thead>
                    <tr><th>#</th><th>Player</th><th>Solves</th><th style="text-align:right;">Points</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptBoard" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class='<%# RankClass(Eval("Rank")) %>'><%# Eval("Rank") %></td>
                                <td><b><%# Server.HtmlEncode((string)Eval("Username")) %></b></td>
                                <td class="muted"><%# Eval("SolveCount") %></td>
                                <td style="text-align:right;"><span class="mono" style="color:var(--primary);font-weight:700;"><%# Eval("TotalPoints") %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </asp:Panel>

</asp:Content>
