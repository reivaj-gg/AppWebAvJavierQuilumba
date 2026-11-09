using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV3
{
    /// <summary>
    /// Pantalla "Song List" del laboratorio N-Tier.
    ///
    /// Responsabilidades de esta capa de Presentacion:
    ///   1. Mostrar el usuario autenticado (objeto User guardado en Session por Login.aspx).
    ///   2. Pedir el listado de canciones a la capa de negocio (BLL.PoliMusicV3.Song),
    ///      que a su vez llama a la capa de acceso a datos.
    ///   3. Enlazar el DataTable a un GridView con reproductores HTML5 audio.
    ///
    /// Esta pagina NUNCA referencia el proyecto de acceso a datos: la unica
    /// dependencia de negocio es BLL.PoliMusicV3, tal como exige la arquitectura
    /// N-Tier del laboratorio.
    /// </summary>
    public partial class Song : Page
    {
        private readonly string strConnString =
            ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAuthenticatedUser();
                BindSongList();
            }
        }

        /// <summary>
        /// Recarga el listado desde la base de datos (postback del boton "Actualizar").
        /// </summary>
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindSongList();
        }

        /// <summary>
        /// Muestra el nombre y la foto del usuario guardado en Session por Login.aspx.
        /// Si no existe la sesion, se usa el nombre de Forms Authentication.
        /// </summary>
        private void LoadAuthenticatedUser()
        {
            EntityLayer.PoliMusicV3.User user =
                Session[EntityLayer.PoliMusicV3.Util.Constants.USER] as EntityLayer.PoliMusicV3.User;

            string userName = string.Empty;

            if (user != null && !string.IsNullOrWhiteSpace(user.UserName))
            {
                userName = user.UserName.Trim();
            }
            else if (Page.User != null && Page.User.Identity != null)
            {
                userName = Page.User.Identity.Name;
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = "Invitado";
            }

            lblUserName.Text = Server.HtmlEncode(userName);
            lblUserName.ToolTip = userName;

            // La foto puede venir como "~/userImages/archivo.png" o solo como nombre
            // de archivo; se normaliza y se comprueba que exista fisicamente.
            string photo = (user != null && !string.IsNullOrWhiteSpace(user.Photo))
                ? user.Photo.Trim().Replace("\\", "/")
                : "~/UserImages/default.jpg";

            if (!photo.StartsWith("~/"))
            {
                photo = "~/UserImages/" + Path.GetFileName(photo);
            }

            if (!PhotoExists(photo))
            {
                photo = "~/UserImages/default.jpg";
            }

            imgUserPhoto.ImageUrl = ResolveUrl(photo);
            imgUserPhoto.AlternateText = userName;
        }

        /// <summary>
        /// Evita mostrar una imagen rota cuando la ruta guardada en TBL_USER
        /// no corresponde a un archivo real del proyecto.
        /// </summary>
        private bool PhotoExists(string virtualPath)
        {
            try
            {
                return File.Exists(Server.MapPath(virtualPath));
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Llamada a la capa de negocio: Presentacion -> BLL -> DAL -> BDD_PoliMusic.
        /// Tambien calcula las metricas del resumen y prepara las rutas de audio.
        /// </summary>
        private void BindSongList()
        {
            try
            {
                DataTable dtSongs = new BLL.PoliMusicV3.Song(strConnString).Read();

                PreparePlayerColumns(dtSongs);

                gvSongs.DataSource = dtSongs;
                gvSongs.DataBind();

                lblSongCount.Text = (dtSongs.Rows.Count == 1)
                    ? "1 cancion"
                    : dtSongs.Rows.Count + " canciones";
                lblMessage.Text = string.Empty;

                ComputeStats(dtSongs);
            }
            catch (Exception ex)
            {
                gvSongs.DataSource = null;
                gvSongs.DataBind();
                lblSongCount.Text = "0 canciones";
                lblTotalSongs.Text = "0";
                lblTotalPlays.Text = "0";
                lblTopSong.Text = "—";
                lblMessage.Text = "No se pudo cargar el listado de canciones: "
                    + Server.HtmlEncode(ex.Message);
            }
        }

        /// <summary>
        /// Agrega dos columnas calculadas al DataTable devuelto por la BLL:
        ///   SONG_URL  -> ruta virtual resoluble con ResolveUrl (para la etiqueta audio)
        ///   HAS_FILE  -> indica si el MP3 existe realmente en el servidor
        ///
        /// SONG_PATH puede venir como "~/songFiles/x.mp3", como "../songFiles/x.mp3"
        /// (valor de Web.config) o solo como nombre de archivo. En todos los casos
        /// se reconstruye la ruta dentro de ~/SongFiles/. Si el archivo no existe,
        /// la fila muestra un aviso en lugar de un reproductor roto.
        /// </summary>
        private void PreparePlayerColumns(DataTable dtSongs)
        {
            if (!dtSongs.Columns.Contains("SONG_URL"))
            {
                dtSongs.Columns.Add("SONG_URL", typeof(string));
            }
            if (!dtSongs.Columns.Contains("HAS_FILE"))
            {
                dtSongs.Columns.Add("HAS_FILE", typeof(bool));
            }

            foreach (DataRow row in dtSongs.Rows)
            {
                string rawPath = Convert.ToString(row["SONG_PATH"]).Trim().Replace("\\", "/");
                string virtualPath = rawPath.StartsWith("~/")
                    ? rawPath
                    : "~/SongFiles/" + Path.GetFileName(rawPath);

                bool exists = false;
                try
                {
                    exists = File.Exists(Server.MapPath(virtualPath));
                }
                catch
                {
                    exists = false;
                }

                row["SONG_URL"] = virtualPath;
                row["HAS_FILE"] = exists;
            }

            dtSongs.AcceptChanges();
        }

        /// <summary>
        /// Calcula total de canciones, total de reproducciones y la pista mas
        /// escuchada a partir del DataTable devuelto por la capa de negocio.
        /// </summary>
        private void ComputeStats(DataTable dtSongs)
        {
            int totalSongs = dtSongs.Rows.Count;
            int totalPlays = 0;
            string topSong = "—";
            int topPlays = -1;

            foreach (DataRow row in dtSongs.Rows)
            {
                int plays = Convert.ToInt32(row["PLAYS"]);
                totalPlays += plays;

                if (plays > topPlays)
                {
                    topPlays = plays;
                    topSong = Convert.ToString(row["SONG_NAME"]);
                }
            }

            lblTotalSongs.Text = totalSongs.ToString(CultureInfo.InvariantCulture);
            lblTotalPlays.Text = totalPlays.ToString("N0", CultureInfo.GetCultureInfo("es-EC"));
            lblTopSong.Text = string.IsNullOrWhiteSpace(topSong)
                ? "—"
                : Server.HtmlEncode(topSong);
        }
    }
}
