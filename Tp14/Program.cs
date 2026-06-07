using System;
using System.Collections.Generic;

namespace Tp_modul4_103022400127
{
    public class KodePos
    {
        private readonly Dictionary<string, string> _tabelKodePos = new Dictionary<string, string>()
        {
            { "Batununggal", "40266" },
            { "Kujangsari",  "40287" },
            { "Mengger",     "40267" },
            { "Wates",       "40256" },
            { "Cijaura",     "40287" },
            { "Jatisari",    "40286" },
            { "Margasari",   "40286" },
            { "Sekejati",    "40286" },
            { "Kebonwaru",   "40272" },
            { "Maleer",      "40274" },
            { "Samoja",      "40273" }
        };

        public string GetKodePos(string kelurahan)
        {
            if (_tabelKodePos.ContainsKey(kelurahan))
            {
                return _tabelKodePos[kelurahan];
            }

            return "Data tidak ditemukan";
        }
    }

    public class DoorMachine
    {
        public enum State
        {
            Terkunci,
            Terbuka
        }

        public State CurrentState { get; private set; } = State.Terkunci;

        public void PerubahanState(string trigger)
        {
            if (trigger == "BukaPintu" && CurrentState == State.Terkunci)
            {
                CurrentState = State.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }
            else if (trigger == "KunciPintu" && CurrentState == State.Terbuka)
            {
                CurrentState = State.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
            else if (trigger == "KunciPintu" && CurrentState == State.Terkunci)
            {
                Console.WriteLine("Pintu sudah dalam keadaan terkunci");
            }
            else if (trigger == "BukaPintu" && CurrentState == State.Terbuka)
            {
                Console.WriteLine("Pintu sudah dalam keadaan terbuka");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Pengujian Kode Pos (Table-Driven) ===");
            KodePos objKodePos = new KodePos();

            string kelurahan1 = "Batununggal";
            Console.WriteLine($"Kelurahan: {kelurahan1} | Kode Pos: {objKodePos.GetKodePos(kelurahan1)}");

            string kelurahan2 = "Wates";
            Console.WriteLine($"Kelurahan: {kelurahan2} | Kode Pos: {objKodePos.GetKodePos(kelurahan2)}");
            Console.WriteLine();
            Console.WriteLine("=== Simulasi Door Machine (State-Based) ===");
            DoorMachine pintu = new DoorMachine();
            Console.WriteLine($"State awal: {pintu.CurrentState}");

            pintu.PerubahanState("BukaPintu");  
            pintu.PerubahanState("BukaPintu");  
            pintu.PerubahanState("KunciPintu");
            pintu.PerubahanState("KunciPintu"); 

            Console.WriteLine($"State akhir: {pintu.CurrentState}");
            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}