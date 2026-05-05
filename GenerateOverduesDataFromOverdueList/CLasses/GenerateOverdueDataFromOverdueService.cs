using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateOverduesDataFromOverdueList.Enums;
using System;
using FlaUI.Core.Input;
using System.Threading;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.CLasses
{
    internal class GenerateOverdueDataFromOverdueService
    {
        public void ChangeDate(UIA3Automation automation)
        {
            Locator locator = new Locator();
            locator.SetProcessId(automation.GetDesktop(), "Księgowanie");

            var mainWindow = locator.FindFirstDescendant(automation.GetDesktop(), OverdueElement.MainWindow, out OverdueElement foundElement);

            var mainPane = locator.FindChildAt(
                mainWindow,
                1,
                OverdueElement.Pane, out foundElement
                );

            var leftSidePane = locator.FindChildAt(
                mainPane,
                1,
                OverdueElement.Pane, out foundElement
                );

            // 525630
            var inputPane = locator.FindChildAt(
                leftSidePane,
                0,
                OverdueElement.Pane, out foundElement
                );

            var inputDate = locator.FindFirstDescendant(
                inputPane,
                OverdueElement.Pane,
                out foundElement
                );

            Random random = new Random();
            DateTime startDate = DateTime.Today.AddDays(-random.Next(365 * 5));

            InputDate(inputDate, startDate);
        }

        private static void InputDate(AutomationElement dateAutomationElement, DateTime dateTime)
        {
            dateAutomationElement.Focus();
            dateAutomationElement.Click();
            Thread.Sleep(50);
            Keyboard.Type(dateTime.ToString("yyyy"));
            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT);
            Thread.Sleep(50);
            Keyboard.Type(dateTime.ToString("MM"));
            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT);
            Thread.Sleep(50);
            Keyboard.Type(dateTime.ToString("dd"));
        }
    }
}
