using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    /// <summary>
    /// Repositorio de canciones. Acceso a datos con SQL "ad-hoc"
    /// (sin ORM): SqlConnection + SqlCommand + SqlDataReader con
    /// sentencias parametrizadas para evitar inyeccion de SQL.
    /// </summary>
    public class SongRepository
    {
        private readonly string connectionString;

        public SongRepository()
        {
            // La cadena de conexion se lee desde el Web.config.
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontro la cadena de conexion 'BDD_PoliMusicConnectionString' en el Web.config.");
            }

            connectionString = settings.ConnectionString;
        }

        /// <summary>
        /// SELECT de todas las canciones (equivale a GET /api/song).
        /// </summary>
        public IEnumerable<Song> GetSongs()
        {
            List<Song> songs = new List<Song>();

            const string query =
                "SELECT [ID_SONG], [SONG_NAME], [SONG_PATH], [PLAYS] " +
                "FROM [TBL_SONG] " +
                "ORDER BY [ID_SONG]";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(MapSong(reader));
                    }
                }
            }

            return songs;
        }

        /// <summary>
        /// SELECT de una cancion por su llave primaria (GET /api/song/{id}).
        /// Devuelve null si no existe.
        /// </summary>
        public Song GetSongById(int id)
        {
            const string query =
                "SELECT [ID_SONG], [SONG_NAME], [SONG_PATH], [PLAYS] " +
                "FROM [TBL_SONG] " +
                "WHERE [ID_SONG] = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapSong(reader);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// INSERT de una cancion (POST /api/song).
        /// Devuelve el ID_SONG generado por el IDENTITY.
        /// </summary>
        public int AddSong(Song song)
        {
            const string query =
                "INSERT INTO [TBL_SONG] ([SONG_NAME], [SONG_PATH], [PLAYS]) " +
                "VALUES (@SongName, @SongPath, @Plays); " +
                "SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@SongName", SqlDbType.VarChar, 50).Value = song.Name;
                command.Parameters.Add("@SongPath", SqlDbType.VarChar, 255).Value = song.Path;
                command.Parameters.Add("@Plays", SqlDbType.Int).Value =
                    song.Plays.HasValue ? (object)song.Plays.Value : DBNull.Value;

                connection.Open();

                // ExecuteScalar devuelve el ID generado por SCOPE_IDENTITY().
                object newId = command.ExecuteScalar();
                return Convert.ToInt32(newId);
            }
        }

        /// <summary>
        /// UPDATE de una cancion (PUT /api/song/{id}).
        /// Devuelve el numero de filas afectadas (0 si el ID no existe).
        /// </summary>
        public int UpdateSong(Song song)
        {
            const string query =
                "UPDATE [TBL_SONG] " +
                "SET [SONG_NAME] = @SongName, [SONG_PATH] = @SongPath, [PLAYS] = @Plays " +
                "WHERE [ID_SONG] = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = song.Id;
                command.Parameters.Add("@SongName", SqlDbType.VarChar, 50).Value = song.Name;
                command.Parameters.Add("@SongPath", SqlDbType.VarChar, 255).Value = song.Path;
                command.Parameters.Add("@Plays", SqlDbType.Int).Value =
                    song.Plays.HasValue ? (object)song.Plays.Value : DBNull.Value;

                connection.Open();

                return command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// DELETE de una cancion (DELETE /api/song/{id}).
        /// Devuelve el numero de filas afectadas (0 si el ID no existe).
        /// </summary>
        public int DeleteSong(int id)
        {
            const string query = "DELETE FROM [TBL_SONG] WHERE [ID_SONG] = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                return command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Convierte la fila actual del DataReader en un objeto Song,
        /// controlando los valores NULL de la columna PLAYS.
        /// </summary>
        private static Song MapSong(SqlDataReader reader)
        {
            return new Song
            {
                Id = Convert.ToInt32(reader["ID_SONG"]),
                Name = Convert.ToString(reader["SONG_NAME"]),
                Path = Convert.ToString(reader["SONG_PATH"]),
                Plays = reader["PLAYS"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["PLAYS"])
            };
        }
    }
}
