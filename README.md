Phantom

A C# project I made to practice OOP. The idea is a collection of security tools under one menu. Right now there's one tool, Hydra, a password cracker, and I'm planning to add more over time. It runs in the console for now, and I might turn it into a real app later.

The whole thing is a text menu. The main menu lists the tools, and you go into one of them. At the moment that's Hydra.

![Main menu](docs/main-menu.png)

Hydra is named after and loosely modeled on the real login-cracker. You pick a target, add one or more attack configurations, and it tries passwords against the target until one works or it runs out. It's a learning project, so it only knows how to attack an HTTP login with Basic authentication, and I run it against my own test server on localhost, not against anything that isn't mine.

The Hydra menu is where everything happens: add or choose a target, add brute-force or dictionary configurations, look at what you've set up, run the attack and see the history.

![Hydra menu](docs/hydra-menu.png)

A target is an HTTP login. You give it a username, a host and a port, and it logs in by sending the username and each guessed password as an HTTP Basic auth header. A password counts as correct when the server answers with 200 OK.

![Add target](docs/add-target.png)

There are two kinds of attack. Brute-force builds every combination from a set of characters up to a length you choose. You can pick the characters by flags (digits, lower case, upper case, symbols) or type your own set.

![Brute-force](docs/bruteforce-config.png)

Dictionary attack just reads passwords from a file, one per line. The default file is a list of ten million common passwords that ships with the project, but you can point it at your own file.

![Dictionary attack](docs/dictionary-attack.png)

When you start cracking, it runs each configuration in turn against the chosen target and stops as soon as one finds the password. You can press C to cancel while it's running.

![Cracking](docs/password-found.png)

The names, hosts and passwords in the screenshots are made up and point at a local test server.

How it's put together.

Inside Hydra, Hydra is the center. It holds a list of attack tools and a history of results. When you attack, it runs the tools one by one against the target and returns the first success. It keeps the tools sorted by how many attempts each one would take, so the cheap attacks run before the expensive ones.

A tool is anything that implements IHydraTool: it knows how to Crack a target and how many attempts that would take. BruteForce and DictionaryAttack are the two tools. Because they share the interface, Hydra doesn't care which kind it's running.

A target is anything that implements ILoginer, which is just TryToLogin(password). HttpLoginer is the only one so far. Splitting the target off from the tools this way means I could add another protocol later without touching the attacks.

Brute-force generates combinations recursively and refuses a configuration that would be more than ten billion combinations, so it can't be set up to run effectively forever.

Problems are my own exception types (NoToolsAddedException, DictionaryFileNotFoundException, LoginException), so the menu catches them and shows the message instead of crashing.

Settings and SettingsStore save your targets and configurations to Saves/HydraSettings.json next to the exe when you choose save and exit, and load them back on start, so your setup survives between runs. SettingsStore turns everything into plain config records for JSON, so the rest of the code knows nothing about files.

To run it, open the project in Visual Studio (it's .NET 10, so you need a recent SDK) and run it. The password list and the save folder are copied next to the exe on build.

Known issues: HTTP Basic auth is the only target type, brute-force runs on a single thread so a long character set and length is slow, and canceling only checks between whole password attempts so a very slow HTTP response can delay the stop.
