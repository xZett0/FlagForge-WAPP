<%@ Page Title="Submit a challenge" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Create.aspx.cs" Inherits="FlagForge.Challenges.Create" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width:640px;margin:0 auto;">
        <h1 class="mt-0">Submit a challenge</h1>
        <p class="muted">An admin reviews every submission before it goes live. Set a difficulty and it will be worth points automatically.</p>

        <asp:Label ID="lblMessage" runat="server" Visible="false" />
        <asp:ValidationSummary runat="server" CssClass="notice notice-error"
            HeaderText="Please fix the following:" DisplayMode="BulletList" />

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
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDescription" Display="Dynamic" CssClass="err" ErrorMessage="Add a description or the task text." />
            </div>

            <div class="field">
                <label>Flag</label>
                <asp:TextBox ID="txtFlag" runat="server" CssClass="input mono" placeholder="flag{...}" MaxLength="200" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFlag" Display="Dynamic" CssClass="err" ErrorMessage="Set the correct flag." />
                <p class="muted" style="font-size:12px;margin-top:6px;">The flag is stored hashed. Players never see it.</p>
            </div>

            <div class="field">
                <label>Attachment (optional)</label>
                <asp:FileUpload ID="fileUpload" runat="server" CssClass="input" />
                <p class="muted" style="font-size:12px;margin-top:6px;">Optional file for the challenge (a zip, image, capture, etc).</p>
            </div>

            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary btn-block" Text="Submit for review" OnClick="btnSubmit_Click" />
        </div>
    </div>
</asp:Content>
