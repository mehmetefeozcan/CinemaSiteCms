<%@ Page Title="Film Düzenle" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FilmDuzenle.aspx.cs" Inherits="CinemaSiteCms.Admin.FilmDuzenle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="../js/rich-editor.js"></script>
    <div class="admin-layout">
        <aside class="admin-menu">
            <a href="Default.aspx">Panel</a>
            <a href="Sayfalar.aspx">Sayfa Yönetimi</a>
            <a href="Filmler.aspx" class="active">Film Yönetimi</a>
        </aside>

        <section class="admin-card">
            <h1><asp:Label ID="lblSayfaBaslik" runat="server" /></h1>

            <asp:Panel ID="pnlMesaj" runat="server" CssClass="message" Visible="false">
                <asp:Literal ID="ltrMesaj" runat="server" />
            </asp:Panel>

            <asp:HiddenField ID="hfId" runat="server" />
            <asp:HiddenField ID="hfResimYolu" runat="server" />

            <div class="form-row">
                <label for="<%= txtBaslik.ClientID %>">Film Adı</label>
                <asp:TextBox ID="txtBaslik" runat="server" />
            </div>

            <div class="form-row">
                <label for="<%= txtTur.ClientID %>">Tür (Örn: Bilim Kurgu / Macera)</label>
                <asp:TextBox ID="txtTur" runat="server" />
            </div>

            <div class="form-row">
                <label for="<%= txtSure.ClientID %>">Süre (Örn: 120 dk)</label>
                <asp:TextBox ID="txtSure" runat="server" />
            </div>

            <div class="form-row">
                <label for="<%= txtTarih.ClientID %>">Yayın / Vizyon Tarihi (GG.AA.YYYY formatında)</label>
                <asp:TextBox ID="txtTarih" runat="server" />
            </div>

            <div class="form-row">
                <label for="<%= txtOzet.ClientID %>">Kısa Özet / Logline</label>
                <asp:TextBox ID="txtOzet" runat="server" TextMode="MultiLine" Rows="3" />
            </div>

            <div class="form-row">
                <label for="<%= txtIcerik.ClientID %>">Film Detaylı Açıklaması (HTML formatında yazabilirsiniz)</label>
                <asp:TextBox ID="txtIcerik" runat="server" TextMode="MultiLine" Rows="8" CssClass="rich-editor" />
            </div>

            <div class="form-row" style="flex-direction: row; align-items: center; gap: 10px;">
                <asp:CheckBox ID="chkAktif" runat="server" />
                <label for="<%= chkAktif.ClientID %>" style="margin-bottom: 0; cursor: pointer;">Film Vizyonda Aktif Olarak Gösterilsin</label>
            </div>

            <div class="form-row">
                <label>Mevcut Afiş / Görsel</label>
                <asp:Image ID="imgMevcut" runat="server" CssClass="content-image" />
            </div>

            <div class="form-row">
                <label for="<%= fuResim.ClientID %>">Yeni Afiş / Görsel Yükle</label>
                <asp:FileUpload ID="fuResim" runat="server" />
            </div>

            <div style="margin-top: 2rem;">
                <asp:Button ID="btnKaydet" runat="server" Text="Filmi Kaydet" CssClass="btn" OnClick="btnKaydet_Click" />
                <a href="Filmler.aspx" class="btn secondary">Listeye Geri Dön</a>
            </div>
        </section>
    </div>
</asp:Content>
