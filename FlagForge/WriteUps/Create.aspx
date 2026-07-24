<%@ Page Title="Write a write-up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="Create.aspx.cs" Inherits="FlagForge.WriteUps.Create" %>
<%-- ValidateRequest is off ON PURPOSE: a CTF write-up (esp. Web Exploitation) must be
     able to contain <script>, payloads, etc. AS TEXT. This is safe here because every
     render path HTML-encodes the stored value (List cards, Detail body/title) and the
     video is an embed URL we build ourselves — user input is never emitted as raw HTML. --%>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width:640px;margin:0 auto;">
        <h1 class="mt-0">Write a write-up</h1>
        <p class="muted">Share how you solved a challenge. You can only write up challenges you've solved.</p>

        <asp:Label ID="lblMessage" runat="server" Visible="false" />

        <asp:Panel ID="pnlNoSolved" runat="server" Visible="false" CssClass="notice notice-error">
            You haven't solved any challenges yet, so there's nothing to write up.
            <a href="<%= ResolveUrl("~/Challenges/List.aspx") %>">Go solve one first.</a>
        </asp:Panel>

        <asp:Panel ID="pnlForm" runat="server">
            <asp:ValidationSummary runat="server" CssClass="notice notice-error"
                HeaderText="Please fix the following:" DisplayMode="BulletList" />

            <div class="card">
                <div class="field">
                    <label>Challenge</label>
                    <asp:DropDownList ID="ddlChallenge" runat="server" CssClass="input" />
                    <p class="muted" style="font-size:12px;margin-top:6px;">Only challenges you've solved are listed.</p>
                </div>

                <div class="field">
                    <label>Title</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input" MaxLength="160" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" Display="Dynamic" CssClass="err" ErrorMessage="Give your write-up a title." />
                </div>

                <div class="field">
                    <label>Write-up</label>
                    <asp:TextBox ID="txtBody" runat="server" CssClass="input" TextMode="MultiLine" Rows="12" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtBody" Display="Dynamic" CssClass="err" ErrorMessage="Write the walkthrough." />
                    <p class="muted" style="font-size:12px;margin-top:6px;">Plain text only. Line breaks are kept; HTML is not rendered.</p>
                </div>

                <div class="field">
                    <label>Video (optional)</label>
                    <asp:TextBox ID="txtVideo" runat="server" CssClass="input" placeholder="https://www.youtube.com/watch?v=..." MaxLength="300" />
                    <p class="muted" style="font-size:12px;margin-top:6px;">YouTube links only.</p>
                </div>

                <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary btn-block" Text="Publish write-up" OnClick="btnSubmit_Click" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>
