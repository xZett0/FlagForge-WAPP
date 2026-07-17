<%@ Page Title="Sign up" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="FlagForge.Account.Register" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="form-narrow">
        <div class="card">
            <h2 class="mt-0">Create your account</h2>
            <p class="muted">Takes a few seconds. You need an account to submit flags and post write-ups.</p>

            <asp:Label ID="lblMessage" runat="server" CssClass="notice notice-error" Visible="false" />

            <div class="field">
                <label for="<%= txtUsername.ClientID %>">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="input" MaxLength="50" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername"
                    Display="Dynamic" CssClass="err" ErrorMessage="Pick a username." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtUsername"
                    Display="Dynamic" CssClass="err"
                    ValidationExpression="^[A-Za-z0-9_]{3,50}$"
                    ErrorMessage="3 to 50 characters: letters, numbers or underscore." />
            </div>

            <div class="field">
                <label for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="256" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter your email." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail"
                    Display="Dynamic" CssClass="err"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="That does not look like an email." />
            </div>

            <div class="field">
                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="input" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                    Display="Dynamic" CssClass="err" ErrorMessage="Choose a password." />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword"
                    Display="Dynamic" CssClass="err"
                    ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,}$"
                    ErrorMessage="At least 8 characters with one letter and one number." />
            </div>

            <div class="field">
                <label for="<%= txtConfirm.ClientID %>">Confirm password</label>
                <asp:TextBox ID="txtConfirm" runat="server" CssClass="input" TextMode="Password" MaxLength="100" />
                <asp:CompareValidator runat="server" ControlToValidate="txtConfirm"
                    ControlToCompare="txtPassword" Display="Dynamic" CssClass="err"
                    ErrorMessage="Passwords do not match." />
            </div>

            <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-primary btn-block"
                Text="Create account" OnClick="btnRegister_Click" />

            <p class="muted" style="margin-top:16px;text-align:center;">
                Already have an account? <a href="<%= ResolveUrl("~/Account/Login.aspx") %>">Log in</a>
            </p>
        </div>
    </div>
</asp:Content>
