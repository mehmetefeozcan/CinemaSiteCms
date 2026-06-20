<%@ Page Title="Sayfa Yönetimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Sayfalar.aspx.cs" Inherits="CinemaSiteCms.Admin.Sayfalar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-layout">
        <aside class="admin-menu">
            <a href="Default.aspx">Panel</a>
            <a href="Sayfalar.aspx" class="active">Sayfa Yönetimi</a>
            <a href="Filmler.aspx">Film Yönetimi</a>
        </aside>

        <section class="admin-card">
            <h1>Sayfa Yönetimi</h1>
            <p style="color: var(--text-muted); font-size: 0.95rem;">Sitenizdeki statik sayfa içeriklerini düzenlemek için aşağıdaki tablodan sayfa seçebilirsiniz.</p>
            
            <asp:Repeater ID="rptSayfalar" runat="server">
                <HeaderTemplate>
                    <table class="grid-table">
                        <thead>
                            <tr>
                                <th style="width: 80px;">Id</th>
                                <th>Sayfa Başlığı</th>
                                <th style="width: 120px; text-align: center;">İşlem</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("Id") %></td>
                        <td><%# Eval("Baslik") %></td>
                        <td style="text-align: center;">
                            <a class="btn secondary" href='SayfaDuzenle.aspx?id=<%# Eval("Id") %>'>Düzenle</a>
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
