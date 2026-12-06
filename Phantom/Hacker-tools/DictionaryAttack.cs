namespace Phantom
{
    internal sealed class DictionaryAttack : IHydraTool
    {
        private readonly ILoginer _loginer;
        private readonly string _pathToFile;

        public long NumberOfAttempts { get; }

        public DictionaryAttack(ILoginer loginer, string? pathToFile = null)
        {
            if (loginer == null)
                throw new ArgumentNullException(nameof(loginer));

            string path = "";

            if (string.IsNullOrWhiteSpace(pathToFile))
                path = Path.Combine(AppContext.BaseDirectory, "Passwords", "10MillionPasswords.txt");
            else
                path = pathToFile;

            if (!File.Exists(path))
                throw new DictionaryFileNotFoundException("Dictionary file not found at path: " + path);

            _loginer = loginer;
            _pathToFile = path;
            NumberOfAttempts = File.ReadLines(path).Count();
        }

        public CrackResult Crack()
        {
            foreach (string password in File.ReadLines(_pathToFile))
                if (_loginer.TryToLogin(password))
                    return new CrackResult(true, password);

            return new CrackResult(false, null);
        }

        public override string ToString()
        {
            return $"Path to file:{_pathToFile}";
        }
    }
}