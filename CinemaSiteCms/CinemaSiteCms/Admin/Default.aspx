<%@ Page Title="Admin Panel" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CinemaSiteCms.Admin.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-layout">
        <aside class="admin-menu">
            <a href="Default.aspx" class="active">Panel</a>
            <a href="Sayfalar.aspx">Sayfa Yönetimi</a>
            <a href="Filmler.aspx">Film Yönetimi</a>
            <asp:LinkButton ID="lnkCikis" runat="server" OnClick="lnkCikis_Click" CssClass="lnk-btn" style="color: var(--danger);">Çıkış Yap</asp:LinkButton>
        </aside>

        <section class="admin-card">
            <h1>Admin Panel</h1>
            <p>Yönetim paneline hoş geldiniz. Buradan sitenizin statik sayfalarını (Ana sayfa, Hakkımızda, İletişim) ve sinema film veritabanını kolayca yönetebilirsiniz.</p>
            <p style="margin-top: 1.5rem; font-size: 0.95rem; color: var(--text-muted);">
                <strong>Aktif Oturum:</strong> <span style="color: var(--accent); font-weight: 600;"><asp:Label ID="lblKullanici" runat="server" /></span>
            </p>
        </section>
    </div>
</asp:Content>
