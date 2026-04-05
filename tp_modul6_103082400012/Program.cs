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
            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.tittle = tittle;
            this.playCount = 0;
        }
        public void IncreasePlayCount(int playCount)
        {
            this.playCount++;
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
            SayaTubeVideo stv = new SayaTubeVideo("Tutorial Design By Contract - Muh Fadhil Ahnaf");
            stv.IncreasePlayCount(10000000);

            stv.PrintVideoDetails();

        }
    }
}
