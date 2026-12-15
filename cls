[33mcommit b3d819cbe4d9512e86f75894f2215dbbaa4fdf80[m[33m ([m[1;36mHEAD[m[33m -> [m[1;32mmaster[m[33m)[m
Author: Miha-LOL2021 <miha.lol.20212009@gmail.com>
Date:   Tue Dec 8 21:10:30 2026 +0200

    Add option to stop the cracking by pressing 'C'

[1mdiff --git a/Phantom/Hacker-tools/BruteForce.cs b/Phantom/Hacker-tools/BruteForce.cs[m
[1mindex f8613be..403a66e 100644[m
[1m--- a/Phantom/Hacker-tools/BruteForce.cs[m
[1m+++ b/Phantom/Hacker-tools/BruteForce.cs[m
[36m@@ -30,12 +30,12 @@[m [mnamespace Phantom[m
             _length = length;[m
         }[m
 [m
[31m-        public CrackResult Crack(ILoginer target)[m
[32m+[m[32m        public CrackResult Crack(ILoginer target, CancellationToken token)[m
         {[m
             if (target == null)[m
                 throw new ArgumentNullException(nameof(target));[m
 [m
[31m-            string? password = CrackRecursion(new StringBuilder(), target);[m
[32m+[m[32m            string? password = CrackRecursion(new StringBuilder(), target, token);[m
 [m
             if (password == null)[m
                 return new CrackResult(false, null);[m
[36m@@ -58,10 +58,12 @@[m [mnamespace Phantom[m
             return totalCombinations;[m
         }[m
 [m
[31m-        private string? CrackRecursion(StringBuilder current, ILoginer target)[m
[32m+[m[32m        private string? CrackRecursion(StringBuilder current, ILoginer target, CancellationToken token)[m
         {[m
             if (current.Length == _length)[m
             {[m
[32m+[m[32m                token.ThrowIfCancellationRequested();[m
[32m+[m
                 string password = current.ToString();[m
 [m
                 if (target.TryToLogin(password))[m
[36m@@ -74,7 +76,7 @@[m [mnamespace Phantom[m
             {[m
                 current.Append(c);[m
 [m
[31m-                string? password = CrackRecursion(current, target);[m
[32m+[m[32m                string? password = CrackRecursion(current, target, token);[m
 [m
                 current.Length--;[m
 [m
[1mdiff --git a/Phantom/Hacker-tools/ConsoleApp.cs b/Phantom/Hacker-tools/ConsoleApp.cs[m
[1mindex b801de9..38d9db7 100644[m
[1m--- a/Phantom/Hacker-tools/ConsoleApp.cs[m
[1m+++ b/Phantom/Hacker-tools/ConsoleApp.cs[m
[36m@@ -150,9 +150,27 @@[m
                                 break;[m
                             }[m
 [m
[32m+[m[32m                            using CancellationTokenSource cts = new CancellationTokenSource();[m
[32m+[m
                             Console.Clear();[m
[31m-                            Console.WriteLine("Trying to crack the password...");[m
[31m-                            result = hydra.Attack(target);[m
[32m+[m[32m                            Console.WriteLine("Trying to crack the password...\nTo stop the cracking ahead of time press 'C'");[m
[32m+[m
[32m+[m[32m                            Task<CrackResult> attackTask = Task.Run(() => hydra.Attack(target, cts.Token));[m
[32m+[m
[32m+[m[32m                            while (!attackTask.IsCompleted)[m
[32m+[m[32m                            {[m
[32m+[m[32m                                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.C)[m
[32m+[m[32m                                    cts.Cancel();[m
[32m+[m
[32m+[m[32m                                Thread.Sleep(50);[m
[32m+[m[32m                            }[m
[32m+[m
[32m+[m[32m                            result = attackTask.GetAwaiter().GetResult();[m
[32m+[m[32m                        }[m
[32m+[m[32m                        catch (OperationCanceledException)[m
[32m+[m[32m                        {[m
[32m+[m[32m                            ShowMessageAndWait("You stopped the cracking. Press 'Enter' to return to the menu");[m
[32m+[m[32m                            break;[m
                         }[m
                         catch (NoToolsAddedException e)[m
                         {[m
[1mdiff --git a/Phantom/Hacker-tools/DictionaryAttack.cs b/Phantom/Hacker-tools/DictionaryAttack.cs[m
[1mindex e0316c1..5b68470 100644[m
[1m--- a/Phantom/Hacker-tools/DictionaryAttack.cs[m
[1m+++ b/Phantom/Hacker-tools/DictionaryAttack.cs[m
[36m@@ -22,14 +22,18 @@[m
             NumberOfAttempts = File.ReadLines(path).Count();[m
         }[m
 [m
[31m-        public CrackResult Crack(ILoginer target)[m
[32m+[m[32m        public CrackResult Crack(ILoginer target, CancellationToken token)[m
         {[m
             if (target == null)[m
                 throw new ArgumentNullException(nameof(target));[m
 [m
             foreach (string password in File.ReadLines(_pathToFile))[m
[32m+[m[32m            {[m
[32m+[m[32m                token.ThrowIfCancellationRequested();[m
[32m+[m
                 if (target.TryToLogin(password))[m
                     return new CrackResult(true, password);[m
[32m+[m[32m            }[m
 [m
             return new CrackResult(false, null);[m
         }[m
[1mdiff --git a/Phantom/Hacker-tools/Hydra.cs b/Phantom/Hacker-tools/Hydra.cs[m
[1mindex 09d8482..dfe99ac 100644[m
[1m--- a/Phantom/Hacker-tools/Hydra.cs[m
[1m+++ b/Phantom/Hacker-tools/Hydra.cs[m
[36m@@ -25,8 +25,11 @@[m
             _tools.Remove(tool);[m
         }[m
 [m
[31m-        public CrackResult Attack(ILoginer target)[m
[32m+[m[32m        public CrackResult Attack(ILoginer target, CancellationToken token)[m
         {[m
[32m+[m[32m            if (target == null)[m
[32m+[m[32m                throw new ArgumentNullException(nameof(target));[m
[32m+[m
             if (_tools.Count == 0)[m
                 throw new NoToolsAddedException("Attack cannot be done without adding at least one tool");[m
 [m
[36m@@ -34,7 +37,7 @@[m
 [m
             foreach (IHydraTool tool in _tools)[m
             {[m
[31m-                result = tool.Crack(target);[m
[32m+[m[32m                result = tool.Crack(target, token);[m
 [m
                 _attackHistory.Add(result);[m
 [m
[1mdiff --git a/Phantom/Hacker-tools/IHydraTool.cs b/Phantom/Hacker-tools/IHydraTool.cs[m
[1mindex aec4132..35b07f6 100644[m
[1m--- a/Phantom/Hacker-tools/IHydraTool.cs[m
[1m+++ b/Phantom/Hacker-tools/IHydraTool.cs[m
[36m@@ -2,7 +2,7 @@[m [mnamespace Phantom[m
 {[m
     internal interface IHydraTool[m
     {[m
[31m-        CrackResult Crack(ILoginer target);[m
[32m+[m[32m        CrackResult Crack(ILoginer target, CancellationToken token);[m
 [m
         long NumberOfAttempts { get; }[m
     }[m
