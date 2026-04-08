namespace Modul6_103022400053
{
    internal class SayaMusicUser
    {
        private int id;
        public string username;
        private List<SayaMusicTrack> uploadedTracks;
        public SayaMusicUser(string username)
        {
            try
            {
                if (username == null)
                {
                    throw new ArgumentNullException("username tidak boleh null");
                }
                if(username.Length >= 100)
                {
                    throw new ArgumentException("username maksimal 100 karakter");
                }
                this.username = username;
                this.id = Random.Shared.Next(10000, 99999);
                this.uploadedTracks = new List<SayaMusicTrack>();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.username = "-";
                this.id = Random.Shared.Next(10000, 99999);
                this.uploadedTracks = new List<SayaMusicTrack>();
            }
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
            try
            {
                if (track == null)
                {
                    throw new ArgumentNullException("track tidak boleh null");
                }
                if(track.getPlaycount() >= int.MaxValue)
                {
                    throw new ArgumentException("playcount track tidak boleh melebihi integer max value");
                }
                uploadedTracks.Add(track);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void PrintAllTracks()
        {
            try
            {
                if(uploadedTracks.Count <= 8)
                {
                    throw new ArgumentException("jumlah maksimal track yang ditampilkan adalah 8");
                }
                Console.WriteLine("User: " + username);
                for (int i = 0; i < 7; i++)
                {
                    Console.WriteLine("Track " + (i+1) + " judul: " + uploadedTracks[i].title);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
