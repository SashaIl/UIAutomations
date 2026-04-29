using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateInterestDataFromInterestCalculator.Enums;
using GenerateInterestDataFromInterestCalculator.SerializableClasses;
using Newtonsoft.Json;

namespace GenerateInterestDataFromInterestCalculator
{
    internal class Program
    {

        const int DATES_COUNT_TO_GENERATE = 5;
        const int AMOUNTS_COUNT_TO_GENERATE = 5;

        static void Main(string[] args)
        {

            using (var automation = new UIA3Automation())
            {

                Locator locator = new Locator();
                locator.SetProcessId(automation.GetDesktop(), "Kalkulator odsetek");

                var mainWindow = locator.FindFirstDescendant(automation.GetDesktop(), InterestCalculatorElement.MainWindow, out InterestCalculatorElement foundElement);

                var mainPane = locator.FindFirstDescendant(
                    mainWindow,
                    InterestCalculatorElement.MainPane, out foundElement
                    );

                var inputPane = locator.FindChildAt(mainPane, 2, InterestCalculatorElement.Pane, out foundElement);
                var inputStartDate = locator.FindChildAt(inputPane, 1, InterestCalculatorElement.Pane, out foundElement);
                var inputEndDate = locator.FindChildAt(inputPane, 0, InterestCalculatorElement.Pane, out foundElement);
                var inputRoundingComboBox = locator.FindChildAt(inputPane, 0, InterestCalculatorElement.ComboBox, out foundElement);
                var inputAmount = locator.FindChildAt(inputPane, 0, InterestCalculatorElement.Edit, out foundElement);

                var resultPane = locator.FindChildAt(mainPane, 1, InterestCalculatorElement.Pane, out foundElement);
                var resultAmount = locator.FindChildAt(resultPane, 4, InterestCalculatorElement.Edit, out foundElement);

                OdsetkiRoot odsetkiRoot = new OdsetkiRoot();
                int odsetkiId = 0;

                decimal previousAmount = -1;

                int missedAttempts = 0;

                SelectComboBox(inputRoundingComboBox.AsComboBox(), 0);
                Random random = new Random();
                for (int dateIndex = 0; dateIndex < DATES_COUNT_TO_GENERATE; dateIndex++)
                {
                    DateTime startDate = DateTime.Today.AddDays(-random.Next(365*5));
                    DateTime endDate = startDate.AddDays(random.Next(0, 365*5)); // Ensure end date is after start date

                    InputDate(inputStartDate, startDate);
                    InputDate(inputEndDate, endDate);

                    for (int amountIndex = 0; amountIndex < AMOUNTS_COUNT_TO_GENERATE; amountIndex++)
                    {
                        // Random decimal number between 0 and 10000
                        decimal amount = (decimal)Math.Round((random.NextDouble() * 10000),2);

                        InputAmount(inputAmount, amount);
                        if(amountIndex == 0)
                            Thread.Sleep(3000);


                        decimal resultAmmountValue = -1;

                        for(int x = 0; x < 5; x++)
                        {
                            resultAmmountValue = ReadAmount(resultAmount);
                            if (resultAmmountValue != previousAmount && resultAmmountValue != -1)
                                break;

                            ++missedAttempts;
                            Thread.Sleep(500); // Wait for the input to be processed
                        }
                        previousAmount = resultAmmountValue;

                        odsetkiRoot.Results.Add(new OdsetkiResult()
                        {
                            IdResult = odsetkiId++,
                            IdSlownikOdsetek = 1, // Assuming a static value for the dictionary ID
                            DataPocz = startDate,
                            DataKon = endDate,
                            Kwota = amount,
                            ZaokroglenieOdsetki = 0.01,
                            Odsetki = resultAmmountValue
                        });

                    }
                }
                string json = JsonConvert.SerializeObject(odsetkiRoot, Formatting.Indented);
                // Save to file
                File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) ,"odsetki.json"), json);

                Console.WriteLine("Missed attempts: " + missedAttempts);

            }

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

        private static void SelectComboBox(ComboBox comboBox, int index)
        {
            comboBox.Expand();
            comboBox.Select(index);
        }

        private static void InputAmount(AutomationElement amountAutomationElement, decimal amount)
        {
            amountAutomationElement.AsTextBox().Text = string.Empty; // Clear the existing text
            amountAutomationElement.Focus();
            Keyboard.Type(amount.ToString());
            //Keyboard.Press(FlaUI.Core.WindowsAPI.VirtualKeyShort.ENTER);

            var x = amountAutomationElement.BoundingRectangle.Right;
            var y = amountAutomationElement.BoundingRectangle.Center().Y;
            Point point = new Point(x + 10, y);

            Mouse.Click(point, MouseButton.Left);

            //Thread.Sleep(2000); // Wait for the input to be processed
        }

        private static decimal ReadAmount(AutomationElement automationElement)
        {
            var value = automationElement.AsTextBox().Text;
            value = new string(value.Where(c => char.IsDigit(c) || c == ',' || c == '.' || c == '-').ToArray());
            var culture = new CultureInfo("pl-PL");
            return decimal.Parse(value, NumberStyles.Currency, culture);
        }
    }
}