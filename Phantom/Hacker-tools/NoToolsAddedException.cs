namespace Phantom
{
    internal class NoToolsAddedException : InvalidOperationException
    {
        public NoToolsAddedException() { }
        public NoToolsAddedException(string message) : base(message) { }
        public NoToolsAddedException(string message, Exception inner) : base(message, inner) { }
    }
}
