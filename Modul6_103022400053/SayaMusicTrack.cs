namespace Modul6_103022400053
{
    internal class SayaMusicTrack
    {
        private int id;
        public string title;
        private int playCount;
        public SayaMusicTrack(string title)
        {
            this.title = title;
            this.id = Random.Shared.Next(10000, 99999);
            this.playCount = 0;
        }
        public int getPlaycount()
        {
            return playCount; 
        }
        public void IncreasePlayCount(int count)
        {
            playCount += count;
        }
        public void PrintTrackDetails()
        {
            Console.WriteLine("ID: " + id + ", judul: " + title + ", jumlah pemutaran: " + playCount);
        }
    }
}
