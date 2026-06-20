<%@ Page Title="Film Detayı" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FilmDetay.aspx.cs" Inherits="CinemaSiteCms.FilmDetay" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .detail-wrap {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 16px;
            padding: 3rem;
            max-width: 900px;
            margin: 2rem auto;
            box-shadow: 0 10px 15px -3px rgb(0 0 0 / 0.3);
        }
        .detail-header {
            border-bottom: 1px solid var(--border-color);
            padding-bottom: 1.5rem;
            margin-bottom: 2rem;
        }
        .detail-header h1 {
            font-size: 2.5rem;
            font-weight: 800;
            margin-bottom: 0.5rem;
            letter-spacing: -0.025em;
        }
        .detail-meta {
            display: flex;
            gap: 1.5rem;
            color: var(--text-muted);
            font-size: 0.9rem;
            font-weight: 500;
        }
        .detail-meta b {
            color: var(--text-color);
        }
        .detail-image {
            width: 100%;
            height: 450px;
            object-fit: cover;
            border-radius: 12px;
            border: 1px solid var(--border-color);
        }
        .detail-content {
            display: grid;
            grid-template-columns: 1fr 300px;
            gap: 2.5rem;
            align-items: start;
        }
        .detail-body {
            font-size: 1.1rem;
            color: var(--text-muted);
            line-height: 1.7;
        }
        .detail-body p {
            margin-bottom: 1.5rem;
        }
        .back-nav {
            margin-top: 3rem;
        }
        @media (max-width: 768px) {
            .detail-content {
                grid-template-columns: 1fr;
            }
            .detail-image {
                height: 400px;
                max-width: 280px;
                margin: 0 auto;
                display: block;
            }
        }
    </style>

    <main class="detail-wrap">
        <div class="detail-header">
            <h1><asp:Label ID="lblBaslik" runat="server" /></h1>
            <div class="detail-meta">
                <span>Tür: <b><asp:Label ID="lblTur" runat="server" /></b></span>
                <span>Süre: <b><asp:Label ID="lblSure" runat="server" /></b></span>
                <span>Yayınlanma: <b><asp:Label ID="lblTarih" runat="server" /></b></span>
            </div>
        </div>

        <div class="detail-content">
            <div class="detail-body">
                <asp:Literal ID="ltrIcerik" runat="server" />
            </div>
            <div>
                <asp:Image ID="imgFilm" runat="server" CssClass="detail-image" />
            </div>
        </div>

        <div class="back-nav">
            <a href="Filmler.aspx" class="btn secondary">&larr; Tüm Filmlere Dön</a>
        </div>
    </main>
</asp:Content>
