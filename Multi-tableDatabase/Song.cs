namespace Multi_tableDatabase
{
    internal class Song
    {
        public string? Name { get; set; }
        public string? Title { get; set; }
        public int Rating { get; set; }
        public Song(string? name, string? title,
            int rating)
        {
            Name = name;
            Title = title;
            Rating = rating;
        }
    }
}