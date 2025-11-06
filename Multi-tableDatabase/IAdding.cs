namespace Multi_tableDatabase
{
    internal interface IAdding
    {
        static void AddId(List<int> tuneIds, List<int> perfIds,
            int melId, int perfId)
        {
            tuneIds.Add(melId);
            perfIds.Add(perfId);
        }
        static void AddSong(List<string> songTitl, List<int> rankings,
            string songName, int score)
        {
            songTitl.Add(songName);
            rankings.Add(score);
        }
    }
}