using System.Text;

namespace Phantom
{
    internal sealed class BruteForce : IHydraTool
    {
        private readonly string _character;
        private readonly int _length;
        private readonly ILoginer _loginer;
        private const long MAX_COMBINATIONS = 10_000_000_000;

        public long NumberOfAttempts { get; }
        public BruteForce(string character, int length, ILoginer loginer)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));

            if (string.IsNullOrWhiteSpace(character))
                throw new ArgumentException(nameof(character) + " cannot be empty", nameof(character));

            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length) + " must be positive", nameof(length));

            if (loginer == null)
                throw new ArgumentNullException(nameof(loginer));

            long combinations = CalculateCombinations(character, length);

            if (combinations >= MAX_COMBINATIONS)
                throw new ArgumentOutOfRangeException(nameof(length) + " is too long", nameof(length));

            NumberOfAttempts = combinations;
            _character = character;
            _length = length;
            _loginer = loginer;
        }

        public CrackResult Crack()
        {
            string? password = CrackRecursion(new StringBuilder());

            if (password == null)
                return new CrackResult(false, null);

            return new CrackResult(true, password);
        }

        private long CalculateCombinations(string character, int length)
        {
            long totalCombinations = 1;

            for (int i = 0; i < length; i++)
            {
                totalCombinations *= character.Length;

                if (totalCombinations > MAX_COMBINATIONS)
                    return MAX_COMBINATIONS;
            }

            return totalCombinations;
        }

        private string? CrackRecursion(StringBuilder current)
        {
            if (current.Length == _length)
            {
                string password = current.ToString();

                if (_loginer.TryToLogin(password))
                    return password;

                return null;
            }

            foreach (char c in _character)
            {
                current.Append(c);

                string? password = CrackRecursion(current);

                current.Length--;

                if (password != null)
                    return password;
            }

            return null;
        }

        public override string ToString()
        {
            return $"Character:{_character}, Length:{_length}";
        }
    }
}