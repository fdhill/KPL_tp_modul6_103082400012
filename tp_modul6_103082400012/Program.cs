using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodul6_103082400012
{
    public class SayaTubeVideo
    {
        private int id, playCount;
        private string tittle;

        public SayaTubeVideo(string tittle)
        {
            if (tittle == null || tittle.Length > 100)
            {
                throw new ArgumentException("Judul video tidak boleh null dan lebih dari 100 karakter");
            }

            Random random = new Random();

            this.id = random.Next(10000, 99999);
            this.tittle = tittle;
            this.playCount = 0;
        }
        public void IncreasePlayCount(int playCount)
        {
            if (playCount > 10000000)
            {
                throw new ArgumentOutOfRangeException("Penambahan play count maksimal 10.000.000");
            }
            try
            {
                checked
                {
                    this.playCount++;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error");
            }
        }
        public void PrintVideoDetails()
        {
            Console.WriteLine("ID         : " + this.id);
            Console.WriteLine("Tittle     : " + this.tittle);
            Console.WriteLine("Play Count : " + this.playCount);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            SayaTubeVideo rcti = new SayaTubeVideo("Tutorial Design By Contract - Muh Fadhil Ahnaf");
            try
            {
                rcti.IncreasePlayCount(10000001);
            }
            catch (Exception e)
            {
                Console.WriteLine("Prekondisi Gagal : " + e.Message);
            }
            Console.WriteLine("Memulai simulasi overflow ");
            for (int i = 0; i < 365; i++)
            {
                rcti.IncreasePlayCount(10000000);
            }
            rcti.PrintVideoDetails();
        }
    }
}
