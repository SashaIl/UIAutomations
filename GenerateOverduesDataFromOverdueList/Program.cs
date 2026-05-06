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


        static void Main(string[] args)
        {

            using (var automation = new UIA3Automation())
            {

                GenerateOverdueDataFromOverdueService service = new GenerateOverdueDataFromOverdueService(automation);

                service.LoginAndGoToOverdueList("10001");
                service.ChangeDate();
                service.MakeScreenshot();

            }
        }
    }
}
