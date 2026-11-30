namespace Phantom
{
    internal interface IHydraTool
    {
        CrackResult Crack();

        public long NumberOfAttempts { get; }
    }
}