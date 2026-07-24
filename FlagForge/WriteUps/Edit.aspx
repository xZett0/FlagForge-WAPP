<%@ Page Title="Edit write-up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="Edit.aspx.cs" Inherits="FlagForge.WriteUps.Edit" %>
<%-- ValidateRequest off for the same reason as Create.aspx: write-up text may legitimately
     contain <script>/tags. Safe because every render path HTML-encodes the value. --%>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width:640px;margin:0 auto;">
        <h1 class="mt-0">Edit write-up</h1>

        <asp:Label ID="lblMessage" runat="server" Visible="false" />

        <asp:Panel ID="pnlDenied" runat="server" Visible="false" CssClass="notice notice-error">
            That write-up doesn't exist, or it isn't yours to edit.
            <a href="<%= ResolveUrl("~/WriteUps/List.aspx") %>">Back to write-ups.</a>
        </asp:Panel>

        <asp:Panel ID="pnlForm" runat="server" Visible="false">
            <asp:ValidationSummary runat="server" CssClass="notice notice-error"
                HeaderText="Please fix the following:" DisplayMode="BulletList" />

            <div class="card">
                <div class="field">
                    <label>Challenge</label>
                    <p class="mb-0"><asp:Literal ID="litChallenge" runat="server" /></p>
                    <p class="muted" style="font-size:12px;margin-top:6px;">The linked challenge can't be changed.</p>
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
                    <p class="muted" style="font-size:12px;margin-top:6px;">YouTube links only. Leave blank to remove.</p>
                </div>

                <div class="row-between" style="gap:12px;">
                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save changes" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-ghost" Text="Delete" CausesValidation="false"
                        OnClick="btnDelete_Click" OnClientClick="return confirm('Delete this write-up? This cannot be undone.');" />
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
