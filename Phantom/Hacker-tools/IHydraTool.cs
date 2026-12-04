namespace Phantom
{
    internal interface IHydraTool
    {
        CrackResult Crack();

        long NumberOfAttempts { get; }
    }
}