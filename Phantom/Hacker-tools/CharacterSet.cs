namespace Phantom
{
    [Flags]
    internal enum CharacterSet
    {
        None = 0,
        Digits = 1,
        Lower = 2,
        Upper = 4,
        Symbols = 8
    }
}