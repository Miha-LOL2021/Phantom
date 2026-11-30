namespace Phantom
{
    internal static class CharacterSetBuilder
    {
        public static string Build(CharacterSet set)
        {
            string result = "";

            if (set.HasFlag(CharacterSet.Digits))
                result += "0123456789";
            if (set.HasFlag(CharacterSet.Lower))
                result += "abcdefghijklmnopqrstuvwxyz";
            if (set.HasFlag(CharacterSet.Upper))
                result += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            if (set.HasFlag(CharacterSet.Symbols))
                result += """!@#$%^&*()_+-=[]{}|;':",./<>?\""";

            return result;
        }
    }
}
