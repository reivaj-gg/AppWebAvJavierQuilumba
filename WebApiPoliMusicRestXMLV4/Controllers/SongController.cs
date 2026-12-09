using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    /// <summary>
    /// Controlador REST para el recurso "Song".
    /// Rutas generadas por la ruta por defecto "api/{controller}/{id}":
    ///   GET    /api/song          -> todas las canciones
    ///   GET    /api/song/5        -> una cancion por ID
    ///   POST   /api/song          -> crear
    ///   PUT    /api/song/5        -> actualizar
    ///   DELETE /api/song/5        -> eliminar
    /// </summary>
    public class SongController : ApiController
    {
        private readonly SongRepository songRepository;

        public SongController()
        {
            songRepository = new SongRepository();
        }

        // GET api/song
        public IEnumerable<Song> Get()
        {
            return songRepository.GetSongs();
        }

        // GET api/song/5
        public IHttpActionResult Get(int id)
        {
            Song song = songRepository.GetSongById(id);

            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        // POST api/song
        public IHttpActionResult Post([FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo de la peticion no contiene una cancion valida.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            song.Id = songRepository.AddSong(song);

            // 201 Created + cabecera Location hacia /api/song/{id}
            return CreatedAtRoute("DefaultApi", new { id = song.Id }, song);
        }

        // PUT api/song/5
        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo de la peticion no contiene una cancion valida.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // El ID de la URL es el que manda: si el cuerpo trae otro, es un error del cliente.
            if (song.Id != 0 && song.Id != id)
            {
                return BadRequest("El ID del cuerpo no coincide con el ID de la URL.");
            }

            song.Id = id;

            int rowsAffected = songRepository.UpdateSong(song);

            if (rowsAffected == 0)
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // DELETE api/song/5
        public IHttpActionResult Delete(int id)
        {
            int rowsAffected = songRepository.DeleteSong(id);

            if (rowsAffected == 0)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
