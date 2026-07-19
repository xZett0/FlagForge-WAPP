<%@ Page Title="My challenges" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyChallenges.aspx.cs" Inherits="FlagForge.Challenges.MyChallenges" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row-between" style="margin-bottom:20px;">
        <div>
            <h1 class="mt-0 mb-0">My challenges</h1>
            <p class="muted mb-0">Everything you have submitted, and where it stands.</p>
        </div>
        <a class="btn btn-primary" href="<%= ResolveUrl("~/Challenges/Create.aspx") %>">Submit a challenge</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" />

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">You have not submitted any challenges yet.</p>
    </asp:Panel>

    <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
        <HeaderTemplate>
            <div class="card" style="padding:0;">
            <table class="table">
                <thead><tr><th>Title</th><th>Category</th><th>Difficulty</th><th>Status</th><th></th></tr></thead>
                <tbody>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Server.HtmlEncode((string)Eval("Title")) %></td>
                <td class="muted"><%# Server.HtmlEncode((string)Eval("CategoryName")) %></td>
                <td><span class="badge badge-<%# ((string)Eval("Difficulty")).ToLower() %>"><%# Eval("Difficulty") %></span></td>
                <td><%# StatusCell((string)Eval("Status"), Eval("RejectReason") as string) %></td>
                <td style="text-align:right;white-space:nowrap;">
                    <asp:HyperLink runat="server" CssClass="btn btn-ghost btn-sm"
                        NavigateUrl='<%# ResolveUrl("~/Challenges/Edit.aspx?id=" + Eval("ChallengeId")) %>'
                        Visible='<%# (string)Eval("Status") == "Pending" %>' Text="Edit" />
                    <asp:LinkButton runat="server" CssClass="btn btn-ghost btn-sm" CommandName="del"
                        CommandArgument='<%# Eval("ChallengeId") %>' Text="Delete"
                        OnClientClick="return confirm('Delete this challenge?');" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate></tbody></table></div></FooterTemplate>
    </asp:Repeater>

</asp:Content>
