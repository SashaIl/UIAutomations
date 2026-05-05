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
        private readonly Locator _locator;
        public UIA3Automation automation = new UIA3Automation();

        public GenerateOverdueDataFromOverdueService(UIA3Automation automation)
        {
            this.automation = automation; 
            _locator = new Locator();
        }

        public void ChangeDate()
        {

            _locator.SetProcessId(automation.GetDesktop(), "Księgowanie");

            var mainWindow = _locator.FindFirstDescendant(automation.GetDesktop(), OverdueElement.MainWindowKsiegowanie, out OverdueElement foundElement);

            AutomationElement mainPane = _locator.FindChildAt(
                mainWindow,
                1,
                OverdueElement.Pane, out foundElement
                );

            AutomationElement leftSidePane = _locator.FindChildAt(
                mainPane,
                1,
                OverdueElement.Pane, out foundElement
                );

            // 525630
            AutomationElement inputPane = _locator.FindChildAt(
                leftSidePane,
                0,
                OverdueElement.Pane, out foundElement
                );

            AutomationElement inputDate = _locator.FindFirstDescendant(
                inputPane,
                OverdueElement.Pane,
                out foundElement
                );

            Random random = new Random();
            DateTime startDate = DateTime.Today.AddDays(-random.Next(365 * 5));

            InputDate(inputDate, startDate);
        }

        private void InputDate(AutomationElement dateAutomationElement, DateTime dateTime)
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

        public void Login(string id) 
        {
            _locator.SetProcessId(automation.GetDesktop(), "Ksiegowosc zobowiazan");
            
            AutomationElement mainWindow = _locator.FindFirstDescendant(
                automation.GetDesktop(), 
                OverdueElement.MainWindowKsiegowoscZobowiazan,
                out OverdueElement foundElement
                );

            AutomationElement menuBar = _locator.FindChildAt(
                mainWindow,
                0,
                OverdueElement.MenuBar,
                out foundElement);


            AutomationElement menuItemKsiegiwanie = _locator.FindChildAt(
                menuBar,
                2,
                OverdueElement.MenuItem,
                out foundElement
                );

            menuItemKsiegiwanie.Focus();
            Thread.Sleep(200);


            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_E);
            Thread.Sleep(200);

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);
            Thread.Sleep(200);

            //AutomationElement userIdInput = automation.FocusedElement();
            Keyboard.Type(id.ToString());

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);

        }
    }
}
