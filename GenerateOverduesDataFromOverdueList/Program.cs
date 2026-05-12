using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateOverduesDataFromOverdueList.CLasses;
using GenerateOverduesDataFromOverdueList.Enums;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading;

namespace GenerateOverduesDataFromOverdueList
{
    internal class Program
    {


        static void Main(string[] args)
        {

            var conf = new ConfigurationBuilder()
                .SetBasePath(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName)
                .AddJsonFile("overdue.json")
                .Build();

            using (var automation = new UIA3Automation())
            {

                GenerateOverdueDataFromOverdueService service = new GenerateOverdueDataFromOverdueService(
                    automation, conf);

                service.LoginAndGoToOverdueList("10001");
                service.ChangeDate();
                service.MakeScreenshot();

            }
        }
    }
}
