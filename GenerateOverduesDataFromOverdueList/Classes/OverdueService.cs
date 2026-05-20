using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateOverduesDataFromOverdueList.Classes;
using GenerateOverduesDataFromOverdueList.Enums;
using GenerateOverduesDataFromOverdueList.SerializableClasses;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;

namespace GenerateOverduesDataFromOverdueList.CLasses
{
    internal class OverdueService
    {
        private readonly Locator _locator;
        private readonly ActionsWithDb _actionsWithDb;
        private UIA3Automation _automation = new UIA3Automation();
        private string _dateRecentImage;
        private string _dateFormat;

        private readonly OverdueList _overdueList;   

        public OverdueService(UIA3Automation automation, IConfiguration conf)
        {
            _automation = automation;
            _locator = new Locator();
            _actionsWithDb = new ActionsWithDb(conf);
            _dateFormat = conf.GetValue<string>("DateFormat");
            
            _overdueList = new OverdueList();
        }

        public void ChangeDate()
        {

            _locator.SetProcessId(_automation.GetDesktop(), "Księgowanie");

            var mainWindow = _locator.FindFirstDescendant(_automation.GetDesktop(), OverdueElement.MainWindowKsiegowanie, out OverdueElement foundElement);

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
            if(_dateFormat == "dd.mm.yyyy")
            {
                Thread.Sleep(50);
                Keyboard.Type(dateTime.ToString("yyyy"));
                Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT);
                Thread.Sleep(50);
                Keyboard.Type(dateTime.ToString("MM"));
                Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT);
                Thread.Sleep(50);
                Keyboard.Type(dateTime.ToString("dd"));
            }
            else if (_dateFormat == "mm-dd-yyyy")
            {
                Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT);
                Thread.Sleep(50);
                Keyboard.Type(dateTime.ToString("yyyy"));
                Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
                Thread.Sleep(50);
                Keyboard.Type(dateTime.ToString("MM"));
                Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
                Thread.Sleep(50);
                Keyboard.Type(dateTime.ToString("dd"));
            }
        }

        public void LoginAndGoToOverdueList(string id)
        {
            AutomationElement input = ReferenceToInputInLogin();
            input.DoubleClick();
            Keyboard.Type(id.ToString());

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);
            Thread.Sleep(1000);

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.F4);
            Thread.Sleep(1000);
            MaximizeOverdueListWindow();
        }

        private void MakeScreenshot()
        {

            _locator.SetProcessId(_automation.GetDesktop(), "Księgowanie");
            AutomationElement mainWindow = _locator.FindFirstDescendant(
                _automation.GetDesktop(),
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

            var screenshot = FlaUI.Core.Capturing.Capture.Rectangle(r);

            string now = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            screenshot.ToFile(Path.Combine(AppConfig.IMAGE_FOLDER_PATH, $"screenshot_{now}.png"));
            _dateRecentImage = now;
        }

        private void MaximizeOverdueListWindow()
        {
            _locator.SetProcessId(_automation.GetDesktop(), "Księgowanie");
            AutomationElement mainWindow = _locator.FindFirstDescendant(
                _automation.GetDesktop(),
                OverdueElement.MainWindowKsiegowanie,
                out OverdueElement foundElement
                );

            if (mainWindow.Patterns.Window.Pattern.WindowVisualState != WindowVisualState.Maximized)
            {
                mainWindow.Patterns.Window.Pattern.SetWindowVisualState(WindowVisualState.Maximized);

            }
        }

        public void CloseOverdueListWindow()
        {
            _locator.SetProcessId(_automation.GetDesktop(), "Księgowanie");

            AutomationElement mainWindow = _locator.FindFirstDescendant(
                _automation.GetDesktop(),
                OverdueElement.MainWindowKsiegowanie,
                out OverdueElement foundElement
                );

            AutomationElement mainPane = _locator.FindChildAt(
                mainWindow,
                2,
                OverdueElement.Pane,
                out foundElement);

            AutomationElement btn = _locator.FindChildAt(
                mainPane,
                0,
                OverdueElement.Button,
                out foundElement);

            btn.Click();
        }

        public void DataRetrievalInOverdueWindow(int accountId)
        {
            MakeScreenshot();
            SendImageToParser();

            OverdueOnly overdueOnly = GetDataFromParsedImage(accountId);
            _overdueList.OverdueOnly.Add(overdueOnly);
        }

        private void SendImageToParser()
        {
            var process = new Process();
            process.StartInfo.FileName = "cmd.exe";
            process.StartInfo.Arguments =
                $"/c {AppConfig.IMAGE_PARSER_PATH} {Path.Combine(AppConfig.IMAGE_FOLDER_PATH, $"screenshot_{_dateRecentImage}.png")} {Path.Combine(AppConfig.PARSED_IMAGE_PATH, $"result_{_dateRecentImage}.json")}";

            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.Start();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            if(!string.IsNullOrEmpty(error))
            {
                Console.WriteLine("ImageParser Error: " + error);
            }
            else if(!string.IsNullOrEmpty(output))
            {
                Console.WriteLine("ImageParser: " + output);
            }
            process.WaitForExit();
        }

        public void SaveDataFromParser()
        {
            string resultJson = JsonConvert.SerializeObject(_overdueList, Formatting.Indented);
            File.WriteAllText(Path.Combine(AppConfig.JSON_RESULTS_FOLDER_PATH, $"result_{_dateRecentImage}.json"), resultJson);
        }

        private AutomationElement ReferenceToInputInLogin()
        {
            _locator.SetProcessId(_automation.GetDesktop(), "Księgowanie");

            AutomationElement mainWindow = _locator.FindFirstDescendant(
                _automation.GetDesktop(),
                OverdueElement.MainWindowKsiegowanie,
                out OverdueElement foundElement
                );

            mainWindow.AsWindow().SetForeground();
            Thread.Sleep(500);

            AutomationElement mainPane = _locator.FindChildAt(
                mainWindow,
                0,
                OverdueElement.Pane,
                out foundElement);

            AutomationElement secondPane = _locator.FindChildAt(
                mainPane,
                0,
                OverdueElement.Pane,
                out foundElement);

            AutomationElement thirdPane = _locator.FindChildAt(
                secondPane,
                0,
                OverdueElement.Pane,
                out foundElement);

            AutomationElement header = _locator.FindChildAt(
                thirdPane,
                0,
                OverdueElement.Pane,
                out foundElement);

            AutomationElement kontoWymiarowe = _locator.FindChildAt(
                header,
                0,
                OverdueElement.Pane,
                out foundElement);


            AutomationElement kontoWymiaroweSecond = _locator.FindChildAt(
                kontoWymiarowe,
                0,
                OverdueElement.Pane,
                out foundElement);

            AutomationElement input = _locator.FindChildAt(
                kontoWymiaroweSecond,
                0,
                OverdueElement.Edit,
                out foundElement);
            return input;
        }

        private OverdueOnly GetDataFromParsedImage(int accountId)
        {
            try
            {
                string json = File.ReadAllText(Path.Combine(AppConfig.PARSED_IMAGE_PATH, $"result_{_dateRecentImage}.json"));

                OverdueDeserializer deserializer = JsonConvert.DeserializeObject<OverdueDeserializer>(json);

                OverdueOnly result = new OverdueOnly()
                {
                    UserId = accountId,
                    Results = deserializer.Dates.Select((date, index) => new OverdueResult()
                    {
                        IdResult = index,
                        Date = date,
                        Installment = deserializer.Installments[index],
                        OverdueAmount = deserializer.OverdueAmounts[index],
                        Interest = deserializer.Interests[index],
                        OverdueAmountInterest = deserializer.OverdueAmountInterests[index]
                    }).ToList()
                };

                return result;
            }
            catch (Exception ex)
            {
                return new OverdueOnly()
                {
                    UserId = accountId,
                    Results = null,
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }

        }

        public void AddNonExistedAccount(int accountId, string message = "The account does not exists!")
        {
            _overdueList.OverdueOnly.Add(new OverdueOnly()
            {
                UserId = accountId,
                Results = null,
                IsSuccess = false,
                ErrorMessage = message
            });
        }
    }
}