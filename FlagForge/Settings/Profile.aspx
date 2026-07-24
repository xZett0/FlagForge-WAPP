<%@ Page Title="Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="FlagForge.Settings.Profile" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width:720px;margin:0 auto;">
        <h1 class="mt-0">Settings</h1>

        <asp:Label ID="lblMessage" runat="server" Visible="false" />

        <div class="card" style="margin-bottom:18px;">
            <h3 class="mt-0">Profile</h3>
            <div class="field">
                <label>Display name</label>
                <asp:TextBox ID="txtDisplayName" runat="server" CssClass="input" MaxLength="80" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDisplayName" ValidationGroup="profile"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter a display name." />
            </div>
            <div class="field">
                <label>Bio</label>
                <asp:TextBox ID="txtBio" runat="server" CssClass="input" TextMode="MultiLine" Rows="4" MaxLength="500" />
                <p class="muted" style="font-size:12px;margin-top:6px;">A short line about you. Optional.</p>
            </div>
            <div class="field">
                <label>Theme</label>
                <asp:DropDownList ID="ddlTheme" runat="server" CssClass="input" style="max-width:220px;">
                    <asp:ListItem Value="dark">Dark</asp:ListItem>
                    <asp:ListItem Value="light">Light</asp:ListItem>
                    <asp:ListItem Value="terminal">Terminal</asp:ListItem>
                </asp:DropDownList>
                <p class="muted" style="font-size:12px;margin-top:6px;">Saved to your account and applied right away.</p>
            </div>
            <asp:Button ID="btnSaveProfile" runat="server" CssClass="btn btn-primary" Text="Save profile"
                ValidationGroup="profile" OnClick="btnSaveProfile_Click" />
        </div>

        <div class="card">
            <h3 class="mt-0">Change password</h3>
            <div class="field">
                <label>Current password</label>
                <asp:TextBox ID="txtCurrent" runat="server" CssClass="input" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCurrent" ValidationGroup="pwd"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter your current password." />
            </div>
            <div class="field">
                <label>New password</label>
                <asp:TextBox ID="txtNew" runat="server" CssClass="input" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew" ValidationGroup="pwd"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter a new password." />
                <p class="muted" style="font-size:12px;margin-top:6px;">At least 8 characters, with a letter and a number.</p>
            </div>
            <div class="field">
                <label>Confirm new password</label>
                <asp:TextBox ID="txtConfirm" runat="server" CssClass="input" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ValidationGroup="pwd"
                    Display="Dynamic" CssClass="err" ErrorMessage="Confirm the new password." />
                <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtNew"
                    Operator="Equal" Type="String" ValidationGroup="pwd" Display="Dynamic" CssClass="err"
                    ErrorMessage="The passwords don't match." />
            </div>
            <asp:Button ID="btnChangePassword" runat="server" CssClass="btn btn-primary" Text="Change password"
                ValidationGroup="pwd" OnClick="btnChangePassword_Click" />
        </div>
    </div>
</asp:Content>
