using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace Phantom
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            bool isNeedToExit = false;

            while (!isNeedToExit)
            {
                Console.Clear();
                Console.WriteLine("===Welcome to Phantom===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Hydra");
                Console.WriteLine("2. Exit");
                Console.Write("Selected option: ");

                string userAnswer = Console.ReadLine() ?? "";

                switch (userAnswer)
                {
                    case "1":
                        HydraMenu();
                        break;

                    case "2":
                        isNeedToExit = true;
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine($"There are no such a option. Press 'Enter' to try again");
                        Console.ReadLine();
                        break;
                }
            }
        }

        public static void HydraMenu()
        {
            bool isNeedToReturnToTheMenu = false;
            string target = "";

            Hydra hydra = new Hydra();

            while (!isNeedToReturnToTheMenu)
            {
                Console.Clear();
                Console.WriteLine("===Hydra===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Set target");
                Console.WriteLine("2. Add Brute-force configurations");
                Console.WriteLine("3. Add Dictionary attack configurations");
                Console.WriteLine("4. Delete configurations");
                Console.WriteLine("5. Show all configurations");
                Console.WriteLine("6. Start craking");
                Console.WriteLine("7. Return to the main menu");
                Console.Write("Selected option: ");

                string userAnswer = Console.ReadLine() ?? "";

                switch (userAnswer)
                {
                    case "1":
                        Console.Clear();
                        Console.Write("Target: ");
                        target = Console.ReadLine() ?? "";
                        break;

                    case "2":
                        if (target == "")
                        {
                            Console.Clear();
                            Console.WriteLine("You should set a target before you can do this operation. Press 'Enter' to try again");
                            Console.ReadLine();
                            break;
                        }

                        BruteForceMenu(target, hydra);
                        break;

                    case "3":
                        if (target == "")
                        {
                            Console.Clear();
                            Console.WriteLine("You should set a target before you can do this operation. Press 'Enter' to try again");
                            Console.ReadLine();
                            break;
                        }

                        DictionaryAttackMenu(target, hydra);
                        break;

                    case "4":
                        if (hydra.Tools.Count != 0)
                        {
                            Console.Clear();
                            Console.WriteLine("Choose configurations that you want to delete:");

                            for (int i = 0; i < hydra.Tools.Count; i++)
                                Console.WriteLine((i + 1) + ". " + hydra.Tools[i].GetType().Name + " " + hydra.Tools[i]);


                            char NumberUserChoose = Console.ReadKey(true).KeyChar;

                            if (char.IsDigit(NumberUserChoose))
                            {
                                int index = (NumberUserChoose - '0') - 1;

                                if (index >= 0 && index < hydra.Tools.Count)
                                {
                                    hydra.RemoveTool(hydra.Tools[index]);

                                    break;
                                }
                            }

                            Console.Clear();
                            Console.WriteLine("There are no such a configurations. Press 'Enter' to try again");
                            Console.ReadLine();
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("There are no configurations to delete. Add some first. Press 'Enter' to try again");
                            Console.ReadLine();
                        }

                        break;

                    case "5":
                        if (hydra.Tools.Count != 0)
                        {
                            Console.Clear();
                            Console.WriteLine("All configurations:");

                            for (int i = 0; i < hydra.Tools.Count; i++)
                                Console.WriteLine((i + 1) + ". " + hydra.Tools[i].GetType().Name + " " + hydra.Tools[i]);
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("There are no configurations. Add some first. Press 'Enter' to try again");
                            Console.ReadLine();
                        }

                        break;

                    case "6":
                        CrackResult result = new CrackResult(false, null);

                        try
                        {
                            Console.Clear();
                            Console.WriteLine("Trying to crack the password...");
                            result = hydra.Attack();
                        }
                        catch (NoToolsAddedException e)
                        {
                            Console.Clear();
                            Console.WriteLine(e.Message + ". Press 'Enter' to try again");
                            Console.ReadLine();
                            break;
                        }

                        if (result.IsSuccessful)
                            Console.WriteLine("Password found: " + result.Result);
                        else
                            Console.WriteLine("Password NOT found");

                        Console.WriteLine("Press 'Enter' to return to the Hydra's menu");
                        Console.ReadLine();
                        break;

                    case "7":
                        isNeedToReturnToTheMenu = true;
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine($"There are no such a option. Press 'Enter' to try again");
                        Console.ReadLine();
                        break;
                }
            }
        }

        public static void DictionaryAttackMenu(string target, Hydra hydra)
        {
            bool isNeedToReturnToTheMenu = false;

            string path = "";

            while (!isNeedToReturnToTheMenu)
            {
                Console.Clear();
                Console.WriteLine("===Dictionary attack===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Set path");
                Console.WriteLine("2. Save current configurations");
                Console.WriteLine("3. Return to the menu");
                Console.Write("Selected option: ");

                string userAnswer = Console.ReadLine() ?? "";

                switch (userAnswer)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Choose:");
                        Console.WriteLine("1. Default path");
                        Console.WriteLine("2. Custom path");
                        Console.Write("Selected option: ");

                        userAnswer = Console.ReadLine() ?? "";

                        switch (userAnswer)
                        {
                            case "1":
                                path = "";
                                break;

                            case "2":
                                Console.Clear();
                                Console.Write("Path: ");
                                path = Console.ReadLine() ?? "";
                                break;
                        }
                        break;

                    case "2":
                        DictionaryAttack dictionaryAttack;

                        try
                        {
                            dictionaryAttack = new DictionaryAttack(target, path);
                        }
                        catch (DictionaryFileNotFoundException e)
                        {
                            Console.Clear();
                            Console.WriteLine(e.Message + ". Press 'Enter' to try again");
                            Console.ReadLine();
                            break;
                        }

                        hydra.AddTool(dictionaryAttack);

                        Console.Clear();
                        Console.WriteLine("Current configurations was saved. Press 'Enter' to return to the Dictionary attack menu");
                        Console.ReadLine();
                        break;

                    case "3":
                        isNeedToReturnToTheMenu = true;
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine($"There are no such a option. Press 'Enter' to try again");
                        Console.ReadLine();
                        break;
                }
            }
        }

        public static void BruteForceMenu(string target, Hydra hydra)
        {
            bool isNeedToReturnToTheMenu = false;

            string character = "";
            int length = 0;

            while (!isNeedToReturnToTheMenu)
            {
                Console.Clear();
                Console.WriteLine("===Brute-force===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Set character");
                Console.WriteLine("2. Set length");
                Console.WriteLine("3. Save current configurations");
                Console.WriteLine("4. Return to the menu");
                Console.Write("Selected option: ");

                string userAnswer = Console.ReadLine() ?? "";

                switch (userAnswer)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Choose mod:");
                        Console.WriteLine("1. Use existing configurations");
                        Console.WriteLine("2. Use custom configurations");
                        Console.Write("Selected option: ");

                        userAnswer = Console.ReadLine() ?? "";

                        switch (userAnswer)
                        {
                            case "1":
                                char flagUserChoose = '0';
                                CharacterSet flags = (CharacterSet)0;

                                while (flagUserChoose != '5')
                                {
                                    Console.Clear();
                                    Console.WriteLine("Choose flags that charater will have: (You can choose several flags at once)");
                                    Console.WriteLine("1. Digits: " + flags.HasFlag(CharacterSet.Digits));
                                    Console.WriteLine("2. Lower: " + flags.HasFlag(CharacterSet.Lower));
                                    Console.WriteLine("3. Upper: " + flags.HasFlag(CharacterSet.Upper));
                                    Console.WriteLine("4. Symbols: " + flags.HasFlag(CharacterSet.Symbols));
                                    Console.WriteLine("5. Save and exit");
                                    Console.Write("Selected option: ");

                                    flagUserChoose = Console.ReadKey(true).KeyChar;

                                    switch (flagUserChoose)
                                    {
                                        case '1': 
                                            flags ^= CharacterSet.Digits;
                                            break;

                                        case '2': 
                                            flags ^= CharacterSet.Lower;
                                            break;

                                        case '3': 
                                            flags ^= CharacterSet.Upper;
                                            break;

                                        case '4': 
                                            flags ^= CharacterSet.Symbols;
                                            break;

                                        case '5':
                                            character = CharacterSetBuilder.Build(flags);
                                            break;

                                        default:
                                            Console.Clear();
                                            Console.WriteLine($"There are no such a option. Press 'Enter' to try again");
                                            Console.ReadLine();
                                            break;
                                    }
                                }
                            break;

                            case "2":
                                Console.Clear();
                                Console.Write("Character: ");

                                HashSet<char> chars = new HashSet<char>(Console.ReadLine() ?? "");

                                character = new string(chars.ToArray());
                                break;

                            default:
                                Console.Clear();
                                Console.WriteLine($"There is no such a option. Press 'Enter' to try again");
                                Console.ReadLine();
                                break;
                        }
                        break;

                    case "2":
                        Console.Clear();
                        Console.Write("Length: ");
                        if (!int.TryParse(Console.ReadLine(), out length))
                            Console.WriteLine("Parameter 'Length' must be number. Press 'Enter' to try again");
                        break;

                    case "3":
                        BruteForce bruteForce;

                        try
                        {
                            bruteForce = new BruteForce(character, length, target);
                        }
                        catch (ArgumentException e)
                        {
                            Console.Clear();
                            Console.WriteLine(e.Message + ". Press 'Enter' to try again");
                            Console.ReadLine();
                            break;
                        }

                        hydra.AddTool(bruteForce);

                        Console.Clear();
                        Console.WriteLine("Current configurations was saved. Press 'Enter' to return to the Brute-force menu");
                        Console.ReadLine();
                        break;

                    case "4":
                        isNeedToReturnToTheMenu = true;
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine($"There are no such a option. Press 'Enter' to try again");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}