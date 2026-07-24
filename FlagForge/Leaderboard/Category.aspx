<%@ Page Title="Leaderboard by category" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Category.aspx.cs" Inherits="FlagForge.Leaderboard.Category" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">Leaderboard by category</h1>
            <p class="muted mb-0">Top solvers in each category.</p>
        </div>
        <a class="btn btn-ghost btn-sm" href="<%= ResolveUrl("~/Leaderboard/Global.aspx") %>">Global board</a>
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">No solves recorded yet, so there's nothing to rank by category.</p>
    </asp:Panel>

    <asp:Repeater ID="rptCategories" runat="server">
        <ItemTemplate>
            <div class="card" style="margin-bottom:16px;">
                <h3 class="mt-0"><%# Server.HtmlEncode((string)Eval("CategoryName")) %></h3>
                <table class="table">
                    <thead>
                        <tr><th>#</th><th>Player</th><th>Solves</th><th style="text-align:right;">Points</th></tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptRows" runat="server" DataSource='<%# Eval("Rows") %>'>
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
        </ItemTemplate>
    </asp:Repeater>

</asp:Content>
