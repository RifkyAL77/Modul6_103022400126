using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static System.Net.WebRequestMethods;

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
            Debug.Assert(username != null, "Nama tidak boleh Null");
            Debug.Assert(username.Length <= 100, "Nama tidak boleh lebih dari 100 kata");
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
            Debug.Assert(track != null, "track gak boleh kosong! ");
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
