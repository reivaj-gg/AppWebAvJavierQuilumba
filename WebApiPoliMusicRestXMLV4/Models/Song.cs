using System.ComponentModel.DataAnnotations;

namespace WebApiPoliMusicRestXMLV4.Models
{
    /// <summary>
    /// Modelo que representa una fila de la tabla TBL_SONG.
    /// Se usa tanto para leer como para escribir en la base de datos
    /// y es el contrato que se serializa a XML (o JSON) en la respuesta.
    /// </summary>
    public class Song
    {
        /// <summary>ID_SONG - Identity de la tabla.</summary>
        public int Id { get; set; }

        /// <summary>SONG_NAME - varchar(50) NOT NULL.</summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        /// <summary>SONG_PATH - varchar(255) NOT NULL.</summary>
        [Required]
        [StringLength(255)]
        public string Path { get; set; }

        /// <summary>PLAYS - int NULL.</summary>
        public int? Plays { get; set; }
    }
}
