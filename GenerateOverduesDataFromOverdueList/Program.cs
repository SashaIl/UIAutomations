using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using System;
using System.Threading;
using GenerateOverduesDataFromOverdueList.Enums;
using GenerateOverduesDataFromOverdueList.CLasses;

namespace GenerateOverduesDataFromOverdueList
{
    internal class Program
    {

        //const int DATES_COUNT_TO_GENERATE = 5;
        //const int AMOUNTS_COUNT_TO_GENERATE = 5;

        static void Main(string[] args)
        {

            using (var automation = new UIA3Automation())
            {

                GenerateOverdueDataFromOverdueService service = new GenerateOverdueDataFromOverdueService(automation);

                //service.ChangeDate();

                service.Login( "10001");
            }
        }
    }
}
