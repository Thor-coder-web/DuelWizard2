// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Wizard wizardA = new Wizard("Mak Lampir", 5);
Wizard wizardB = new Wizard("Nirmala", 10);
Console.WriteLine("Permainan dimulai....\n");
Console.WriteLine("Statistik Awal");
wizardA.showstats();
wizardB.showstats();
wizardA.attack(wizardB);
wizardB.attack(wizardA);
wizardA.attack(wizardB);
Console.WriteLine("Permainan selesai...\n");
Console.WriteLine("Statistik Akhir");
wizardA.showstats();
wizardB.showstats();
public class Wizard
{
    public string Name;
    public int Energy;
    public int Damage;
    public Wizard(string name, int damage)
    {
        Name = name;
        Energy = 100;
        Damage = damage;
    }
    public void showstats()
    {
        Console.WriteLine($"name: {Name}");
        Console.WriteLine($"energy: {Energy}\n");
    }
    public void attack(Wizard enemyobj)
    {
        enemyobj.Energy -= Damage;
        Console.WriteLine($"{Name} menyerang");
        Console.WriteLine($"Sisa energi {enemyobj.Name}: {enemyobj.Energy}\n");
    }
    public void Heal()
    {
        if (Energy >= 100)
        {
            Console.WriteLine("Gagal melakukan heal. Energi sudah mencapai maksimum");
        }
        else
        {
            if (Energy > 95)
            {
                Energy = 100;
            }
            else
            {
                Energy += 5;
            }
        }
        Console.WriteLine($"{Name} berhasil melakukan heal. Energi meningkat menjadi {Energy}");

    }
}
