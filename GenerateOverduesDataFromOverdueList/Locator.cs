using System;
using System.Collections.Generic;
using FlaUI.Core.Conditions;
using GenerateOverduesDataFromOverdueList.Enums;
using UIAutomationCore.Classes;

namespace GenerateInterestDataFromInterestCalculator.Classes
{
    internal class Locator : LocatorBase<OverdueElement>
    {
        protected override Dictionary<OverdueElement, Func<ConditionFactory, ConditionBase>> ElementsDictionary => _elementsDictionary;

        private Dictionary<OverdueElement, Func<ConditionFactory, ConditionBase>> _elementsDictionary =
            new Dictionary<OverdueElement, Func<ConditionFactory, ConditionBase>>
            {
                { OverdueElement.MainWindow, factory => factory.ByName("Kalkulator odsetek") },
                { OverdueElement.MainPane, factory => factory.ByClassName("TKalkOdsetekExt") },
                {
                    OverdueElement.Pane, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.Pane)
                },
                {
                    OverdueElement.ComboBox, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.ComboBox)
                },
                {
                    OverdueElement.Edit, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)
                },
                {
                    OverdueElement.List, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.List)
                },
                {
                    OverdueElement.ListItem, factory => factory.ByControlType(FlaUI.Core.Definitions.ControlType.ListItem)
                }
            };

    }
}
