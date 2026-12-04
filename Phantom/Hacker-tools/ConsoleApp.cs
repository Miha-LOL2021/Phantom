namespace Phantom
{
    internal sealed class ConsoleApp
    {
        public static void Run()
        {
            bool shouldExit = false;

            while (!shouldExit)
            {
                Console.Clear();
                Console.WriteLine("===Welcome to Phantom===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Hydra");
                Console.WriteLine("2. Exit");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        HydraMenu();
                        break;

                    case "2":
                        shouldExit = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }
        
        private static void HydraMenu()
        {
            bool shouldReturn = false;
            string target = "";

            Hydra hydra = new Hydra();

            while (!shouldReturn)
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
                Console.WriteLine("6. Start cracking");
                Console.WriteLine("7. Return to the main menu");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.Write("Target: ");
                        target = Console.ReadLine() ?? "";
                        break;

                    case "2":
                        if (target == "")
                        {
                            ShowMessageAndWait("You should set a target before you can do this operation. Press 'Enter' to try again");
                            break;
                        }

                        BruteForceMenu(target, hydra);
                        break;

                    case "3":
                        if (target == "")
                        {
                            ShowMessageAndWait("You should set a target before you can do this operation. Press 'Enter' to try again");
                            break;
                        }

                        DictionaryAttackMenu(target, hydra);
                        break;

                    case "4":
                        if (hydra.Tools.Count != 0)
                        {
                            ShowConfigurations(hydra, "Choose configurations that you want to delete:");

                            string choose = Console.ReadLine() ?? "";

                            if (int.TryParse(choose, out int chooseNumber))
                            {
                                if (chooseNumber >= 1 && chooseNumber <= hydra.Tools.Count)
                                {
                                    hydra.RemoveTool(hydra.Tools[chooseNumber - 1]);

                                    break;
                                }
                                else
                                {
                                    ShowMessageAndWait("There is no such configuration. Press 'Enter' to try again");
                                }
                            }
                            else
                            {
                                ShowMessageAndWait("Your choice must be a number. Press 'Enter' to try again");
                            }
                        }
                        else
                        {
                            ShowMessageAndWait("There are no configurations to delete. Add some first. Press 'Enter' to try again");
                        }

                        break;

                    case "5":
                        if (hydra.Tools.Count != 0)
                        {
                            ShowConfigurations(hydra, "All configurations:");

                            Console.WriteLine("Press 'Enter' to return to the menu");
                            Console.ReadLine();
                        }
                        else
                        {
                            ShowMessageAndWait("There are no configurations. Add some first. Press 'Enter' to try again");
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
                            ShowMessageAndWait(e.Message + ". Press 'Enter' to try again");
                            break;
                        }

                        if (result.IsSuccessful)
                            Console.WriteLine("Password found: " + result.Result);
                        else
                            Console.WriteLine("Password NOT found");

                        ShowMessageAndWait("Press 'Enter' to return to Hydra's menu");
                        break;

                    case "7":
                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static void DictionaryAttackMenu(string target, Hydra hydra)
        {
            bool shouldReturn = false;

            string path = "";

            while (!shouldReturn)
            {
                Console.Clear();
                Console.WriteLine("===Dictionary attack===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Set path");
                Console.WriteLine("2. Save current configurations");
                Console.WriteLine("3. Return to the menu");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        path = DictionaryAttackPathMenu();
                        break;

                    case "2":
                        DictionaryAttack dictionaryAttack;

                        try
                        {
                            dictionaryAttack = new DictionaryAttack(target, path);
                        }
                        catch (DictionaryFileNotFoundException e)
                        {
                            ShowMessageAndWait(e.Message + ". Press 'Enter' to try again");
                            break;
                        }

                        hydra.AddTool(dictionaryAttack);

                        ShowMessageAndWait("Configuration was saved. Press 'Enter' to return to the Dictionary attack menu");
                        break;

                    case "3":
                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static void BruteForceMenu(string target, Hydra hydra)
        {
            bool shouldReturn = false;

            string character = "";
            int length = 0;

            while (!shouldReturn)
            {
                Console.Clear();
                Console.WriteLine("===Brute-force===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Set characters");
                Console.WriteLine("2. Set length");
                Console.WriteLine("3. Save current configurations");
                Console.WriteLine("4. Return to the menu");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        character = BruteForceSetCharacterMenu();
                        break;

                    case "2":
                        length = 0;

                        while (length == 0)
                        {
                            Console.Clear();
                            Console.Write("Length: ");

                            if (int.TryParse(Console.ReadLine(), out length))
                            {
                                if (length <= 0)
                                {
                                    length = 0;

                                    ShowMessageAndWait("Length must be positive. Press 'Enter' to try again");
                                }
                            }
                            else
                            {
                                ShowMessageAndWait("Length must be a number. Press 'Enter' to try again");
                            }
                        }
                        break;

                    case "3":
                        BruteForce bruteForce;

                        try
                        {
                            bruteForce = new BruteForce(character, length, target);
                        }
                        catch (ArgumentException e)
                        {
                            ShowMessageAndWait(e.Message + ". Press 'Enter' to try again");

                            break;
                        }

                        hydra.AddTool(bruteForce);

                        ShowMessageAndWait("Configuration was saved. Press 'Enter' to return to the Brute-force menu");
                        break;

                    case "4":
                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static string DictionaryAttackPathMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Choose:");
                Console.WriteLine("1. Default path");
                Console.WriteLine("2. Custom path");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        return "";

                    case "2":
                        Console.Clear();
                        Console.Write("Path: ");
                        return Console.ReadLine() ?? "";

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static string BruteForceSetCharacterMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Choose mode:");
                Console.WriteLine("1. Use existing configurations");
                Console.WriteLine("2. Use custom configurations");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        return BruteForceUseExistingConfigurationsMenu();

                    case "2":
                        Console.Clear();
                        Console.Write("Characters: ");

                        HashSet<char> chars = new HashSet<char>(Console.ReadLine() ?? "");

                        return new string(chars.ToArray());

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static string BruteForceUseExistingConfigurationsMenu()
        {
            CharacterSet flags = CharacterSet.None;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Choose flags that the character set will have: (You can choose several flags at once)");
                Console.WriteLine("1. Digits: " + flags.HasFlag(CharacterSet.Digits));
                Console.WriteLine("2. Lower: " + flags.HasFlag(CharacterSet.Lower));
                Console.WriteLine("3. Upper: " + flags.HasFlag(CharacterSet.Upper));
                Console.WriteLine("4. Symbols: " + flags.HasFlag(CharacterSet.Symbols));
                Console.WriteLine("5. Save and exit");
                Console.Write("Selected option: ");

                char flagChoice = Console.ReadKey(true).KeyChar;

                switch (flagChoice)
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
                        return CharacterSetBuilder.Build(flags);

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static void ShowMessageAndWait(string message)
        {
            Console.Clear();
            Console.WriteLine(message);
            Console.ReadLine();
        }

        private static void ShowConfigurations(Hydra hydra, string message)
        {
            Console.Clear();
            Console.WriteLine(message);

            for (int i = 0; i < hydra.Tools.Count; i++)
                Console.WriteLine((i + 1) + ". " + hydra.Tools[i].GetType().Name + " " + hydra.Tools[i]);
        }
    }
}
