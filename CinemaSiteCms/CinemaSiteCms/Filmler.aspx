<%@ Page Title="Filmler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Filmler.aspx.cs" Inherits="CinemaSiteCms.Filmler" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .page-header {
            margin-bottom: 2.5rem;
            border-bottom: 1px solid var(--border-color);
            padding-bottom: 1rem;
        }
        .page-header h1 {
            font-size: 2.25rem;
            font-weight: 800;
            letter-spacing: -0.025em;
        }
        .movie-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
            gap: 2rem;
        }
        .movie-card {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 14px;
            overflow: hidden;
            display: flex;
            flex-direction: column;
            transition: transform 0.2s ease, box-shadow 0.2s ease;
        }
        .movie-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 20px -5px rgb(0 0 0 / 0.5);
            border-color: var(--accent);
        }
        .movie-poster-wrap {
            position: relative;
            height: 220px;
            overflow: hidden;
        }
        .movie-poster {
            width: 100%;
            height: 100%;
            object-fit: cover;
            transition: transform 0.3s ease;
        }
        .movie-card:hover .movie-poster {
            transform: scale(1.05);
        }
        .movie-badges {
            position: absolute;
            bottom: 10px;
            left: 10px;
            display: flex;
            gap: 5px;
        }
        .badge {
            background-color: rgba(15, 23, 42, 0.85);
            backdrop-filter: blur(4px);
            border: 1px solid var(--border-color);
            color: var(--text-color);
            padding: 3px 8px;
            border-radius: 6px;
            font-size: 0.75rem;
            font-weight: 600;
        }
        .movie-details {
            padding: 1.5rem;
            display: flex;
            flex-direction: column;
            flex-grow: 1;
        }
        .movie-title {
            font-size: 1.25rem;
            font-weight: 700;
            margin-bottom: 0.5rem;
            text-decoration: none;
            color: var(--text-color);
        }
        .movie-desc {
            color: var(--text-muted);
            font-size: 0.9rem;
            margin-bottom: 1.5rem;
            flex-grow: 1;
            display: -webkit-box;
            -webkit-line-clamp: 3;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }
        .movie-footer {
            border-top: 1px solid var(--border-color);
            padding-top: 1rem;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .movie-meta {
            font-size: 0.8rem;
            color: var(--text-muted);
        }
    </style>

    <main>
        <div class="page-header">
            <h1>Vizyondaki Tüm Filmler</h1>
        </div>

        <div class="movie-grid">
            <asp:Repeater ID="rptFilmler" runat="server">
                <ItemTemplate>
                    <article class="movie-card">
                        <div class="movie-poster-wrap">
                            <img src='<%# ResolveUrl("~/" + (string.IsNullOrEmpty(Eval("ResimYolu") as string) ? "images/no-image.jpg" : Eval("ResimYolu"))) %>' alt='<%# Eval("Baslik") %>' class="movie-poster" />
                            <div class="movie-badges">
                                <span class="badge"><%# Eval("Tur") %></span>
                                <span class="badge"><%# Eval("Sure") %></span>
                            </div>
                        </div>
                        <div class="movie-details">
                            <a href='FilmDetay.aspx?id=<%# Eval("Id") %>' class="movie-title"><%# Eval("Baslik") %></a>
                            <p class="movie-desc"><%# Eval("Ozet") %></p>
                            <div class="movie-footer">
                                <div class="movie-meta">
                                    <span>Yayınlanma: <%# Eval("Tarih", "{0:dd.MM.yyyy}") %></span>
                                </div>
                                <a href='FilmDetay.aspx?id=<%# Eval("Id") %>' class="btn secondary">Detay &rarr;</a>
                            </div>
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </main>
</asp:Content>
