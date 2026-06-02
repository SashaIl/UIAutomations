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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
        private double _fullAmountFromOverdueList;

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
            
            char[] DATE_SEPARATORS = new char[] { '-', '.', '/' };

            char separator = '.';

            // check if separator in date string
            foreach (char i in DATE_SEPARATORS)
            {
                if (_dateFormat.Contains(i)) { separator = i; break; }
            }

            // if format is Dd-mm-YYyy 
            string[] dateArr = _dateFormat.ToLower().Split(separator); 

            dateAutomationElement.Focus();
            Mouse.Click(new Point(
                dateAutomationElement.BoundingRectangle.X+5,
                dateAutomationElement.BoundingRectangle.Y+10));
            
            string formatSymbol = "";
            for (int i = 0; i < dateArr.Length;i++)     
            {
                formatSymbol = dateArr[i] == "mm" ? "MM" : dateArr[i];

                Keyboard.Type(dateTime.ToString(formatSymbol));
                Thread.Sleep(100);
                if (i != dateArr.Length - 1)
                {
                    Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
                }
            }
        }

        public void LoginAndGoToOverdueList(string id)
        {
            AutomationElement input = ReferenceToInputInLogin();
            input.DoubleClick();
            Keyboard.Type(id.ToString());

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);
            Thread.Sleep(100);

            Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.F4);
            Thread.Sleep(500);
            MaximizeOverdueListWindow();
        }

        public void MakeScreenshot()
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

        public void SaveDataFromImage(int accountId)
        {

            OverdueOnly overdueOnly = GetDataFromParsedImage(accountId);
            _overdueList.OverdueOnly.Add(overdueOnly);
        }

        public void SendImageToParser()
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
            process.WaitForExit();
        }

        public void SaveData()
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

                double fullAmountFromOverdueList = deserializer.OverdueAmountInterests.Sum();

                OverdueOnly result = null;

                try
                {


                    result = new OverdueOnly()
                    {
                        UserId = accountId,
                        IsFullAmountValid = fullAmountFromOverdueList == _fullAmountFromOverdueList,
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
                }
                catch(ArgumentException ex)
                {
                    return new OverdueOnly()
                    {
                        UserId = accountId,
                        Results = null,
                        IsSuccess = false,
                        ErrorMessage = $"Invalid count of elements from image parser! ({Path.Combine(AppConfig.PARSED_IMAGE_PATH, $"result_{_dateRecentImage}.json")}) " + ex.Message
                    };
                }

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

        public void SetFullAmountFromOverdueList()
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
            AutomationElement fullAmountPane = _locator.FindChildAt(
                tableAmountPane,
                1,
                OverdueElement.Pane,
                out foundElement
                );

            AutomationElement fullAmountInput = _locator.FindChildAt(
                fullAmountPane,
                3,
                OverdueElement.Edit,
                out foundElement
                );

            string raw = fullAmountInput.Patterns.Value.Pattern.Value.Value;

            // digits, minus, dot and comma
            string cleaned = Regex.Replace(raw, @"[^\d,.-]", "");

            cleaned = cleaned.Replace(" ", "").Replace(",", ".");

            double fullAmount = double.Parse(cleaned, CultureInfo.InvariantCulture);
            _fullAmountFromOverdueList = fullAmount;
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