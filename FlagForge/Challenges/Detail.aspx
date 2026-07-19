<%@ Page Title="Challenge" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Detail.aspx.cs" Inherits="FlagForge.Challenges.Detail" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="card">
        <h2 class="mt-0">Challenge not found</h2>
        <p class="muted">It may have been removed, or it is still waiting for approval.</p>
        <a class="btn btn-ghost" href="<%= ResolveUrl("~/Challenges/List.aspx") %>">Back to challenges</a>
    </asp:Panel>

    <asp:Panel ID="pnlChallenge" runat="server">
        <a class="muted" style="font-size:13px;" href="<%= ResolveUrl("~/Challenges/List.aspx") %>">&larr; All challenges</a>

        <div class="card" style="margin-top:12px;">
            <div class="row-between" style="align-items:flex-start;">
                <h1 class="mt-0 mb-0"><asp:Literal ID="litTitle" runat="server" /></h1>
                <span class="mono" style="color:var(--primary);font-weight:700;font-size:18px;"><asp:Literal ID="litPoints" runat="server" /> pts</span>
            </div>
            <div style="display:flex;gap:8px;margin:12px 0;">
                <asp:Literal ID="litBadges" runat="server" />
            </div>
            <p class="muted mb-0" style="font-size:13px;">Created by <asp:Literal ID="litCreator" runat="server" /> &middot; <asp:Literal ID="litSolves" runat="server" /> solve(s)</p>
        </div>

        <div class="card">
            <div class="card-title">Description</div>
            <div style="white-space:pre-wrap;"><asp:Literal ID="litDescription" runat="server" /></div>
            <asp:Panel ID="pnlFile" runat="server" Visible="false" style="margin-top:16px;">
                <a class="btn btn-ghost btn-sm" id="lnkFile" runat="server"><i></i>Download attachment</a>
            </asp:Panel>
        </div>

        <div class="card">
            <div class="card-title">Submit flag</div>

            <asp:Label ID="lblResult" runat="server" Visible="false" />

            <asp:Panel ID="pnlSolved" runat="server" Visible="false" CssClass="notice notice-ok">
                You already solved this one. Nice work.
            </asp:Panel>

            <asp:Panel ID="pnlOwner" runat="server" Visible="false">
                <p class="muted mb-0">This is your challenge, so you can't submit a flag for it.</p>
            </asp:Panel>

            <asp:Panel ID="pnlSubmit" runat="server">
                <div style="display:flex;gap:10px;align-items:flex-start;">
                    <asp:TextBox ID="txtFlag" runat="server" CssClass="input mono" placeholder="flag{...}" style="flex:1;" />
                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Submit" OnClick="btnSubmit_Click" />
                </div>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFlag"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter a flag to submit." />
                <p class="muted" style="font-size:12px;margin-top:8px;">Flags are checked on the server. Wrong tries are logged but do not cost points.</p>
                <asp:Literal ID="litAttempts" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlLoginPrompt" runat="server" Visible="false">
                <p class="muted mb-0">Please <a href="<%= ResolveUrl("~/Account/Login.aspx") %>">log in</a> to submit a flag.</p>
            </asp:Panel>
        </div>
    </asp:Panel>

</asp:Content>
