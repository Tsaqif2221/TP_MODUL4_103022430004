using System;
using System.Collections.Generic;

class kodePos
{
    private static readonly Dictionary<string, string> data = new Dictionary<string, string>()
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
        { "Maleer",      "40274" }
    };
    public string getKodePos(string kelurahan)
    {
        if (data.TryGetValue(kelurahan, out string kodePos))
        {
            return kodePos;
        }
        return "Kelurahan tidak ditemukan";
    }
}
class MainClass
{
    static void Main(string[] args)
    {
        kodePos kodePose = new kodePos();
        string[] daftarKelurahan = { "Batununggal", "Kujangsari", "Mengger", "Wates", "Cijaura", 
            "Jatisari", "Margasari", "Sekejati", "Kebonwaru", "Maleer" };
        Console.WriteLine("Kelurahan " + " Kode Pos");
        foreach(string kelurahan in daftarKelurahan)
        {
            string hasil = kodePose.getKodePos(kelurahan);
            Console.WriteLine(kelurahan + " " + hasil);
        }


    }
}
