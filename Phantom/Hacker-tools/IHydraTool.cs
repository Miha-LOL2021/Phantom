namespace Phantom
{
    internal interface IHydraTool
    {
        CrackResult Crack(ILoginer target, CancellationToken token);

        long NumberOfAttempts { get; }
    }
}