<%@ Page Title="Sayfa Düzenle" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SayfaDuzenle.aspx.cs" Inherits="CinemaSiteCms.Admin.SayfaDuzenle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="../js/rich-editor.js"></script>
    <div class="admin-layout">
        <aside class="admin-menu">
            <a href="Default.aspx">Panel</a>
            <a href="Sayfalar.aspx" class="active">Sayfa Yönetimi</a>
            <a href="Filmler.aspx">Film Yönetimi</a>
        </aside>

        <section class="admin-card">
            <h1>Sayfa Düzenle</h1>

            <asp:Panel ID="pnlMesaj" runat="server" CssClass="message" Visible="false">
                <asp:Literal ID="ltrMesaj" runat="server" />
            </asp:Panel>

            <asp:HiddenField ID="hfId" runat="server" />
            <asp:HiddenField ID="hfResimYolu" runat="server" />

            <div class="form-row">
                <label for="<%= txtBaslik.ClientID %>">Sayfa Başlığı</label>
                <asp:TextBox ID="txtBaslik" runat="server" />
            </div>

            <div class="form-row">
                <label for="<%= txtIcerik.ClientID %>">İçerik (HTML formatında yazabilirsiniz)</label>
                <asp:TextBox ID="txtIcerik" runat="server" TextMode="MultiLine" Rows="12" CssClass="rich-editor" />
            </div>

            <div class="form-row">
                <label>Mevcut Görsel</label>
                <asp:Image ID="imgMevcut" runat="server" CssClass="content-image" />
            </div>

            <div class="form-row">
                <label for="<%= fuResim.ClientID %>">Yeni Görsel Yükle (Görseli değiştirmek istemiyorsanız boş bırakın)</label>
                <asp:FileUpload ID="fuResim" runat="server" />
            </div>

            <div style="margin-top: 2rem;">
                <asp:Button ID="btnKaydet" runat="server" Text="Değişiklikleri Kaydet" CssClass="btn" OnClick="btnKaydet_Click" />
                <a href="Sayfalar.aspx" class="btn secondary">Listeye Geri Dön</a>
            </div>
        </section>
    </div>
</asp:Content>
