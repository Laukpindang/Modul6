namespace Modul6_103022400053
{
    internal class SayaMusicUser
    {
        private int id;
        public string username;
        private List<SayaMusicTrack> uploadedTracks;
        public SayaMusicUser(string username)
        {
            this.username = username;
            this.id = Random.Shared.Next(10000, 99999);
            this.uploadedTracks = new List<SayaMusicTrack>();
        }
        public int GetTotalPlayCount() 
        {
            int total = 0;
            foreach (SayaMusicTrack track in uploadedTracks)
            {
                total += track.getPlaycount();
            }
            return total;
        }
        public void AddTrack(SayaMusicTrack track)
        {
            uploadedTracks.Add(track);
        }
        public void PrintAllTracks()
        {
            Console.WriteLine("User: " + username);
            for (int i = 0; i < uploadedTracks.Count; i++)
            {
                Console.WriteLine("Track " + (i+1) + " judul: " + uploadedTracks[i].title);
            }
        }
    }
}
