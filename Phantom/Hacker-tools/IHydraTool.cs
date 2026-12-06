namespace Phantom
{
    internal interface IHydraTool
    {
        CrackResult Crack(ILoginer target);

        long NumberOfAttempts { get; }
    }
}