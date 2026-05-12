using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateOverduesDataFromOverdueList.Enums;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Media3D;

namespace GenerateOverduesDataFromOverdueList.CLasses
{
    internal class GenerateOverdueDataFromOverdueService
    {
        private readonly Locator _locator;
        private readonly ActionsWithDb _actionsWithDb;
        public UIA3Automation automation = new UIA3Automation();


        public GenerateOverdueDataFromOverdueService(UIA3Automation automation, IConfiguration conf)
        {
            this.automation = automation;
            _locator = new Locator();
            _actionsWithDb = new ActionsWithDb(conf);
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
            DateTime startDate = DateTime.Today.AddDays(random.Next(365 * 5));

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

        public void LoginAndGoToOverdueList(string id)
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
            Thread.Sleep(1000);


            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_E);
            Thread.Sleep(2000);


            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);
            Thread.Sleep(1000);

            Keyboard.Type(id.ToString());

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);
            Thread.Sleep(2000);

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.F4);
            Thread.Sleep(1000);
            MaximizeOverdueListWindow();

        }

        public void MakeScreenshot()
        {

            List<int> ids = _actionsWithDb.GetUserIds();
            _locator.SetProcessId(automation.GetDesktop(), "Księgowanie");
            AutomationElement mainWindow = _locator.FindFirstDescendant(
                automation.GetDesktop(),
                OverdueElement.MainWindowKsiegowanie,
                out OverdueElement foundElement
                );



            AutomationElement mainPane = _locator.FindChildAt(
                mainWindow,
                1,
                OverdueElement.Pane,
                out foundElement
                );

            AutomationElement tableAmountPane = _locator.FindChildAt(
                mainPane,
                0,
                OverdueElement.Pane,
                out foundElement
                );

            // 3212342
            AutomationElement screenshotPane = _locator.FindChildAt(
                tableAmountPane,
                3,
                OverdueElement.Pane,
                out foundElement
                );

            float scale = DpiHelper.getScalingFactor();

            Rectangle r = new Rectangle(
                (int)(screenshotPane.BoundingRectangle.X * scale),
                (int)(screenshotPane.BoundingRectangle.Y * scale),
                (int)(screenshotPane.BoundingRectangle.Width * scale),
                (int)(screenshotPane.BoundingRectangle.Height * scale)
                );

            var screenshot1 = FlaUI.Core.Capturing.Capture.Rectangle(r);

            screenshot1.ToFile("screenshot.png");
        }

        private void MaximizeOverdueListWindow()
        {
            _locator.SetProcessId(automation.GetDesktop(), "Księgowanie");
            AutomationElement mainWindow = _locator.FindFirstDescendant(
                automation.GetDesktop(),
                OverdueElement.MainWindowKsiegowanie,
                out OverdueElement foundElement
                );

            if(mainWindow.Patterns.Window.Pattern.WindowVisualState != WindowVisualState.Maximized)
            {
                mainWindow.Patterns.Window.Pattern.SetWindowVisualState(WindowVisualState.Maximized);

            }
        }
    }
}
