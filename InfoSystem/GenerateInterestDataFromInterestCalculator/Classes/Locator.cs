using System;
using System.Collections.Generic;
using FlaUI.Core.Conditions;
using GenerateInterestDataFromInterestCalculator.Enums;
using UIAutomationCore.Classes;

namespace GenerateInterestDataFromInterestCalculator.Classes
{
    internal class Locator : LocatorBase<InterestCalculatorElement>
    {
        protected override Dictionary<InterestCalculatorElement, Func<ConditionFactory, ConditionBase>> ElementsDictionary => _elementsDictionary;

        private Dictionary<InterestCalculatorElement, Func<ConditionFactory, ConditionBase>> _elementsDictionary =
            new Dictionary<InterestCalculatorElement, Func<ConditionFactory, ConditionBase>>
            {
                { InterestCalculatorElement.MainWindow, factory => factory.ByName("Kalkulator odsetek") },
                { InterestCalculatorElement.MainPane, factory => factory.ByClassName("TKalkOdsetekExt") },
                {
                    InterestCalculatorElement.Pane, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.Pane)
                },
                {
                    InterestCalculatorElement.ComboBox, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.ComboBox)
                },
                {
                    InterestCalculatorElement.Edit, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)
                },
                {
                    InterestCalculatorElement.List, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.List)
                },
                {
                    InterestCalculatorElement.ListItem, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.ListItem)
                }
            };

    }
}
