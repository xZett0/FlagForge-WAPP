<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="FlagForge.Dashboard.Dashboard" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:22px;">
        <div>
            <h1 class="mt-0 mb-0">Your dashboard</h1>
            <p class="muted mb-0">Welcome back, <%= Server.HtmlEncode(FlagForge.Helpers.AuthHelper.CurrentUsername) %>.</p>
        </div>
        <div style="display:flex;gap:10px;">
            <a class="btn btn-ghost" href="<%= ResolveUrl("~/Challenges/MyChallenges.aspx") %>">My challenges</a>
            <a class="btn btn-primary" href="<%= ResolveUrl("~/Challenges/List.aspx") %>">Find a challenge</a>
        </div>
    </div>

    <div class="grid grid-3">
        <div class="card stat">
            <div class="num accent"><asp:Literal ID="litPoints" runat="server" /></div>
            <div class="lbl">Total points</div>
        </div>
        <div class="card stat">
            <div class="num">#<asp:Literal ID="litRank" runat="server" /></div>
            <div class="lbl">Global rank<asp:Literal ID="litPlayers" runat="server" /></div>
        </div>
        <div class="card stat">
            <div class="num"><asp:Literal ID="litSolves" runat="server" /></div>
            <div class="lbl">Challenges solved</div>
        </div>
    </div>

    <asp:Panel ID="pnlBreakdown" runat="server" Visible="false" CssClass="card" style="margin-top:22px;">
        <div class="card-title">Solves by difficulty</div>
        <div style="display:flex;gap:22px;flex-wrap:wrap;align-items:center;">
            <asp:Literal ID="litBreakdown" runat="server" />
        </div>
    </asp:Panel>

    <div class="card" style="margin-top:22px;">
        <div class="card-title">Recent solves</div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <p class="muted mb-0">No solves yet. Pick a challenge and submit your first flag.</p>
        </asp:Panel>
        <asp:Repeater ID="rptRecent" runat="server">
            <HeaderTemplate>
                <table class="table">
                    <thead><tr><th>Challenge</th><th>Difficulty</th><th>Points</th><th>When</th></tr></thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Server.HtmlEncode((string)Eval("ChallengeTitle")) %>
                        <%# (bool)Eval("FirstBlood") ? "<span class='badge badge-firstblood'>First blood</span>" : "" %></td>
                    <td><span class="badge badge-<%# ((string)Eval("Difficulty")).ToLower() %>"><%# Eval("Difficulty") %></span></td>
                    <td class="mono"><%# Eval("Points") %></td>
                    <td class="muted"><%# ((DateTime)Eval("SolvedAt")).ToString("dd MMM, HH:mm") %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>

</asp:Content>
