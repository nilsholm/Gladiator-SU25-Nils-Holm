using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;

class WeatherResponse
{
    public double temperature {  get; set; }
    public string time { get; set; }
}

internal class Program
{
    public class Gladiator
    {
        public string playerName {  get; set; }
        public int wins { get; set; }
        public int gold { get; set; }
        public int courage { get; set; }
        public string name { get; set; }
        public string Description { get; set; }
        public int totalWeight { get; set; }
        public int dex { get; set; }
        public int str { get; set; }
        public int maxHealth { get; set; }
        public int currentHealth { get; set; }
        public HeavyWeapon HeavyWeapon { get; set; }
        public LightWeapon LightWeapon { get; set; }
        public Armour Armour { get; set; }
        public Shield Shield { get; set; }
    }
    public class HeavyWeapon
    {
        public string name { get; set; }
        public string description { get; set; }
        public int weight { get; set; }
        public int minHC { get; set; }
        public int maxHC { get; set; }
        public int minDmg { get; set; }
        public int maxDmg { get; set; }
        public int value { get; set; }
    }
    public class LightWeapon
    {
        public string name { get; set; }
        public string description { get; set; }
        public int weight { get; set; }
        public int minHC { get; set; }
        public int maxHC { get; set; }
        public int minDmg { get; set; }
        public int maxDmg { get; set; }
        public int value { get; set; }
    }
    public class Armour
    {
        public string name { get; set; }
        public string description { get; set; }
        public int weight { get; set; }
        public int dmgReduction { get; set; }
        public int value { get; set; }
    }
    public class Shield
    {
        public string name { get; set; }
        public string description { get; set; }
        public int weight { get; set; }
        public int blockChance { get; set; }
        public int value { get; set; }
    }
    public static async Task Main(string[] args)
    {
        string latitude = "51.5072";
        string longitude = "-0.1276";

        string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current_weather=true";

        using var client = new HttpClient();
        string json = await client.GetStringAsync(url);

        var currentWeatherElement = JsonDocument.Parse(json)
            .RootElement
            .GetProperty("current_weather");

        var data = JsonSerializer.Deserialize<WeatherResponse>(currentWeatherElement);
        bool snow = false;
        if (data.temperature > 0)
        {
            snow = true;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========Gladiator========");
        Console.WriteLine("\npress any button to continue\n\n(use fullscreen for best experience)");
        Console.ReadKey();
        Console.Clear();

        while (true)
        {
            Console.WriteLine("Do you want to play solo vs bots or do you want to play local player vs player?");
            Console.WriteLine("Enter [solo] or [pvp] to choose");
            string answer = Console.ReadLine().ToLower();

            
            if (answer == "pvp") // förberedelser för PVP
            {
                Console.Clear();
                int rounds;
                Queue<Gladiator> players = new Queue<Gladiator>();
                int numberOfPlayers;
                while (true) // hur många spelare som ska vara med
                {
                    Console.WriteLine("How many players are there?");
                    try
                    {
                        numberOfPlayers = int.Parse(Console.ReadLine());
                        if (numberOfPlayers < 2)
                        {
                            Console.WriteLine("you have to be more than 1 player to play this mode");
                            continue;
                        }
                        break;
                    }
                    catch
                    {
                        Console.WriteLine("Incorrect input, please try again");
                        continue;
                    }
                }
                Console.Clear();
                for (int i = 0; i < numberOfPlayers; i++)
                {
                    while (true)
                    {
                        Console.WriteLine($"What is the name of player number: {i + 1}");
                        string temp = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(temp))
                        {
                            Console.WriteLine("please enter a name");
                            continue;
                        }
                        players.Enqueue(new Gladiator { playerName = temp });
                        break;
                    }
                }
                Console.Clear();
                while (true) // how many rounds the players want to play
                {
                    Console.WriteLine("How many rounds would you like to play?");
                    Console.WriteLine("The more the rounds the more likely you are to get better gear as you get gold after every round");
                    Console.WriteLine("All players start with 150 gold in the first round");
                    try
                    {
                        rounds = int.Parse(Console.ReadLine());
                        if (rounds < 1)
                        {
                            Console.WriteLine("you have to play atleast one round");
                            continue;
                        }
                        break;
                    }
                    catch
                    {
                        Console.WriteLine("Incorrect input, please try again");
                        continue;
                    }
                }
                for (int i = 0; i < numberOfPlayers; i++) // character choice
                {
                    Console.Clear();
                    Gladiator currentPlayer = players.Dequeue();
                    currentPlayer = ChooseCharacter(currentPlayer.playerName);
                    players.Enqueue(currentPlayer);
                }
                Console.Clear();
                for (int i = 0; i < rounds; i++)
                {
                    players = Shop(players);
                    players = PvPCombat(players, snow);
                    for (int j = 0; j < numberOfPlayers; j++) // återger hälsa till spelare
                    {
                        Gladiator currentPlayer = players.Dequeue();
                        currentPlayer.currentHealth = currentPlayer.maxHealth;
                        players.Enqueue(currentPlayer);
                    }
                }
                List <Gladiator> podium = new List <Gladiator>();
                while (players.Count > 0)
                {
                    podium.Add(players.Dequeue());
                }
                int max = podium.Count - 1;
                for (int i = 0; i < max; i++)
                {
                    int nrLeft = max - i;

                    for (int j = 0; j < nrLeft; j++)
                    {
                        if (podium[j].wins < podium[j + 1].wins)   
                        {
                            Gladiator temp = podium[j];
                            podium[j] = podium[(j + 1)];
                            podium[(j + 1)] = temp;
                        }
                    }
                }
                Console.WriteLine("Here is the final score");
                for (int i = 0; i < podium.Count; i++)
                {
                    Console.WriteLine($"number {i+1} is {podium[i].playerName} with {podium[i].wins}");
                }
            } 
            else if (answer == "solo")
            {
                
            }
            else
            {
                Console.WriteLine("Incorrect input, please try again");
            }
        }
    }
    public static Queue<Gladiator> PvPCombat(Queue<Gladiator> players,bool snow)
    {
        Console.WriteLine("Press any button to begin combat!");
        Console.ReadKey();
        Console.Clear();
        Queue<Gladiator> deadPlayers = new Queue<Gladiator>();
        while (true)
        {
            Gladiator currentPlayer;
            for (int i = 0; i < players.Count; i++) // kollar vilka spelare som lever
            {
                currentPlayer = players.Dequeue();
                if (currentPlayer.currentHealth < 1)
                {
                    deadPlayers.Enqueue(currentPlayer);
                    continue;
                }
                else
                {
                    players.Enqueue(currentPlayer);
                }
            }
            currentPlayer = players.Dequeue();
            if (players.Count == 0) // avslutar rundan om alla andra spelare är borta
            {
                currentPlayer.wins += 1;
                Console.WriteLine($"Congratulations {currentPlayer.playerName} you won!");
                deadPlayers.Enqueue(currentPlayer);
                return deadPlayers;
            }
            ChooseAction(players, currentPlayer, snow);
        }
    }
    public static void BotCombat ()
    {

    }
    public static void BotTurn()
    {

    }
    public static void ChooseAction(Queue<Gladiator> enemies, Gladiator currentPlayer, bool snow)
    {
        int snowPenalty = (snow == true) ? 15 : 0;
        while (true)
        {
            CombatInfo(snow);
            Console.WriteLine($"It's {currentPlayer.playerName}'s turn");
            Console.WriteLine("The actions you can chose from are:\n");
            Console.WriteLine("Attack "); // gör så att switcharna berättar vad de olika sakerna gör 
            // extra actions \nBlock \nPick up weapon\nSteal weapon

            // SKRIV UT VILKA ACTIONS SOM FINNS TILLGÄNGLIGA !!!
            while (true)
            {
                switch (Console.ReadLine().ToLower())
                {
                    case "attack":
                        while (true)
                        {
                            Gladiator target = null;
                            for (int i = 0; i <= enemies.Count; i++) // skriver ut vilka fiender som är kvar
                            {
                                target = enemies.Dequeue();
                                Console.WriteLine(target.playerName);
                                enemies.Enqueue(target);
                            }
                            Console.WriteLine("Which enemy would you like to attack?");
                            Console.WriteLine("Enter their name");
                            string targetName = Console.ReadLine().ToLower();
                            for (int i = 0; i <= enemies.Count; i++)
                            {
                                target = enemies.Dequeue();
                                if (targetName == target.playerName.ToLower())
                                {
                                    break;
                                }
                                else
                                {
                                    enemies.Enqueue(target);
                                    target = null;
                                }
                            }
                            if (target != null)
                            {
                                Console.WriteLine($"How would you like to attack {target.playerName}");
                                if (currentPlayer.HeavyWeapon != null)
                                {
                                    Console.WriteLine(currentPlayer.HeavyWeapon.name);
                                }
                                else
                                {
                                    // Punch
                                }
                                if (currentPlayer.LightWeapon != null)
                                {
                                    Console.WriteLine(currentPlayer.LightWeapon.name);
                                }
                                else
                                {
                                    //Slap
                                }
                                    Console.WriteLine("Enter the name of the weapon you would like to use");
                                switch (Console.ReadLine().ToLower())
                                {
                                    case var x when x == currentPlayer.HeavyWeapon.name:
                                        {
                                            int attacks = 1; // finns endast till för fuscinas tre attacker
                                            if (currentPlayer.HeavyWeapon.name == "fuscina")
                                            {
                                                attacks = 3;
                                            }
                                            while (attacks > 0)
                                            {
                                                int hitRoll = Random.Shared.Next(Convert.ToInt32(Math.Round(currentPlayer.HeavyWeapon.minHC * (0.1 * currentPlayer.dex) - (currentPlayer.totalWeight / currentPlayer.str) - snowPenalty)), Convert.ToInt32(Math.Round(currentPlayer.HeavyWeapon.maxHC * (0.1 * currentPlayer.dex) + 1) - (currentPlayer.totalWeight / currentPlayer.str) - snowPenalty));
                                                if (hitRoll > (50 * (0.1 * target.dex) - (target.totalWeight / target.str) + target.Shield.blockChance))
                                                {
                                                    target.currentHealth -= Random.Shared.Next(currentPlayer.HeavyWeapon.minDmg, currentPlayer.HeavyWeapon.maxDmg + 1);
                                                }
                                                attacks--;
                                            }
                                            break;
                                        }
                                    case var x when x == currentPlayer.LightWeapon.name:
                                        {
                                            int hitRoll = Random.Shared.Next(Convert.ToInt32(Math.Round(currentPlayer.LightWeapon.minHC * (0.1 * currentPlayer.dex) - (currentPlayer.totalWeight / currentPlayer.str) - snowPenalty)), Convert.ToInt32(Math.Round((currentPlayer.LightWeapon.maxHC + 1) * (0.1 * currentPlayer.dex) - (currentPlayer.totalWeight / currentPlayer.str) - snowPenalty))); // står i dokumentet i classroom om vad allt detta är
                                            if (currentPlayer.LightWeapon.name == "sica")
                                            {
                                                if (hitRoll > (50 * (0.1 * target.dex) - (target.totalWeight / target.str) - snowPenalty))
                                                {
                                                    target.currentHealth -= Random.Shared.Next(currentPlayer.LightWeapon.minDmg, currentPlayer.LightWeapon.maxDmg + 1);
                                                }
                                            }
                                            else if (hitRoll > (50 * (currentPlayer.dex) - (currentPlayer.totalWeight / currentPlayer.str) + currentPlayer.Shield.blockChance - snowPenalty))
                                            {
                                                target.currentHealth -= Random.Shared.Next(currentPlayer.LightWeapon.minDmg, currentPlayer.LightWeapon.maxDmg + 1);
                                            }
                                            break;
                                        }
                                    default:
                                        Console.WriteLine("Incorrect input, please try again");
                                        continue;
                                }
                                enemies.Enqueue(target);
                            }
                        }

                    default:
                        Console.WriteLine("Incorrect input, please choose one of the options");
                        break;
                }
            }
        }
    }
    public static void CombatInfo(bool snow) // kommer skriva om vädret, vem som attackerade vem, publikens ryt, kejsarens min och kanske mer
    {
        if (snow)
        {
            Console.WriteLine("It's snowing in the arena right now, making offensive moves less effective");
        }
    }
    public static HeavyWeapon GetHeavyWeapon(string itemName) // ADD TRY AND CATCH TO ALL ITEMPICKUPS!!! för dictionary så det inte blir problem när man kollar med namn
    {
        var HeavyWeapons = new Dictionary<string, HeavyWeapon>
        {
            ["spatha"] = new HeavyWeapon {name = "spatha", description = "Spatha is a normal sword, it has a normal hitchance and a normal amount of damage and is barely the lightest heavyweapon.", weight = 5,minHC = 50,maxHC = 100,minDmg = 40,maxDmg = 80,value = 50,},
            ["flail"] = new HeavyWeapon { name = "flail", description = "Flail has a really low chance of hitting but deals a high amount of damage on hit, it is the heaviest of the heavyweapons but it gets a damage multiplier that uses strength.", weight = 8, minHC = 30, maxHC = 100, minDmg = 70, maxDmg = 100, value = 70, }, // glöm inte str multiplier
            ["fuscina"] = new HeavyWeapon { name = "fuscina", description = "Fuscina is a trident which hits three seperate times but each hit deals slightly less damage than average, the hitchance for each of them is also slightly smaller and it also weights slightly more than the average heavyweapon.", weight = 6, minHC = 40, maxHC = 100, minDmg = 30, maxDmg = 70, value = 80, }, // attackerar 3 gånger

            ["1"] = new HeavyWeapon { name = "spatha", description = "Spatha is a normal sword, it has a normal hitchance and a normal amount of damage and is barely the lightest heavyweapon.", weight = 5, minHC = 50, maxHC = 100, minDmg = 40, maxDmg = 80, value = 50, }, // De här är för shopen så att den kan slumpa fram med nummer
            ["2"] = new HeavyWeapon { name = "flail", description = "Flail has a really low chance of hitting but deals a high amount of damage on hit, it is the heaviest of the heavyweapons but it gets a damage multiplier that uses strength.", weight = 8, minHC = 30, maxHC = 100, minDmg = 70, maxDmg = 100, value = 70, }, 
            ["3"] = new HeavyWeapon { name = "fuscina", description = "Fuscina is a trident which hits three seperate times but each hit deals slightly less damage than average, the hitchance for each of them is also slightly smaller and it also weights slightly more than the average heavyweapon.", weight = 6, minHC = 40, maxHC = 100, minDmg = 30, maxDmg = 70, value = 80, }, 
        };
        return HeavyWeapons [itemName];
    }
    public static LightWeapon GetLightWeapon(string itemName)
    {
        var LightWeapons = new Dictionary<string, LightWeapon>
        {
            ["pugio"] = new LightWeapon { name = "pugio", description = "Pugio is a normal dagger, it has a high hitchance and low damage and is the lightest lightweapon.", weight = 2, minHC = 80, maxHC = 100, minDmg = 30, maxDmg = 50, value = 20 },
            ["gladius"] = new LightWeapon { name = "gladius", description = "Gladius is a small sword and has slightly higher hitchance than a normal sword, but has a lower amount of damage and weight. It is the heaviest lightweapon.",weight = 4, minHC = 70, maxHC = 100, minDmg = 20, maxDmg = 60, value = 30 },
            ["sica"] = new LightWeapon { name = "sica", description = "Sica is a curved dagger that strikes around shields so it ignores the additional blockchance from shields, though it has slightly lower damage and hitchance then the average lightweapon.", weight = 3, minHC = 70, maxHC = 100, minDmg = 20, maxDmg = 50, value = 40},

            ["1"] = new LightWeapon { name = "pugio", description = "Pugio is a normal dagger, it has a high hitchance and low damage and is the lightest lightweapon.", weight = 2, minHC = 80, maxHC = 100, minDmg = 30, maxDmg = 50, value = 20 },
            ["2"] = new LightWeapon { name = "gladius", description = "Gladius is a small sword and has slightly higher hitchance than a normal sword, but has a lower amount of damage and weight. It is the heaviest lightweapon.", weight = 4, minHC = 70, maxHC = 100, minDmg = 20, maxDmg = 60, value = 30 },
            ["3"] = new LightWeapon { name = "sica", description = "Sica is a curved dagger that strikes around shields so it ignores the additional blockchance from shields, though it has slightly lower damage and hitchance then the average lightweapon.", weight = 3, minHC = 70, maxHC = 100, minDmg = 20, maxDmg = 50, value = 40 },
        };
        return LightWeapons[itemName];
    }
    public static Armour GetArmour(string itemName)
    {
        var Armours = new Dictionary<string, Armour>
        {
            ["segmentata"] = new Armour { name = "segmentata", description = "Segmentata is a segmented plate armour that covers the torso, it has medium weight and medium damage reduction.", weight = 5, dmgReduction = 50, value = 70 },
            ["cataphract"] = new Armour { name = "cataphract", description = "Cataphract is heavy cavalry armour that covers the whole body, it has high weight and high damage reduction.", weight = 8, dmgReduction = 70, value = 100 }, 
            ["hamata"] = new Armour { name = "hamata", description = "Hamata is a type of chainmail armour that is easy to move in, it has low weight and low damage reduction.", weight = 3, dmgReduction = 30, value = 50 },

            ["1"] = new Armour { name = "segmentata", description = "Segmentata is a segmented plate armour that covers the torso, it has medium weight and medium damage reduction.", weight = 5, dmgReduction = 50, value = 70 },
            ["2"] = new Armour { name = "cataphract", description = "Cataphract is heavy cavalry armour that covers the whole body, it has high weight and high damage reduction.", weight = 8, dmgReduction = 70, value = 100 },
            ["3"] = new Armour { name = "hamata", description = "Hamata is a type of chainmail armour that is easy to move in, it has low weight and low damage reduction.", weight = 3, dmgReduction = 30, value = 50 },
        };
        return Armours[itemName];
    }
    public static Shield GetShield(string itemName)
    {
        var Shields = new Dictionary<string, Shield>
        {
            ["clipeus"] = new Shield { name = "clipeus", description = "Clipeus is a medium sized shield, it has medium blockchance and medium weight.", weight = 5, blockChance = 50, value = 50 },
            ["scutum"] = new Shield { name = "scutum", description = "Scutum is a large sized shield, it has a high blockchance and high weight.", weight = 8, blockChance = 70, value = 90 },
            ["parma"] = new Shield { name = "parma", description = "Parma is a small sized shield, it has a low blockchance that multiplies with dexterity and has a low weight.", weight = 3, blockChance = 30, value = 30 }, // dex multiplier!

            ["1"] = new Shield { name = "clipeus", description = "Clipeus is a medium sized shield, it has medium blockchance and medium weight.", weight = 5, blockChance = 50, value = 50 },
            ["2"] = new Shield { name = "scutum", description = "Scutum is a large sized shield, it has a high blockchance and high weight.", weight = 8, blockChance = 70, value = 90 },
            ["3"] = new Shield { name = "parma", description = "Parma is a small sized shield, it has a low blockchance that multiplies with dexterity and has a low weight.", weight = 3, blockChance = 30, value = 30 }, 
        };
        return Shields[itemName];
    }
    public static Queue<Gladiator> Shop (Queue<Gladiator> players)
    {
        int numberOfPlayers = players.Count;
        for (int i = 0; i < numberOfPlayers; i++)
        {
            Gladiator currentPlayer = players.Dequeue();
            List<object> availableItems = new List<object>();
            for (int j = 0; j < 3; j++) // här läggs saker till i shopen
            {
                int categoryNumber = Random.Shared.Next(1, 5);
                int itemNumber = Random.Shared.Next(1, 4);
                switch (categoryNumber)
                {
                    case 1:
                        availableItems.Add(GetHeavyWeapon(Convert.ToString(itemNumber)));
                        break;
                    case 2:
                        availableItems.Add(GetLightWeapon(Convert.ToString(itemNumber)));
                        break;
                    case 3:
                        availableItems.Add(GetArmour(Convert.ToString(itemNumber))); 
                        break;
                    case 4:
                        availableItems.Add(GetShield(Convert.ToString(itemNumber)));
                        break;
                    default:
                    break;
                }
            }
            while (true)
            {
                Console.WriteLine($"{currentPlayer.playerName} welcome to the shop! Enter the name of a item to buy it or enter [quit] to quit");
                Console.WriteLine("If you already have a item in the slot for the item you buy, you will automatically sell and replace it");
                Console.WriteLine($"you have {currentPlayer.gold} gold");
                for (int j = 0; j < availableItems.Count; j++) // här skrivs sakerna ut som finns i shopen, btw object är som var fast för alla olika sorters variabler, därför måste jag knvertera och hålla på
                {
                    if (availableItems[j] is HeavyWeapon heavyWeapon)
                        Console.WriteLine($"\n{heavyWeapon.name} for {heavyWeapon.value} gold \n {heavyWeapon.description}");
                    else if (availableItems[j] is LightWeapon lightWeapon)
                        Console.WriteLine($"\n{lightWeapon.name} for {lightWeapon.value} gold \n {lightWeapon.description}");
                    else if (availableItems[j] is Armour armour)
                        Console.WriteLine($"\n{armour.name} for {armour.value} gold \n {armour.description}");
                    else if (availableItems[j] is Shield shield)
                        Console.WriteLine($"\n{shield.name} for {shield.value} gold \n {shield.description}");
                }
                string wishedItem = Console.ReadLine().ToLower();
                if (string.IsNullOrEmpty(wishedItem))
                {
                    Console.Clear();
                    Console.WriteLine("Please enter a name of a item to buy it");
                }
                else if (wishedItem == "quit")
                {
                    players.Enqueue(currentPlayer);
                    Console.Clear();
                    break;
                }
                else
                {
                    for (int j = 0; j < availableItems.Count; j++) // den här metoden är extremt ineffektiv och tar mycket data men eftersom det är överkurs så spelar det inte så stor roll och det behöver inte gå snabbt heller för spelet
                    {
                        if (availableItems[j] is HeavyWeapon heavyWeapon)
                        {
                            if (heavyWeapon.name == wishedItem && currentPlayer.HeavyWeapon == null)
                            {
                                currentPlayer.HeavyWeapon = heavyWeapon;
                                currentPlayer.gold -= heavyWeapon.value;
                                availableItems.Remove(heavyWeapon);
                            }
                            else if (heavyWeapon.name == wishedItem && currentPlayer.HeavyWeapon != null)
                            {
                                currentPlayer.gold += currentPlayer.HeavyWeapon.value;
                                availableItems.Add(currentPlayer.HeavyWeapon);
                                currentPlayer.HeavyWeapon = heavyWeapon;
                                currentPlayer.gold -= heavyWeapon.value;
                                availableItems.Remove(heavyWeapon);
                            }
                        }
                        else if (availableItems[j] is LightWeapon lightWeapon) // jag copy + pasteade från heavyweaponsdelen och lade in i ett dokument där jag tog ctrl + f och ersatte namnen på variablerna
                        {
                            if (lightWeapon.name == wishedItem && currentPlayer.LightWeapon == null)
                            {
                                currentPlayer.LightWeapon = lightWeapon;
                                currentPlayer.gold -= lightWeapon.value;
                                availableItems.Remove(lightWeapon);
                            }
                            else if (lightWeapon.name == wishedItem && currentPlayer.LightWeapon != null)
                            {
                                currentPlayer.gold += currentPlayer.LightWeapon.value;
                                availableItems.Add(currentPlayer.LightWeapon);
                                currentPlayer.LightWeapon = lightWeapon;
                                currentPlayer.gold -= lightWeapon.value;
                                availableItems.Remove(lightWeapon);
                            }
                        }
                        else if (availableItems[j] is Armour armour)
                        {
                            if (armour.name == wishedItem && currentPlayer.Armour == null)
                            {
                                currentPlayer.Armour = armour;
                                currentPlayer.gold -= armour.value;
                                availableItems.Remove(armour);
                            }
                            else if (armour.name == wishedItem && currentPlayer.Armour != null)
                            {
                                currentPlayer.gold += currentPlayer.Armour.value;
                                availableItems.Add(currentPlayer.Armour);
                                currentPlayer.Armour = armour;
                                currentPlayer.gold -= armour.value;
                                availableItems.Remove(armour);
                            }
                        }
                        else if (availableItems[j] is Shield shield)
                        {
                            if (shield.name == wishedItem && currentPlayer.Shield == null)
                            {
                                currentPlayer.Shield = shield;
                                currentPlayer.gold -= shield.value;
                                availableItems.Remove(shield);
                            }
                            else if (shield.name == wishedItem && currentPlayer.Shield != null)
                            {
                                currentPlayer.gold += currentPlayer.Shield.value;
                                availableItems.Add(currentPlayer.Shield);
                                currentPlayer.Shield = shield;
                                currentPlayer.gold -= shield.value;
                                availableItems.Remove(shield);
                            }
                        }
                    }
                    Console.Clear();
                }
            }
        }
        return players;
    }
    public static Gladiator ChooseCharacter(string currentPlayerName)
    {
        Dictionary<string, Gladiator> Gladiators = new() // special moves som t.ex. brace för brutus som minskar skada och dodge för velox som ignorerar nästa skada typ
        {
            ["brutus"] = new Gladiator { wins = 0, gold = 150, courage = 0, playerName = currentPlayerName, name = "Brutus", Description = "Brutus is a strong, but clumsy gladiator who prefers heavy armour and heavier weapons.", totalWeight = 0, dex = 3, str = 8, maxHealth = 300, currentHealth = 300, HeavyWeapon = null, LightWeapon = null, Armour = null, Shield = null}, 
            ["velox"] = new Gladiator { wins = 0, gold = 150,courage = 0, playerName = currentPlayerName, name = "Velox", Description = "Velox is a quick, but flimsy gladiator who prefers light armour and lighter weapons", totalWeight = 0,dex = 8, str = 3, maxHealth = 120, currentHealth = 120, HeavyWeapon = null, LightWeapon = null, Armour = null, Shield = null},
        };
        while (true)
        {
            Console.WriteLine(currentPlayerName + " which gladiator would you like to be? (enter their names to get more details)");
            Console.WriteLine("These are available gladiators:");
            foreach (KeyValuePair<string, Gladiator> gladiator in Gladiators)
                Console.WriteLine(gladiator.Value.name);
            string svar = Console.ReadLine().ToLower();
            Console.Clear();
            try
            {
                Console.WriteLine(Gladiators[svar].Description);
            }
            catch
            { 
                Console.WriteLine("Incorrect input, please try again");
                continue;
            }
            Console.WriteLine("Enter [y] if this is the gladiator you want to play otherwise enter anything else");
            if (Console.ReadLine().ToLower() == "y")
            {
                return Gladiators[svar];
                
            }
        }
    }
}