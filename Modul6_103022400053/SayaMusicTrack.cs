using System.Diagnostics.Contracts;

namespace Modul6_103022400053
{
    internal class SayaMusicTrack
    {
        private int id;
        public string title;
        private int playCount;
        public SayaMusicTrack(string title)
        {
            try
            {
                if(title == null)
                {
                    throw new ArgumentNullException("title tidak boleh null");
                }
                if (title.Length > 200)
                {
                    throw new ArgumentException("title maksimal 200 karakter");
                }
                this.title = title;
                this.id = Random.Shared.Next(10000, 99999);
                this.playCount = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.title = "untitle";
                this.id = Random.Shared.Next(10000, 99999);
                this.playCount = 0;
            }
        }
        public int getPlaycount()
        {
            return playCount; 
        }
        public void IncreasePlayCount(int count)
        {
            try
            {
                if (count < 0) 
                {
                    throw new ArgumentException("penambahan tidak boleh negatif");
                }
                if (count > 25000000)
                {
                    throw new ArgumentException("maksimal penambahan 25.000.000");
                }
                checked
                {
                    playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: penambahan gagal karena melebihi batas integer");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saat menambah playcount: " + ex.Message); 
            }
        }
        public void PrintTrackDetails()
        {
            Console.WriteLine("ID: " + id + ", judul: " + title + ", jumlah pemutaran: " + playCount);
        }
    }
}
