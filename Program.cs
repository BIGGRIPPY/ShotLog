// ShotLog - CSC 180
// Track practice shooting by player. Each saved row represents one drill.
// The leaderboard combines all drills for each player across program runs.
using System;
using System.IO;
using System.Collections.Generic;

class Player : IComparable<Player>
{
    public string Name { get; private set; }
    public long Makes { get; private set; }
    public long Attempts { get; private set; }

    public Player(string name)
    {
        Name = name;
    }

    public void AddDrill(int makes, int attempts)
    {
        Makes += makes;
        Attempts += attempts;
    }

    public double Percentage()
    {
        // Multiply by a double first to preserve fractional percentages.
        if (Attempts == 0) return 0;
        return 100.0 * Makes / Attempts;
    }

    public int CompareTo(Player other)
    {
        // Highest percentage first. Break ties alphabetically.
        int order = other.Percentage().CompareTo(Percentage());
        if (order != 0) return order;
        return StringComparer.OrdinalIgnoreCase.Compare(Name, other.Name);
    }
}

class Program
{
    private const string FileName = "drills.txt";
    private static List<Player> roster = new List<Player>();
    private static Random random = new Random();
    private static string[] drills = { "Free throws", "Midrange", "Three-pointers" };

    static void Main()
    {
        Console.WriteLine("SHOTLOG | " + Path.GetFullPath(FileName));
        try
        {
            Load();
            while (true)
            {
                Console.WriteLine("\n1 Record a drill   2 Leaderboard   3 Random challenge   4 Exit");
                int choice = ReadNumber("Choose", 1, 4);
                if (choice == 4) return;
                if (choice == 1) Record();
                if (choice == 2) ShowBoard();
                if (choice == 3)
                {
                    string drill = drills[random.Next(drills.Length)];
                    Console.WriteLine("Try 10 shots: " + drill + ". Use option 1 to record your result.");
                }
            }
        }
        catch (EndOfStreamException) { Console.WriteLine("Input ended."); }
        catch (IOException e) { Console.WriteLine("File or console error: " + e.Message); }
        catch (UnauthorizedAccessException e) { Console.WriteLine("Access denied: " + e.Message); }
    }

    private static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write("{0} ({1}-{2}): ", prompt, min, max);
            string input = Console.ReadLine();
            if (input == null) throw new EndOfStreamException();
            int value;
            if (int.TryParse(input, out value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Enter a whole number in range.");
        }
    }

    private static void Record()
    {
        string name;
        do
        {
            Console.Write("Player name (1-20 characters, no |): ");
            name = Console.ReadLine();
            if (name == null) throw new EndOfStreamException();
            name = name.Trim();
        } while (name.Length == 0 || name.Length > 20 || name.Contains("|"));

        int attempts = ReadNumber("Attempts", 1, 1000);
        int makes = ReadNumber("Makes", 0, attempts);
        // Save before updating the board so a failed write cannot count as a result.
        File.AppendAllText(FileName, name + "|" + makes + "|" + attempts + Environment.NewLine);
        Update(name, makes, attempts);
        Console.WriteLine("Saved.");
    }

    private static void Update(string name, int makes, int attempts)
    {
        foreach (Player player in roster)
        {
            if (player.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                player.AddDrill(makes, attempts);
                return;
            }
        }
        Player newcomer = new Player(name);
        newcomer.AddDrill(makes, attempts);
        roster.Add(newcomer);
    }

    private static void Load()
    {
        if (!File.Exists(FileName)) return;
        foreach (string line in File.ReadLines(FileName))
        {
            // Skip damaged records so the rest of the practice history still loads.
            string[] fields = line.Split('|');
            int makes, attempts;
            if (fields.Length == 3 && fields[0].Trim().Length > 0 && fields[0].Trim().Length <= 20
                && int.TryParse(fields[1], out makes) && int.TryParse(fields[2], out attempts)
                && attempts >= 1 && attempts <= 1000 && makes >= 0 && makes <= attempts)
                Update(fields[0].Trim(), makes, attempts);
            else
                Console.WriteLine("Skipped an invalid record.");
        }
    }

    private static void ShowBoard()
    {
        if (roster.Count == 0) Console.WriteLine("No drills recorded yet.");
        roster.Sort();
        for (int i = 0; i < roster.Count; i++)
        {
            Player p = roster[i];
            Console.WriteLine("{0}. {1,-20} {2}/{3}   {4:F1}%", i + 1, p.Name,
                p.Makes, p.Attempts, p.Percentage());
        }
    }
}
