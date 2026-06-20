<%@ Page Title="İletişim" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Iletisim.aspx.cs" Inherits="CinemaSiteCms.Iletisim" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .contact-wrap {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 16px;
            padding: 3rem;
            max-width: 900px;
            margin: 2rem auto;
            box-shadow: 0 10px 15px -3px rgb(0 0 0 / 0.3);
        }
        .contact-wrap h1 {
            font-size: 2.25rem;
            font-weight: 800;
            margin-bottom: 1.5rem;
            letter-spacing: -0.025em;
            border-bottom: 2px solid var(--border-color);
            padding-bottom: 0.75rem;
        }
        .contact-wrap p {
            margin-bottom: 1.25rem;
            color: var(--text-muted);
            font-size: 1.05rem;
        }
        .contact-wrap b {
            color: var(--text-color);
        }
        .contact-wrap .content-image {
            width: 100%;
            height: 380px;
            object-fit: cover;
            border-radius: 12px;
            margin-bottom: 2rem;
            border: 1px solid var(--border-color);
        }
    </style>

    <main class="contact-wrap">
        <h1><asp:Label ID="lblBaslik" runat="server" /></h1>
        <asp:Image ID="imgSayfa" runat="server" CssClass="content-image" />
        <div class="contact-body">
            <asp:Literal ID="ltrIcerik" runat="server" />
        </div>
    </main>
</asp:Content>
