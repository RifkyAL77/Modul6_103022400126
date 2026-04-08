using System;
using System.Collections.Generic;
using System.Text;

namespace Modul6_103022400126
{
    public class SayaMusicTrack
    {
        private int id;
        public String title;
        private int playCount;
    
    public SayaMusicTrack(String title)
        {
            this.title = title;

            Random random = new Random();
            this.id = random.Next(10000, 99999);

            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            this.playCount++;
        }

        public int getPlayCount()
        {
            return this.playCount; 
        }

        public String getTitle()
        {
            return this.title; 
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("ID       : " + this.id);
            Console.WriteLine("Title    : " + this.title);
            Console.WriteLine("Play Count   : " + this.playCount);
        }

    }

}
