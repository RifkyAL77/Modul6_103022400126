using System;
using System.Collections.Generic;
using System.Text;

namespace Modul6_103022400126
{
    public class SayaMusicUser
    {
        private int id;
        public string name;
        private List<SayaMusicTrack> uploadedTracks;

        public SayaMusicUser(String username)
        {
            Random random = new Random();
            this.id = random.Next(10000, 100000);
            this.name = username;
            this.uploadedTracks = new List<SayaMusicTrack>();

        }

        public int GetTotalPlayCount()
        {
            int totalPlayCount = 0;
            foreach (var track in uploadedTracks)
            {
                totalPlayCount += track.getPlayCount();
            }
            return totalPlayCount;
        }

        public void AddTrack(SayaMusicTrack track)
        {
            uploadedTracks.Add(track);
        }

        public void PrintAllTracks()
        {
            Console.WriteLine("User: " + this.name);
            int max = uploadedTracks.Count > 8 ? 8 : uploadedTracks.Count;
            for (int i = 0; i < max; i++)
            {
                Console.WriteLine("Track " + (i + 1) + " Judul: " + uploadedTracks[i].getTitle());
            }
        }
    }
}
