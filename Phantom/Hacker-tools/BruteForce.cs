using System.Text;

namespace Phantom
{
    internal class BruteForce : IHydraTool
    {
        private readonly string _character;
        private readonly int _length;
        private readonly string _target;
        private const long MAX_COMBINATIONS = 10_000_000_000;

        public long NumberOfAttempts { get; }
        public BruteForce(string character, int length, string target)
        {
            if (string.IsNullOrWhiteSpace(character))
                throw new ArgumentException(nameof(character) + " cannot be empty", nameof(character));

            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length) + " cannot be zero or less", nameof(length));

            if (IsLengthTooLong(character, length))
                throw new ArgumentOutOfRangeException(nameof(length) + " is too long", nameof(length));

            NumberOfAttempts = character.Length ^ length;
            _character = character;
            _length = length;
            _target = target;
        }

        public CrackResult Crack()
        {
            string? password = CrackRecursion(_length, _character, new StringBuilder(), _target);

            if (password == null)
                return new CrackResult(false, null);

            return new CrackResult(true, password);
        }

        private bool IsLengthTooLong(string character, int length)
        {
            long totalCombinations = 1;

            for (int i = 0; i < length; i++)
            {
                totalCombinations *= character.Length;

                if (totalCombinations >= MAX_COMBINATIONS)
                    return true;
            }

            return false;
        }

        private string? CrackRecursion(int maxLength, string character, StringBuilder current, string target)
        {
            if (IsMatching(current, target))
                return current.ToString();

            if (current.Length < maxLength)
            {
                foreach (char c in character)
                {
                    current.Append(c);

                    string? password = CrackRecursion(maxLength, character, current, target);

                    current.Length--;

                    if (password != null)
                        return password;
                }
            }

            return null;
        }

        private bool IsMatching(StringBuilder current, string target)
        {
            if (current.Length == target.Length)
            {
                for (int i = 0; i < current.Length; i++)
                {
                    if (current[i] != target[i])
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