// Superclass otomobil
class otomobil {
    // Atribut
    public String NamaKendaraan;
    public String Warna;
    public String Roda;
    public String Pemilik;
    public String Plat;

    public otomobil (string namakendaraan, string warna, string roda, string pemilik, string plat)
    {
        // Konstruktor
        NamaKendaraan = namakendaraan;
        Warna = warna;
        Roda = roda;
        Pemilik = pemilik;
        Plat = plat;
    }
// Method  
    public string nyalakan_mesin()
    {
        return ("MENYALAA " + NamaKendaraan + "KUUUU");
        
    } 
    public string Berjalan()
    {
        return ("NGUENGGGG NGUENGGG NGUENGG!!!");
    }
    public string mesin_dimatikan()
    {
        return ("YAHHH MATII");
    }

}

// Subclass Sedan
class Sedan : otomobil 
{
    public int Pintu;
    public bool Sirine;

    public Sedan (string namakendaraan, string warna, string roda, string pemilik, string plat, int pintu, bool sirine)
        :base(namakendaraan, warna, roda, pemilik, plat)
    {
        Pintu = pintu;
        Sirine = sirine;
    }
   
    public void SirineNyala(bool Sirine)
    {
        if (Sirine = true)
        {
            Console.WriteLine("NINU NINU NINUUUU !!");
        }
        else
        {
            Console.WriteLine("Gak ada sirine bosss!!");
        }

    }


}

// Subclass Truck
class Truck : otomobil
{
    public string FungsiTruck;

    public Truck(string namakendaraan, string warna, string roda, string pemilik, string plat, string fungsitruck) 
        : base(namakendaraan, warna, roda, pemilik, plat)
    {
        FungsiTruck = fungsitruck;
    }

    public void TurboMode()
    {
        Console.WriteLine("TURBOO MODEE ACTIVEE!!!!");
    }

}


// Subclass Sepeda Motor
class SepedaMotor : otomobil
{
    public string KapasitasMesin;

    public SepedaMotor(string namakendaraan, string warna, string roda, string pemilik, string plat, string kapasitasmesin) 
        : base(namakendaraan, warna, roda, pemilik, plat)
    {
        KapasitasMesin = kapasitasmesin;
    }

    public void NaikkanStandar()
    {
        Console.WriteLine("Standar dinaikkan!!!");
    }
    public void TurunkanStandar()
    {
        Console.WriteLine("Standar diturunkan!!!");
    }


}


// Main Program
class program
{
    static void Main(string[] args)
    {
        // Class Sedan
        Sedan KIJANG = new Sedan("KIJANG", "Pink", "Tiga", "Budi", "P 1140 BGSD", 2, true);
        Console.WriteLine($"Nyala Mesin KIJANG : {KIJANG.nyalakan_mesin()}");
        Console.WriteLine($"Nyala Mesin : {KIJANG.Berjalan()}");
        KIJANG.SirineNyala(true);
        Console.WriteLine($"Nyala Mesin : {KIJANG.mesin_dimatikan()}");

        Console.WriteLine();

        // Class Truck
        Truck TRUCKKUNN = new Truck("TRUCKKUNN", "HITAMM", "Enam", "KamiSama", "Isekai 666", "Mengantar ke isekai");
        Console.WriteLine($"Nyala Mesin TRUCKKUNN : {TRUCKKUNN.nyalakan_mesin()}");
        Console.WriteLine($"TRUCKKUNN Sedang Berjalan : {TRUCKKUNN.Berjalan()}");
        TRUCKKUNN.TurboMode();
        Console.WriteLine($"Nyala Mesin TRUCKKUNN: {TRUCKKUNN.mesin_dimatikan()}");

        Console.WriteLine() ;
        
        // Class SepedaMotor
        SepedaMotor MIO = new SepedaMotor("MIO", "Hijau", "Dua", "Tono", "G 0101 GG", "5 Tak");
        MIO.NaikkanStandar();
        Console.WriteLine($"Nyala Mesin MIO : {MIO.nyalakan_mesin()}");
        Console.WriteLine($"MIO Sedang Berjalan : {MIO.Berjalan()}");
        Console.WriteLine($"Nyala Mesin MIO : {MIO.mesin_dimatikan()}");
        MIO.TurunkanStandar();

    }
}
