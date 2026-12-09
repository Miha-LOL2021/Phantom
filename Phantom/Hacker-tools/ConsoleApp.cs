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
            ILoginer? currentTarget = null;

            List<ILoginer> targetHistory = new List<ILoginer>();

            SettingsStore store = new SettingsStore();

            Settings snapshot = store.Load();

            Hydra hydra = new Hydra(snapshot.CrackResultConfigs);

            foreach (HttpLoginerConfig loginerConfig in snapshot.HttpLoginerConfigs)
            {
                try
                {
                    targetHistory.Add(new HttpLoginer(loginerConfig.Username, loginerConfig.Host, loginerConfig.Port));
                }
                catch (ArgumentException)
                {
                }
            }

            foreach (DictionaryAttackConfig dictionaryAttackConfig in snapshot.DictionaryAttackConfigs)
            {
                try
                {
                    hydra.AddTool(new DictionaryAttack(dictionaryAttackConfig.Path));
                }
                catch (DictionaryFileNotFoundException)
                {
                }
            }

            foreach (BruteForceConfig bruteForceConfig in snapshot.BruteForceConfigs)
            {
                try
                {
                    hydra.AddTool(new BruteForce(bruteForceConfig.Character, bruteForceConfig.Length));
                }
                catch (ArgumentException)
                {
                }
            }

            while (!shouldReturn)
            {
                Console.Clear();
                Console.WriteLine("===Hydra===");
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1. Add target host");
                Console.WriteLine("2. Add Brute-force configurations");
                Console.WriteLine("3. Add Dictionary attack configurations");
                Console.WriteLine("4. Choose target host");
                Console.WriteLine("5. Delete configurations");
                Console.WriteLine("6. Show all configurations");
                Console.WriteLine("7. Show attack history");
                Console.WriteLine("8. Start cracking");
                Console.WriteLine("9. Save and return to the main menu");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ILoginer? newTarget = TargetHostMenu();
                        if (newTarget != null)
                        {
                            currentTarget = newTarget;

                            if (targetHistory.Contains(currentTarget))
                            {
                                ShowMessageAndWait("This target already exist in the targets list");
                                break;
                            }

                            targetHistory.Add(currentTarget);
                        }
                        break;
                        
                    case "2":
                        BruteForceMenu(hydra);
                        break;

                    case "3":
                        DictionaryAttackMenu(hydra);
                        break;

                    case "4":
                        if (targetHistory.Count != 0)
                        {
                            Console.Clear();
                            Console.WriteLine("Choose target host");

                            for (int i = 0; i < targetHistory.Count; i++)
                                Console.WriteLine($"{i + 1}. {targetHistory[i]}");

                            Console.Write("Selected option: ");

                            string choose = Console.ReadLine() ?? "";

                            if (int.TryParse(choose, out int chooseNumber))
                            {
                                if (chooseNumber >= 1 && chooseNumber <= targetHistory.Count)
                                {
                                    currentTarget = targetHistory[chooseNumber - 1];

                                    break;
                                }
                                else
                                {
                                    ShowMessageAndWait("There is no such target host. Press 'Enter' to try again");
                                }
                            }
                            else
                            {
                                ShowMessageAndWait("Your choice must be a number. Press 'Enter' to try again");
                            }
                        }
                        else
                        {
                            ShowMessageAndWait("There are no target host to choose. Add some first. Press 'Enter' to try again");
                        }
                        break;

                    case "5":
                        if (hydra.Tools.Count != 0)
                        {
                            ShowConfigurations(hydra, "Choose configurations that you want to delete:");

                            Console.Write("Selected option: ");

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

                    case "6":
                        if (hydra.Tools.Count != 0)
                        {
                            ShowConfigurations(hydra, "All configurations:");

                            Console.WriteLine();
                            Console.WriteLine("Press 'Enter' to return to the menu");
                            Console.ReadLine();
                        }
                        else
                        {
                            ShowMessageAndWait("There are no configurations. Add some first. Press 'Enter' to try again");
                        }
                        break;

                    case "7":
                        if (hydra.AttackResultHistory.Count != 0)
                        {
                            Console.Clear();
                            Console.WriteLine("Attack history:");

                            foreach (CrackResult attack in hydra.AttackResultHistory)
                                Console.WriteLine(attack + "\n");

                            Console.WriteLine();
                            Console.WriteLine("Press 'Enter' to return to the menu");
                            Console.ReadLine();
                        }
                        else
                        {
                            ShowMessageAndWait("Attack history is empty. Try to attack first. Press 'Enter' to try again");
                        }
                        break;

                    case "8":
                        CrackResult result = new CrackResult(false, null);

                        try
                        {
                            if (currentTarget == null)
                            {
                                ShowMessageAndWait("You should set a target before you can do this operation. Press 'Enter' to try again");
                                break;
                            }

                            using CancellationTokenSource cts = new CancellationTokenSource();

                            Console.Clear();
                            Console.WriteLine("Trying to crack the password...\nTo stop the cracking ahead of time press 'C'");

                            Task<CrackResult> attackTask = Task.Run(() => hydra.Attack(currentTarget, cts.Token));

                            while (!attackTask.IsCompleted)
                            {
                                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.C)
                                    cts.Cancel();

                                Thread.Sleep(50);
                            }

                            result = attackTask.GetAwaiter().GetResult();
                        }
                        catch (OperationCanceledException)
                        {
                            ShowMessageAndWait("You stopped the cracking. Press 'Enter' to return to the menu");
                            break;
                        }
                        catch (NoToolsAddedException e)
                        {
                            ShowMessageAndWait(e.Message + ". Press 'Enter' to try again");
                            break;
                        }
                        catch (LoginException e)
                        {
                            ShowMessageAndWait(e.Message + ". Press 'Enter' to try again");
                            break;
                        }

                        if (result.IsSuccessful)
                            Console.WriteLine("Password found: " + result.Result + "\nPress 'Enter' to return to Hydra's menu");
                        else
                            Console.WriteLine("Password NOT found\nPress 'Enter' to return to Hydra's menu");

                        Console.ReadLine();

                        break;

                    case "9":
                        List<HttpLoginerConfig> httpConfigs = new();
                        foreach (ILoginer loginer in targetHistory)
                            if (loginer is HttpLoginer http)
                                httpConfigs.Add(new HttpLoginerConfig(http.Username, http.Host, http.Port));

                        List<DictionaryAttackConfig> dictionaryAttackConfig = new List<DictionaryAttackConfig>();
                        foreach (IHydraTool tool in hydra.Tools)
                            if (tool is DictionaryAttack dictionaryAttack)
                                dictionaryAttackConfig.Add(new DictionaryAttackConfig(dictionaryAttack.FilePath));

                        List<BruteForceConfig> bruteForceConfigs = new List<BruteForceConfig>();
                        foreach (IHydraTool tool in hydra.Tools)
                            if (tool is BruteForce bruteForce)
                                bruteForceConfigs.Add(new BruteForceConfig(bruteForce.Character, bruteForce.Length));

                        List<CrackResult> crackResultsConfigs = new List<CrackResult>(hydra.AttackResultHistory);

                        store.Save(new Settings(httpConfigs, dictionaryAttackConfig, bruteForceConfigs, crackResultsConfigs));

                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }
        }

        private static ILoginer? TargetHostMenu()
        {
            bool shouldReturn = false;

            while (!shouldReturn)
            {
                Console.Clear();
                Console.WriteLine("Choose protocol:");
                Console.WriteLine("1. HTTP");
                Console.WriteLine("2. Return to the menu");
                Console.Write("Selected option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        return HttpLoginerMenu();

                    case "2":
                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }

            return null;
        }

        private static HttpLoginer? HttpLoginerMenu()
        {
            bool shouldReturn = false;

            while (!shouldReturn)
            {
                try
                {
                    Console.Clear();
                    Console.Write("Enter username: ");
                    string username = Console.ReadLine() ?? "";

                    Console.Write("Enter host: ");
                    string host = Console.ReadLine() ?? "";

                    Console.Write("Enter port: ");
                    if (!int.TryParse(Console.ReadLine() ?? "", out int port))
                        throw new ArgumentException(nameof(port) + " must be a number", nameof(port));

                    Console.Clear();
                    Console.WriteLine("Choose:");
                    Console.WriteLine("1. Return back with saving");
                    Console.WriteLine("2. Return back without saving");
                    Console.Write("Selected option: ");

                    string choice = Console.ReadLine() ?? "";

                    switch (choice) 
                    {
                        case "1":
                            return new HttpLoginer(username, host, port);

                        case "2":
                            shouldReturn = true;
                            break;

                        default:
                            ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                            break;
                    }
                }
                catch (ArgumentException e)
                {
                    ShowMessageAndWait(e.Message + ". Press 'Enter' to try again");
                }
            }

            return null;
        }

        private static void DictionaryAttackMenu(Hydra hydra)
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
                        path = DictionaryAttackPathMenu() ?? "";
                        break;

                    case "2":
                        DictionaryAttack dictionaryAttack;

                        try
                        {
                            dictionaryAttack = new DictionaryAttack(path);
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

        private static void BruteForceMenu(Hydra hydra)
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
                        character = BruteForceSetCharacterMenu() ?? "";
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
                            bruteForce = new BruteForce(character, length);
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

        private static string? DictionaryAttackPathMenu()
        {
            bool shouldReturn = false;

            while (!shouldReturn)
            {
                Console.Clear();
                Console.WriteLine("Choose:");
                Console.WriteLine("1. Default path");
                Console.WriteLine("2. Custom path");
                Console.WriteLine("3. Return back");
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

                    case "3":
                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }

            return null;
        }

        private static string? BruteForceSetCharacterMenu()
        {
            bool shouldReturn = false;

            while (!shouldReturn)
            {
                Console.Clear();
                Console.WriteLine("Choose mode:");
                Console.WriteLine("1. Use existing configurations");
                Console.WriteLine("2. Use custom configurations");
                Console.WriteLine("3. Return back");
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

                    case "3":
                        shouldReturn = true;
                        break;

                    default:
                        ShowMessageAndWait("There is no such option. Press 'Enter' to try again");
                        break;
                }
            }

            return null;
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
