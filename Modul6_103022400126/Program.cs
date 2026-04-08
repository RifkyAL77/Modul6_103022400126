using Modul6_103022400126;
using System.Data;

class Program
{
     static void Main(String[] args)
    {
        try
        {
            Console.WriteLine("Pengujian Normal");
            SayaMusicUser user = new SayaMusicUser("Rifky");

            SayaMusicTrack t1 = new SayaMusicTrack("Cancer");
            SayaMusicTrack t2 = new SayaMusicTrack("Ku gapai hatimu");
            SayaMusicTrack t3 = new SayaMusicTrack("Di mabuk Cinta");
            SayaMusicTrack t4 = new SayaMusicTrack("Mau dibawa kemana");
            SayaMusicTrack t5 = new SayaMusicTrack("Cincin");
            SayaMusicTrack t6 = new SayaMusicTrack("Kita kesana");
            SayaMusicTrack t7 = new SayaMusicTrack("Disanchanted");
            SayaMusicTrack t8 = new SayaMusicTrack("Granade");
            SayaMusicTrack t9 = new SayaMusicTrack("The lazy song");
            SayaMusicTrack t10 = new SayaMusicTrack("Treasure");


            t1.IncreasePlayCount(100);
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
            user.PrintAllTracks();

            Console.WriteLine("=======================");
            Console.WriteLine("Pengujian Overflow");

            SayaMusicTrack laguOverFlow = new SayaMusicTrack("Imagine Dragon");
            for (int i = 0; i < 250; i++)
            {
                laguOverFlow.IncreasePlayCount(250000000);
            }
            laguOverFlow.PrintTrackDetails();

            Console.WriteLine("=======================");

          
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
       
    }
}