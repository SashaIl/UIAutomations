using System;
using System.Collections.Generic;
using System.Threading;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using UIAutomationCore.Exceptions;

namespace UIAutomationCore.Classes
{
    public abstract class LocatorBase<TElement> where TElement : Enum
    {

        protected abstract Dictionary<TElement, Func<ConditionFactory, ConditionBase>> ElementsDictionary { get; }

        public virtual Func<ConditionFactory, ConditionBase> Get(TElement element)
        {
            if (ElementsDictionary.TryGetValue(element, out var conditionFactory))
            {
                return conditionFactory;
            }
            else
            {
                throw new ElementNotFoundException<TElement>(element);
            }
        }

        private int _appProcessId;
        public void SetProcessId(AutomationElement parentElement, string childElement)
        {
            if (parentElement == null)
                throw new ArgumentNullException(nameof(parentElement), "Parent element cannot be null.");

            if (string.IsNullOrEmpty(childElement))
                throw new ArgumentException("Child element cannot be null or empty.", nameof(childElement));

            // Find the element by name
            var foundElement = parentElement.FindFirstChild(cf => cf.ByName(childElement))
                ?? throw new ElementNotFoundException<TElement>(childElement);

            // Set the process ID from the found element
            _appProcessId = foundElement.Properties.ProcessId;
        }

        public AutomationElement FindFirstDescendant(AutomationElement parentElement, TElement element, out TElement foundElement, ushort iterations = 10, int millisecondsTimeout = 100, bool throwErrorOnNotFound = true)
        {
            return FindFirstDescendant(parentElement, new[] { element }, out foundElement, iterations, millisecondsTimeout, throwErrorOnNotFound);
        }

        public AutomationElement FindFirstDescendant(AutomationElement parentElement, TElement[] elements, out TElement foundElement, ushort iterations = 10, int millisecondsTimeout = 100, bool throwErrorOnNotFound = true)
        {

            // Create a dictionary to store the element conditions
            Dictionary<TElement, Func<ConditionFactory, ConditionBase>> elementConditions = new Dictionary<TElement, Func<ConditionFactory, ConditionBase>>();
            foreach (var element in elements)
            {
                var func = Get(element);

                if (func != null)
                    elementConditions.Add(element, func);
            }

            // Check if any element conditions were found
            if (elementConditions.Count == 0)
            {
                foundElement = default;
                return null;
            }

            int comExceptionCount = 0;
            for (int i = 0; i < iterations; ++i)
            {
                foreach (var elementCondition in elementConditions)
                {
                    AutomationElement result = null;
                    try
                    {

                        // Find the first child that matches the condition
                        result = parentElement.FindFirstChild(cf => cf.ByProcessId(_appProcessId).And(elementCondition.Value(cf)));
                        if (result != null)
                        {
                            foundElement = elementCondition.Key;
                            return result;
                        }

                        // If no child was found, search in the children of the parent element
                        if (parentElement.Parent is null)
                        {
                            AutomationElement[] childrenElements = parentElement.FindAllChildren(cf => cf.ByProcessId(_appProcessId));
                            foreach (var child in childrenElements)
                                result = child.FindFirstDescendant(cf => elementCondition.Value(cf));
                        }
                        else
                            result = parentElement.FindFirstDescendant(cf => cf.ByProcessId(_appProcessId).And(elementCondition.Value(cf)));

                        if (result != null)
                        {
                            foundElement = elementCondition.Key;
                            return result;
                        }

                    }
                    catch (System.Runtime.InteropServices.COMException)
                    {
                        if (++comExceptionCount > 10)
                            throw;
                    }
                }

                // Wait for a while before trying again
                if (millisecondsTimeout > 0)
                    Thread.Sleep(millisecondsTimeout);
            }

            // If we reach here, it means that the element was not found
            if (throwErrorOnNotFound)
                throw new ElementNotFoundException<TElement>(elements);

            foundElement = default;
            return null;
        }

        public AutomationElement FindChildAt(AutomationElement parentElement, int index, TElement element, out TElement foundElement, ushort iterations = 10, int millisecondsTimeout = 100, bool throwErrorOnNotFound = true)
        {
            Func<ConditionFactory, ConditionBase> elementCondition = Get(element);

            // Check if any element conditions were found
            if (elementCondition == null)
            {
                foundElement = default;
                return null;
            }

            int comExceptionCount = 0;
            for (int i = 0; i < iterations; ++i)
            {
                AutomationElement result = null;
                try
                {
                    var rr = parentElement.FindAllChildren(cf => cf.ByProcessId(_appProcessId));
                    // Find the first child that matches the condition
                    result = parentElement.FindChildAt(index, cf => cf.ByProcessId(_appProcessId).And(elementCondition(cf)));
                    if (result != null)
                    {
                        foundElement = element;
                        return result;
                    }

                }
                catch (System.Runtime.InteropServices.COMException)
                {
                    if (++comExceptionCount > 10)
                        throw;
                }

                // Wait for a while before trying again
                if (millisecondsTimeout > 0)
                    Thread.Sleep(millisecondsTimeout);
            }

            // If we reach here, it means that the element was not found
            if (throwErrorOnNotFound)
                throw new ElementNotFoundException<TElement>(element);

            foundElement = default;
            return null;
        }

    }
}
