using System;

namespace Phantom
{
    internal class DictionaryFileNotFoundException : FileNotFoundException
    {
        public DictionaryFileNotFoundException() { }
        public DictionaryFileNotFoundException(string message) : base(message) { }
        public DictionaryFileNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}
