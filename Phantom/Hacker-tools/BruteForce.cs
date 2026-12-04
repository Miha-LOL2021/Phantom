using System.Text;

namespace Phantom
{
    internal sealed class BruteForce : IHydraTool
    {
        private readonly string _character;
        private readonly int _length;
        private readonly string _target;
        private const long MAX_COMBINATIONS = 10_000_000_000;

        public long NumberOfAttempts { get; }
        public BruteForce(string character, int length, string target)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));

            if (string.IsNullOrWhiteSpace(character))
                throw new ArgumentException(nameof(character) + " cannot be empty", nameof(character));

            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length) + " must be positive", nameof(length));

            if (target == null)
                throw new ArgumentNullException(nameof(target));

            long combinations = CalculateCombinations(character, length);

            if (combinations >= MAX_COMBINATIONS)
                throw new ArgumentOutOfRangeException(nameof(length) + " is too long", nameof(length));

            NumberOfAttempts = combinations;
            _character = character;
            _length = length;
            _target = target;
        }

        public CrackResult Crack()
        {
            string? password = CrackRecursion(_length, new StringBuilder());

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

        private string? CrackRecursion(int maxLength, StringBuilder current)
        {
            if (IsMatching(current))
                return current.ToString();

            if (current.Length < maxLength)
            {
                foreach (char c in _character)
                {
                    current.Append(c);

                    string? password = CrackRecursion(maxLength, current);

                    current.Length--;

                    if (password != null)
                        return password;
                }
            }

            return null;
        }

        private bool IsMatching(StringBuilder current)
        {
            if (current.Length == _target.Length)
            {
                for (int i = 0; i < current.Length; i++)
                {
                    if (current[i] != _target[i])
                        return false;
                }

                return true;
            }

            return false;
        }

        public override string ToString()
        {
            return $"Character:{_character}, Length:{_length}";
        }
    }
}