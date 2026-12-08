namespace Phantom
{
    internal sealed class DictionaryAttack : IHydraTool
    {
        private readonly string _pathToFile;

        public long NumberOfAttempts { get; }
        public string FilePath => _pathToFile;

        public DictionaryAttack(string? pathToFile = null)
        {
            string path = "";

            if (string.IsNullOrWhiteSpace(pathToFile))
                path = Path.Combine(AppContext.BaseDirectory, "Passwords", "10MillionPasswords.txt");
            else
                path = pathToFile;

            if (!File.Exists(path))
                throw new DictionaryFileNotFoundException("Dictionary file not found at path: " + path);

            _pathToFile = path;
            NumberOfAttempts = File.ReadLines(path).Count();
        }

        public CrackResult Crack(ILoginer target, CancellationToken token)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            foreach (string password in File.ReadLines(_pathToFile))
            {
                token.ThrowIfCancellationRequested();

                if (target.TryToLogin(password))
                    return new CrackResult(true, password);
            }

            return new CrackResult(false, null);
        }

        public override string ToString()
        {
            return $"Path to file:{_pathToFile}";
        }
    }
}