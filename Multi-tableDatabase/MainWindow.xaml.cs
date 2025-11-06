using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;

namespace Multi_tableDatabase
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\.;Integrated Security=True;Encrypt=True");
            conn.Open();
            string sql = "select * from song_artists";
            IDbCommand command = new SqlCommand(sql, conn);
            IDataReader reader = command.ExecuteReader();
            List<int> songIds = new List<int>(), artIds = new List<int>(),
                ratings = new List<int>();
            while (reader.Read()) IAdding.AddId(songIds, artIds,
                    reader.GetInt32(1), reader.GetInt32(2));
            reader.Close();
            List<string> titles = new List<string>(), names = new List<string>();
            foreach (int songId in songIds)
            {
                sql = $"select * from songs where Id = {songId}";
                command = new SqlCommand(sql, conn);
                reader = command.ExecuteReader();
                while (reader.Read()) IAdding.AddSong(titles, ratings,
                        reader.GetString(1), reader.GetInt32(2));
                reader.Close();
            }
            foreach (int artId in artIds)
            {
                sql = $"select * from artists where Id = {artId}";
                command = new SqlCommand(sql, conn);
                reader = command.ExecuteReader();
                while (reader.Read()) names.Add(reader
                    .GetString(1));
                reader.Close();
            }
            List<Song> songs = new List<Song>();
            for (int i = 0; i < titles.Count; i++)
            {
                Song song = new Song(names[i], titles[i],
                    ratings[i]);
                songs.Add(song);
            }
            songsAndArt.ItemsSource = songs;
        }
    }
}