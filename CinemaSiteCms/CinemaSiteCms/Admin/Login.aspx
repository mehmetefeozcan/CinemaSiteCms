<%@ Page Title="Admin Girişi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CinemaSiteCms.Admin.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .login-wrap {
            max-width: 450px;
            margin: 6rem auto;
        }
    </style>
    <div class="login-wrap">
        <section class="admin-card">
            <h1>Yönetim Paneli Girişi</h1>

            <asp:Panel ID="pnlMesaj" runat="server" CssClass="message error" Visible="false">
                <asp:Literal ID="ltrMesaj" runat="server" />
            </asp:Panel>

            <div class="form-row">
                <label for="<%= txtKullaniciAdi.ClientID %>">Kullanıcı Adı</label>
                <asp:TextBox ID="txtKullaniciAdi" runat="server" />
            </div>

            <div class="form-row">
                <label for="<%= txtSifre.ClientID %>">Şifre</label>
                <asp:TextBox ID="txtSifre" runat="server" TextMode="Password" />
            </div>

            <asp:Button ID="btnGiris" runat="server" Text="Giriş Yap" CssClass="btn" OnClick="btnGiris_Click" style="width: 100%; margin-top: 1rem;" />
        </section>
    </div>
</asp:Content>
