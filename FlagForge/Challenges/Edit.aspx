<%@ Page Title="Edit challenge" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Inherits="FlagForge.Challenges.Edit" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width:640px;margin:0 auto;">

        <asp:Panel ID="pnlBlocked" runat="server" Visible="false" CssClass="card">
            <h2 class="mt-0">Cannot edit this challenge</h2>
            <p class="muted">You can only edit your own challenges while they are still pending review.</p>
            <a class="btn btn-ghost" href="<%= ResolveUrl("~/Challenges/MyChallenges.aspx") %>">Back to my challenges</a>
        </asp:Panel>

        <asp:Panel ID="pnlForm" runat="server">
            <h1 class="mt-0">Edit challenge</h1>
            <p class="muted">Changes go back into the review queue. Leave the flag blank to keep the current one.</p>

            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <div class="card">
                <div class="field">
                    <label>Title</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input" MaxLength="120" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" Display="Dynamic" CssClass="err" ErrorMessage="Give it a title." />
                </div>

                <div style="display:grid;grid-template-columns:1fr 1fr;gap:14px;">
                    <div class="field">
                        <label>Category</label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="input" />
                    </div>
                    <div class="field">
                        <label>Difficulty</label>
                        <asp:DropDownList ID="ddlDifficulty" runat="server" CssClass="input">
                            <asp:ListItem Value="Easy">Easy (100 pts)</asp:ListItem>
                            <asp:ListItem Value="Medium">Medium (250 pts)</asp:ListItem>
                            <asp:ListItem Value="Hard">Hard (400 pts)</asp:ListItem>
                            <asp:ListItem Value="Insane">Insane (600 pts)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="field">
                    <label>Description</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="input" TextMode="MultiLine" Rows="7" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDescription" Display="Dynamic" CssClass="err" ErrorMessage="Add a description." />
                </div>

                <div class="field">
                    <label>New flag (optional)</label>
                    <asp:TextBox ID="txtFlag" runat="server" CssClass="input mono" placeholder="Leave blank to keep current flag" MaxLength="200" />
                </div>

                <div style="display:flex;gap:10px;">
                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save changes" OnClick="btnSave_Click" />
                    <a class="btn btn-ghost" href="<%= ResolveUrl("~/Challenges/MyChallenges.aspx") %>">Cancel</a>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
