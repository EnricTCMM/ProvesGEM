namespace Prova_01;

class Program
{
    static void Main(string[] args)
    {
        // 1. BLOC ÚNIC DE DECLARACIÓ DE VARIABLES (Totes juntes al principi)
        string name;
        int currentLevel;
        double energy;
        char teamLetter;
        bool poisoned;
        int fireDamage;
        double defensePotion;
        double finalDamage;
        int totalGold;
        int allianceMembers;
        int goldPerMember;
        int leftoverGold;
        bool canBuyPotion, isCriticalSituation;

        // 2. BLOC D'ASSIGNACIONS I EXECUCIÓ
        name = "Josep Maria";
        currentLevel = 2;
        energy = 99.0;
        teamLetter = 'A';
        poisoned = false;

        // Càlcul de danys
        fireDamage = 25;
        defensePotion = 0.20;
        finalDamage = fireDamage * (1.0 - defensePotion);
        energy = energy - finalDamage;
    
        // Repartiment del botí
        totalGold = 105;
        allianceMembers = 4;
        goldPerMember = totalGold / allianceMembers;
        leftoverGold = totalGold % allianceMembers;
        
        // altes coses
        canBuyPotion = leftoverGold >= 5 && poisoned == false;
        isCriticalSituation = energy <= 80.0 || poisoned == true;

        if (isCriticalSituation == true)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"el {name} està en fotut");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"el {name} està de conya");
            Console.ResetColor();
        }
        
        
        Console.ReadKey();
    }
}