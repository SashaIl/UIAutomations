using System;

namespace UIAutomationCore.Exceptions
{
    internal class ElementNotFoundException<TElement> : Exception where TElement : Enum
    {
        private readonly TElement[] _elements;
        public TElement[] Elements => _elements;

        public ElementNotFoundException(string message) : base(message)
        {
            _elements = new TElement[] { };
        }

        public ElementNotFoundException(TElement element) : base($"Failed to find element: {element}.")
        {
            _elements = new[] { element };
        }

        public ElementNotFoundException(TElement[] elements) : base($"Failed to find one of elements: {string.Join(", ", elements)}.")
        {
            _elements = elements;
        }
    }
}
