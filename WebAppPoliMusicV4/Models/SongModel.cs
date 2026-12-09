namespace WebAppPoliMusicV4.Models
{
    /// <summary>
    /// Modelo del lado del cliente para deserializar la respuesta de la WebAPI
    /// WebApiPoliMusicRestXMLV4. La definicion es la misma que la clase Song
    /// creada en el proyecto de la WebAPI (paso 3 del laboratorio).
    /// </summary>
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
