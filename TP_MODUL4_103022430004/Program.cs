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

interface Idoor
{
    void BukaPintu(DoorMachine machine);
    void KunciPintu(DoorMachine machine);
}
class Terkunci : Idoor
{
    public void BukaPintu(DoorMachine machine)
    {
        machine.SetState(new Terbuka());
    }

    public void KunciPintu(DoorMachine machine)
    {
        Console.WriteLine("Pintu sudah terkunci.");
    }
}
class Terbuka : Idoor
{
    public void BukaPintu(DoorMachine machine)
    {
        Console.WriteLine("Pintu sudah terbuka.");
    }

    public void KunciPintu(DoorMachine machine)
    {
        machine.SetState(new Terkunci());
    }
}
class DoorMachine
{
    private Idoor currentState;

    public DoorMachine()
    {
        // State awal adalah Terkunci
        currentState = new Terkunci();
        Console.WriteLine("Pintu terkunci");
    }

    public void SetState(Idoor state)
    {
        currentState = state;

        if (currentState is Terkunci)
            Console.WriteLine("Pintu terkunci");
        else if (currentState is Terbuka)
            Console.WriteLine("Pintu tidak terkunci");
    }

    public void BukaPintu() => currentState.BukaPintu(this);
    public void KunciPintu() => currentState.KunciPintu(this);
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
        Console.WriteLine();
        DoorMachine door = new DoorMachine();
        door.BukaPintu();

        door.BukaPintu();

        door.KunciPintu();

        door.KunciPintu();
    }
}
