<%@ Page Title="Song List" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV3.Song" %>

<asp:Content ID="ContentSong" ContentPlaceHolderID="MainContent" runat="server">

    <link rel="stylesheet" type="text/css" href='<%= ResolveUrl("~/Content/Song.css") %>' />

    <div class="pm-shell">

        <%-- ===== CABECERA: TITULO + USUARIO JUNTOS, ALINEADOS A LA IZQUIERDA ===== --%>
        <header class="pm-head">
            <div class="pm-identity">
                <span class="pm-tag">[ 01 / BDD_POLIMUSIC / N-TIER / .NET 4.8 ]</span>

                <h1 class="pm-title">SONG LIST<span class="pm-caret">_</span></h1>

                <div class="pm-userline">
                    <asp:Image ID="imgUserPhoto" runat="server" CssClass="pm-avatar"
                        AlternateText="Foto del usuario autenticado" />
                    <span class="pm-userlabel">SESION //</span>
                    <asp:Label ID="lblUserName" runat="server" CssClass="pm-username"></asp:Label>
                </div>
            </div>

            <div class="pm-head-meta" aria-hidden="true">
                <span class="pm-meta-row"><b>ARCH</b> PRESENTACION / BLL / DAL</span>
                <span class="pm-meta-row"><b>SRC</b> TBL_SONG</span>
                <span class="pm-meta-row"><b>MODE</b> READ + PLAY</span>
                <span class="pm-bars"><i></i><i></i><i></i><i></i><i></i></span>
            </div>
        </header>

        <p class="pm-intro">
            LISTADO DE CANCIONES CONSULTADO DESDE <strong>TBL_SONG</strong> A TRAVES DE LA CAPA DE
            NEGOCIO Y LA CAPA DE ACCESO A DATOS. SELECCIONA UNA PISTA Y PULSA
            <strong>PLAY</strong> PARA REPRODUCIRLA SIN SALIR DE LA PAGINA.
        </p>

        <%-- ===== BLOQUES DE DATOS ===== --%>
        <section class="pm-stats" aria-label="Resumen de la biblioteca">
            <article class="pm-stat pm-stat--blue">
                <span class="pm-stat-label">Canciones</span>
                <asp:Label ID="lblTotalSongs" runat="server" CssClass="pm-stat-value"></asp:Label>
                <span class="pm-stat-hint">REGISTROS EN TBL_SONG</span>
            </article>
            <article class="pm-stat pm-stat--sky">
                <span class="pm-stat-label">Reproducciones</span>
                <asp:Label ID="lblTotalPlays" runat="server" CssClass="pm-stat-value"></asp:Label>
                <span class="pm-stat-hint">SUMA DEL CAMPO PLAYS</span>
            </article>
            <article class="pm-stat pm-stat--ice">
                <span class="pm-stat-label">Mas escuchada</span>
                <asp:Label ID="lblTopSong" runat="server" CssClass="pm-stat-value pm-stat-value--text"></asp:Label>
                <span class="pm-stat-hint">PISTA CON MAS PLAYS</span>
            </article>
        </section>

        <%-- ===== PANEL / GRIDVIEW ===== --%>
        <section class="pm-panel" aria-labelledby="pmPanelTitle">
            <div class="pm-panel-head">
                <div class="pm-panel-heading">
                    <h2 id="pmPanelTitle">LISTADO DE CANCIONES</h2>
                    <p>GRIDVIEW ENLAZADO A <code>BLL.PoliMusicV3.Song.Read()</code></p>
                </div>

                <div class="pm-tools">
                    <label class="pm-search">
                        <span class="pm-sr-only">Filtrar canciones por nombre</span>
                        <span class="pm-search-mark" aria-hidden="true">/</span>
                        <input type="search" id="pmSearch" placeholder="FILTRAR POR NOMBRE..." autocomplete="off" />
                    </label>

                    <asp:Label ID="lblSongCount" runat="server" CssClass="pm-pill"></asp:Label>

                    <asp:Button ID="btnRefresh" runat="server" CssClass="pm-refresh"
                        Text="ACTUALIZAR" CausesValidation="false" OnClick="btnRefresh_Click" />
                </div>
            </div>

            <asp:GridView ID="gvSongs" runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="ID_SONG"
                CssClass="pm-grid"
                GridLines="None"
                UseAccessibleHeader="true"
                EmptyDataText="TODAVIA NO HAY CANCIONES REGISTRADAS EN TBL_SONG.">
                <Columns>

                    <asp:TemplateField HeaderText="NRO"
                        HeaderStyle-CssClass="pm-col-id" ItemStyle-CssClass="pm-col-id">
                        <ItemTemplate>
                            <span class="pm-track-no"><%# Convert.ToString(Eval("ID_SONG")).PadLeft(2, '0') %></span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="CANCION"
                        HeaderStyle-CssClass="pm-col-name" ItemStyle-CssClass="pm-col-name">
                        <ItemTemplate>
                            <div class="pm-track">
                                <span class="pm-track-icon" aria-hidden="true">&#9654;</span>
                                <span class="pm-track-meta">
                                    <span class="pm-track-name"><%# System.Web.HttpUtility.HtmlEncode(Convert.ToString(Eval("SONG_NAME"))) %></span>
                                    <span class="pm-track-path"><%# System.Web.HttpUtility.HtmlEncode(Convert.ToString(Eval("SONG_PATH"))) %></span>
                                </span>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="PLAYS"
                        HeaderStyle-CssClass="pm-col-plays" ItemStyle-CssClass="pm-col-plays">
                        <ItemTemplate>
                            <span class="pm-plays"><%# Eval("PLAYS") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="REPRODUCIR"
                        HeaderStyle-CssClass="pm-col-player" ItemStyle-CssClass="pm-col-player">
                        <ItemTemplate>
                            <asp:PlaceHolder ID="phAudio" runat="server"
                                Visible='<%# Convert.ToBoolean(Eval("HAS_FILE")) %>'>
                                <audio class="pm-audio" controls preload="none"
                                    src='<%# ResolveUrl(Convert.ToString(Eval("SONG_URL"))) %>'>
                                    TU NAVEGADOR NO ADMITE AUDIO HTML5.
                                </audio>
                            </asp:PlaceHolder>
                            <asp:Label ID="lblMissing" runat="server" CssClass="pm-missing"
                                Visible='<%# !Convert.ToBoolean(Eval("HAS_FILE")) %>'
                                Text="[ ARCHIVO MP3 NO DISPONIBLE ]"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

            <asp:Label ID="lblMessage" runat="server" CssClass="pm-message"></asp:Label>
        </section>

        <p class="pm-foot">
            <span>POLIMUSIC / APLICACIONES WEB AVANZADAS / EPN</span>
            <span>PRESENTACION &gt; BLL &gt; DAL &gt; BDD_POLIMUSIC</span>
        </p>

    </div>

    <script type="text/javascript">
        (function () {
            var grid = document.querySelector('.pm-grid');
            if (!grid) { return; }

            function allRows() {
                return grid.querySelectorAll('tbody tr');
            }

            /* Filtro rapido por nombre, sin postback */
            var search = document.getElementById('pmSearch');
            if (search) {
                search.addEventListener('input', function () {
                    var q = this.value.trim().toLowerCase();
                    Array.prototype.forEach.call(allRows(), function (tr) {
                        tr.style.display = (q === '' || tr.textContent.toLowerCase().indexOf(q) !== -1)
                            ? '' : 'none';
                    });
                });
            }

            /* Solo una pista suena a la vez y se resalta su fila */
            grid.addEventListener('play', function (e) {
                if (!e.target || e.target.tagName !== 'AUDIO') { return; }

                Array.prototype.forEach.call(grid.querySelectorAll('audio'), function (a) {
                    if (a !== e.target) { a.pause(); }
                });
                Array.prototype.forEach.call(allRows(), function (tr) {
                    tr.className = tr.className.replace(/\bis-playing\b/g, '').trim();
                });

                var row = e.target;
                while (row && row.tagName !== 'TR') { row = row.parentNode; }
                if (row && row.tagName === 'TR') { row.className += ' is-playing'; }
            }, true);
        })();
    </script>

</asp:Content>
