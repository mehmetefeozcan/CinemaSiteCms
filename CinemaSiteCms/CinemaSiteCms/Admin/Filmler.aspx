<%@ Page Title="Film Yönetimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Filmler.aspx.cs" Inherits="CinemaSiteCms.Admin.Filmler" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-layout">
        <aside class="admin-menu">
            <a href="Default.aspx">Panel</a>
            <a href="Sayfalar.aspx">Sayfa Yönetimi</a>
            <a href="Filmler.aspx" class="active">Film Yönetimi</a>
        </aside>

        <section class="admin-card">
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem;">
                <h1>Film Yönetimi</h1>
                <a href="FilmDuzenle.aspx" class="btn">Yeni Film Ekle</a>
            </div>

            <p style="color: var(--text-muted); font-size: 0.95rem; margin-bottom: 1.5rem;">Sinema salonlarınızda gösterilen filmleri ekleyebilir, düzenleyebilir veya silebilirsiniz.</p>

            <asp:Repeater ID="rptFilmler" runat="server" OnItemCommand="rptFilmler_ItemCommand">
                <HeaderTemplate>
                    <table class="grid-table">
                        <thead>
                            <tr>
                                <th>Görsel</th>
                                <th>Film Adı</th>
                                <th>Tür</th>
                                <th>Süre</th>
                                <th>Yayın Tarihi</th>
                                <th style="width: 80px; text-align: center;">Aktif</th>
                                <th style="width: 200px; text-align: center;">İşlem</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td style="width: 80px;">
                            <img src='<%# ResolveUrl("~/" + (string.IsNullOrEmpty(Eval("ResimYolu") as string) ? "images/no-image.jpg" : Eval("ResimYolu"))) %>' alt='<%# Eval("Baslik") %>' style="width: 50px; height: 50px; object-fit: cover; border-radius: 6px; border: 1px solid var(--border-color);" />
                        </td>
                        <td style="font-weight: 600;"><%# Eval("Baslik") %></td>
                        <td><%# Eval("Tur") %></td>
                        <td><%# Eval("Sure") %></td>
                        <td><%# Eval("Tarih", "{0:dd.MM.yyyy}") %></td>
                        <td style="text-align: center;">
                            <span style='color: <%# (bool)Eval("Aktif") ? "var(--success)" : "var(--danger)" %>; font-weight: 600;'>
                                <%# (bool)Eval("Aktif") ? "Evet" : "Hayır" %>
                            </span>
                        </td>
                        <td style="text-align: center;">
                            <a class="btn secondary" href='FilmDuzenle.aspx?id=<%# Eval("Id") %>' style="margin-right: 5px;">Düzenle</a>
                            <asp:LinkButton ID="lnkSil" runat="server" CssClass="btn secondary" style="color: var(--danger); border-color: rgba(239, 68, 68, 0.2);"
                                CommandName="Sil" CommandArgument='<%# Eval("Id") %>'
                                OnClientClick="return confirm('Bu filmi silmek istediğinize emin misiniz?');">Sil</asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </section>
    </div>
</asp:Content>
