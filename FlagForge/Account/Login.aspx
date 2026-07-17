<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="FlagForge.Account.Login" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="form-narrow">
        <div class="card">
            <h2 class="mt-0">Welcome back</h2>
            <p class="muted">Log in to submit flags and track your progress.</p>

            <asp:Label ID="lblOk" runat="server" CssClass="notice notice-ok" Visible="false" />
            <asp:Label ID="lblMessage" runat="server" CssClass="notice notice-error" Visible="false" />

            <div class="field">
                <label for="<%= txtUsername.ClientID %>">Username or email</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="input" MaxLength="256" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter your username or email." />
            </div>

            <div class="field">
                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="input" TextMode="Password" MaxLength="100" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                    Display="Dynamic" CssClass="err" ErrorMessage="Enter your password." />
            </div>

            <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary btn-block"
                Text="Log in" OnClick="btnLogin_Click" />

            <p class="muted" style="margin-top:16px;text-align:center;">
                New here? <a href="<%= ResolveUrl("~/Account/Register.aspx") %>">Create an account</a>
            </p>
        </div>
    </div>
</asp:Content>
