<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="FlagForge.Default" %>
<%@ Import Namespace="FlagForge.Helpers" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="hero">
        <h1>Solve challenges. Find the flag.</h1>
        <p>FlagForge is a place to practice cybersecurity the way it actually works. Pick a challenge, dig for the hidden flag, submit it, and watch your rank move.</p>
        <div class="cta">
            <% if (AuthHelper.IsLoggedIn) { %>
                <a class="btn btn-primary" href="<%= ResolveUrl("~/Challenges/List.aspx") %>">Browse challenges</a>
                <a class="btn btn-ghost" href="<%= ResolveUrl("~/Dashboard/Dashboard.aspx") %>">My dashboard</a>
            <% } else { %>
                <a class="btn btn-primary" href="<%= ResolveUrl("~/Account/Register.aspx") %>">Create an account</a>
                <a class="btn btn-ghost" href="<%= ResolveUrl("~/Challenges/List.aspx") %>">Look around first</a>
            <% } %>
        </div>
        <div class="flagline">flag{welcome_to_flagforge}</div>
    </section>

    <section class="grid grid-3" style="margin-top:24px;">
        <div class="card">
            <h3>Seven categories</h3>
            <p class="muted mb-0">Web, crypto, forensics, reversing, pwn, OSINT and misc. Filter by difficulty, category or creator to find something that fits your level.</p>
        </div>
        <div class="card">
            <h3>Points and first blood</h3>
            <p class="muted mb-0">Harder challenges pay more. The first person to solve one takes a first blood bonus, so getting there early counts.</p>
        </div>
        <div class="card">
            <h3>Learn from write-ups</h3>
            <p class="muted mb-0">Once you solve something, read how others cracked it, or publish your own walkthrough with notes and an optional video.</p>
        </div>
    </section>

    <section class="card" style="margin-top:24px;">
        <div class="row-between">
            <div>
                <h3 class="mt-0 mb-0">Built something clever?</h3>
                <p class="muted mb-0">Any member can submit a challenge. An admin reviews it before it goes live.</p>
            </div>
            <a class="btn btn-ghost" href="<%= ResolveUrl("~/Challenges/List.aspx") %>">See what's live</a>
        </div>
    </section>

</asp:Content>
