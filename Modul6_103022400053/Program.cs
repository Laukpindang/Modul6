using Modul6_103022400053;

SayaMusicUser user = new SayaMusicUser("Ferdi");
SayaMusicTrack t1 = new SayaMusicTrack("My Way");
SayaMusicTrack t2 = new SayaMusicTrack("God and Man");
SayaMusicTrack t3 = new SayaMusicTrack("A little Piece of Heaven");
SayaMusicTrack t4 = new SayaMusicTrack("The Weight of the World");
SayaMusicTrack t5 = new SayaMusicTrack("Amusement Park");
SayaMusicTrack t6 = new SayaMusicTrack("City Ruin");
SayaMusicTrack t7 = new SayaMusicTrack("Feel");
SayaMusicTrack t8 = new SayaMusicTrack("Dan");
SayaMusicTrack t9 = new SayaMusicTrack("Melompat Lebih Tinggi");
SayaMusicTrack t10 = new SayaMusicTrack("Quixotic");
user.AddTrack(t1);
user.AddTrack(t2);
user.AddTrack(t3);
user.AddTrack(t4);
user.AddTrack(t5);
user.AddTrack(t6);
user.AddTrack(t7);
user.AddTrack(t8);
user.AddTrack(t9);
user.AddTrack(t10);
t1.IncreasePlayCount(500000);
t2.IncreasePlayCount(100000);
Console.WriteLine("Detail track 1: ");
t1.PrintTrackDetails();
Console.WriteLine("Detail track 2: ");
t2.PrintTrackDetails();
Console.WriteLine("Total semua play count: " + user.GetTotalPlayCount());
Console.WriteLine();
user.PrintAllTracks();

Console.WriteLine("\n=====TITLE NULL=====");
SayaMusicTrack tr1 = new SayaMusicTrack(null);
tr1.PrintTrackDetails();

Console.WriteLine("\n=====TITLE > 200=====");
String a = new string('A', 220);
SayaMusicTrack tr2 = new SayaMusicTrack(a);

Console.WriteLine("\n=====PLAYCOUNT > 25 JUTA=====");
t1.IncreasePlayCount(30000000);

Console.WriteLine("\n=====PLAYCOUNT NEGATIF=====");
t1.IncreasePlayCount(-1);

Console.WriteLine("\n=====USERNAME > 100=====");
SayaMusicUser u1 = new SayaMusicUser(a);

Console.WriteLine("\n=====USERNAME NULL=====");
SayaMusicUser u2 = new SayaMusicUser(null);

Console.WriteLine("\n=====ADD NULL TRACK=====");
user.AddTrack(null);

Console.WriteLine("\n=====TRACK YANG DITAMBAH TIDAK LEBIH DARI BATAS INTEGER=====");
user.AddTrack(null);

Console.WriteLine("\n=====OVERFLOW=====");
SayaMusicTrack ov = new SayaMusicTrack("Int overflow");
for (int i = 0; i < 216; i++)
{
    ov.IncreasePlayCount(10000000);
}
ov.PrintTrackDetails();