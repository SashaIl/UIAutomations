using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateOverduesDataFromOverdueList.CLasses;
using GenerateOverduesDataFromOverdueList.Enums;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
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

                OverdueService service = new OverdueService(
                    automation, conf);


                ActionsWithDb actionsWithDb = new ActionsWithDb(conf);

                List<int> ids = actionsWithDb.GetUserIds();


                foreach(int id in ids)
                {
                    service.LoginAndGoToOverdueList(id.ToString());
                    service.ChangeDate();
                    service.DataRetrievalInOverdueWindow(id.ToString());
                    service.CloseOverdueListWindow();
                }
                service.SaveDataFromParser();
            }
        }
    }
}
