using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Modul6_103022400126
{
    public class SayaMusicTrack
    {
        private int id;
        public String title;
        private int playCount;
    
    public SayaMusicTrack(String title)
        {
            Debug.Assert(title != null, "Judul tidak boleh Null");
            Debug.Assert(title.Length <= 200, "Title tidak boleh lebih dari 200 kata");
            this.title = title;

            Random random = new Random();
            this.id = random.Next(10000, 99999);

            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 25000000, "Input Penambahan Maksimal 25 JT");


            try
            {
                checked {
                    this.playCount++;
                }
            } catch (OverflowException)
            {
                Console.WriteLine("Terjadi Overflow pada playCount");
            }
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
