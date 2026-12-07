using System;

public interface IAkilliCihaz
{
    void Ac();
    void Kapat();
}

public class Lamba : IAkilliCihaz
{
    public void Ac()
    {
        Console.WriteLine("Lamba açıldı");
    }

    public void Kapat()
    {
        Console.WriteLine("Lamba kapatıldı");
    }
}

public class Klima : IAkilliCihaz
{
    public void Ac()
    {
        Console.WriteLine("Klima 22 derecede çalıştı");
    }

    public void Kapat()
    {
        Console.WriteLine("Klima Bekleme Moduna Alındı");
    }
}

public class Televizyon : IAkilliCihaz
{
    public void Ac()
    {
        Console.WriteLine("Tv ekran açıldı, ana ekran geldi");
    }

    public void Kapat()
    {
        Console.WriteLine("Tv Kapandı");
    }
}

public class Perde : IAkilliCihaz
{
    public void Ac()
    {
        Console.WriteLine("Perde açıldı, içeri güneş ışığı girdi");
    }

    public void Kapat()
    {
        Console.WriteLine("Perde kapatıldı");
    }
}

public class AkilliEvMerkezi
{
    public void CihaziAc(IAkilliCihaz cihaz)
    {
        cihaz.Ac();
    }

    public void CihaziKapat(IAkilliCihaz cihaz)
    {
        cihaz.Kapat();
    }
}

class Program
{
    static void Main()
    {
        AkilliEvMerkezi ev = new AkilliEvMerkezi();
        IAkilliCihaz salonLambasi = new Lamba();
        IAkilliCihaz salonKlimasi = new Klima();
        IAkilliCihaz tv = new Televizyon();
        IAkilliCihaz salonPerdesi = new Perde(); 

        ev.CihaziAc(salonLambasi);
        ev.CihaziAc(salonKlimasi);
        ev.CihaziAc(tv);
        ev.CihaziAc(salonPerdesi); 

        Console.WriteLine("-----------Evden Çıkılıyor");
        ev.CihaziKapat(tv);
        ev.CihaziKapat(salonPerdesi);
    }
}
