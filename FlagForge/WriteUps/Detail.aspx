<%@ Page Title="Write-up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Detail.aspx.cs" Inherits="FlagForge.WriteUps.Detail" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="card">
        <p class="muted mb-0">That write-up doesn't exist. <a href="<%= ResolveUrl("~/WriteUps/List.aspx") %>">Back to write-ups.</a></p>
    </asp:Panel>

    <asp:Panel ID="pnlWriteUp" runat="server" Visible="false">
        <div style="max-width:760px;margin:0 auto;">
            <div class="row-between" style="align-items:flex-start;margin-bottom:6px;">
                <h1 class="mt-0 mb-0"><asp:Literal ID="litTitle" runat="server" /></h1>
                <asp:Panel ID="pnlOwner" runat="server" Visible="false">
                    <asp:HyperLink ID="lnkEdit" runat="server" CssClass="btn btn-ghost btn-sm">Edit</asp:HyperLink>
                </asp:Panel>
            </div>

            <p class="muted" style="margin-top:0;">
                for <asp:Literal ID="litChallenge" runat="server" />
                &middot; by <asp:Literal ID="litAuthor" runat="server" />
                &middot; <asp:Literal ID="litMeta" runat="server" />
            </p>

            <asp:Panel ID="pnlVideo" runat="server" Visible="false" CssClass="card" style="padding:0;overflow:hidden;margin-bottom:18px;">
                <div style="position:relative;padding-top:56.25%;">
                    <iframe id="videoFrame" runat="server" style="position:absolute;top:0;left:0;width:100%;height:100%;border:0;"
                            allowfullscreen="allowfullscreen"></iframe>
                </div>
            </asp:Panel>

            <div class="card">
                <div style="white-space:pre-wrap;line-height:1.6;"><asp:Literal ID="litBody" runat="server" /></div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
