using System;
using System.Data;

namespace BLL.PoliMusicV3
{
    /// <summary>
    /// Business Logic Layer for the song catalog.
    /// Applies the validation rules of [TBL_SONG] and delegates every database
    /// operation to DAL.PoliMusicV3.Song. The Presentation layer only talks to
    /// this class; it must never reference the DAL (N-Tier rule of the lab).
    /// </summary>
    public class Song
    {
        private string strConnectionString;

        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read()
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Read();
        }

        public DataTable ReadById(int idSong)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).ReadById(idSong);
        }

        public int Save(string songName, string songPath, int plays)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Save(songName, songPath, plays);
        }

        public int Update(int idSong, string songName, string songPath, int plays)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Update(idSong, songName, songPath, plays);
        }

        public int Delete(int idSong)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).Delete(idSong);
        }

        public int IncrementPlays(int idSong)
        {
            return new DAL.PoliMusicV3.Song(strConnectionString).IncrementPlays(idSong);
        }

        /// <summary>
        /// Business validations before inserting or updating a song.
        /// The length limits mirror the real columns of [TBL_SONG]:
        /// SONG_NAME varchar(50), SONG_PATH varchar(255), PLAYS int nullable.
        /// </summary>
        /// <returns>An empty string when the song is valid; otherwise the error message.</returns>
        public string Validate(string songName, string songPath, int plays)
        {
            if (string.IsNullOrWhiteSpace(songName))
            {
                return "The song name is required.";
            }
            if (songName.Trim().Length > 50)
            {
                return "The song name cannot exceed 50 characters.";
            }
            if (string.IsNullOrWhiteSpace(songPath))
            {
                return "The song path is required.";
            }
            if (songPath.Trim().Length > 255)
            {
                return "The song path cannot exceed 255 characters.";
            }
            if (plays < 0)
            {
                return "The number of plays cannot be negative.";
            }
            return string.Empty;
        }

        /// <summary>
        /// Convenience overload used by the UI: validates, saves and returns
        /// the same message contract as BLL.User.ValidationsDuplicated.
        /// </summary>
        public string SaveWithValidation(string songName, string songPath, int plays)
        {
            string message = Validate(songName, songPath, plays);
            if (message != string.Empty)
            {
                return message;
            }
            Save(songName, songPath, plays);
            return string.Empty;
        }
    }
}
