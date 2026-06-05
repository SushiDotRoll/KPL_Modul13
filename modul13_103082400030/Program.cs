using System;

namespace modul13_103082400030
{
    class Program
    {
        static void Main(string[] args)
        {
            PusatDataSingleton data1 =
                PusatDataSingleton.GetDataSingleton();

            PusatDataSingleton data2 =
                PusatDataSingleton.GetDataSingleton();

            data1.AddSebuahData("Irsyad");
            data1.AddSebuahData("Bhanu");
            data1.AddSebuahData("Dhimaz");
            data1.AddSebuahData("Ribhi");

            Console.WriteLine("Data pada data2:");
            data2.PrintSemuaData();

            data2.HapusSebuahData(3);

            Console.WriteLine();
            Console.WriteLine("Setelah menghapus asisten:");

            data1.PrintSemuaData();

            Console.WriteLine();

            Console.WriteLine("Jumlah data pada data1 = "
                + data1.GetSemuaData().Count);

            Console.WriteLine("Jumlah data pada data2 = "
                + data2.GetSemuaData().Count);

            Console.ReadKey();
        }
    }
}