using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using GenerateInterestDataFromInterestCalculator.Classes;
using GenerateOverduesDataFromOverdueList.Classes;
using GenerateOverduesDataFromOverdueList.CLasses;
using GenerateOverduesDataFromOverdueList.Enums;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList
{
    internal class Program
    {


        static async Task Main(string[] args)
        {

            var conf = new ConfigurationBuilder()
                .SetBasePath(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).FullName)
                .AddJsonFile("config.json")
                .Build();

            FileSystemChecker checker = new FileSystemChecker();

            if (!checker.IsImageParserExists())
            {
                Console.WriteLine("Image parser (app.exe) does not exists");
                Environment.Exit(0);
            }

            checker.CreateFoldersIfNotExist();

            using (var automation = new UIA3Automation())
            {

                OverdueService service = new OverdueService(
                    automation, conf);

                ActionsWithDb actionsWithDb = new ActionsWithDb(conf);
                List<int> accountIds = new List<int>();


                // 1 - select all accounts
                // 2 - select a range of account ids
                int selectingAccIds = 0;

                while(true)
                {
                    try
                    {
                        Console.WriteLine("Z jakich kont chcesz korzystać?");
                        Console.Write("1 - Wszystkie znajdujące się w bazie danych\n2 - Wybrany przedział\n- ");
                        selectingAccIds = Int32.Parse(Console.ReadLine());

                        if(selectingAccIds != 1 && selectingAccIds != 2) { continue; }
                        else { break; }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                        continue;
                    }
                }


                if(selectingAccIds == 1)
                {
                    accountIds = actionsWithDb.userIds;
                }
                else if(selectingAccIds == 2)
                {
                    int startRange, endRange;
                    while (true)
                    {
                        try
                        {
                            Console.Write("\nWprowadź początek przedziału:  ");
                            startRange = Int32.Parse(Console.ReadLine());

                            Console.Write("Wprowadź koniec przedziału:  ");
                            endRange = Int32.Parse(Console.ReadLine());

                            if (startRange > endRange)
                            {
                                Console.WriteLine("Początek nie może być większy niż koniec!");
                                continue;
                            }
                            else 
                            {
                                for(int i = startRange; i <= endRange; i++)
                                {
                                    accountIds.Add(i);
                                }
                                break; 
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                            continue;
                        }
                    }
                }

                Console.Write("Wprowadź ile razy losować date: ");
                int countOfChangingDate = Int32.Parse(Console.ReadLine());

                List<Task> tasks = new List<Task>();
                SemaphoreSlim semaphore = new SemaphoreSlim(1,10);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                string now;

                foreach (int id in accountIds)
                {
                    now = DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff");
                    try
                    {
                        if (!actionsWithDb.IsAccountExists(id))
                        {
                            service.AddNonExistedAccount(id);
                            continue;
                        }

                        service.LoginAndGoToOverdueList(id.ToString());
                        for (int i = 0; i < countOfChangingDate; i++)
                        {

                            service.ChangeDate();
                            service.MakeScreenshot(now);

                            await semaphore.WaitAsync();
                            // do it because it is another thread and window where this info is located can be changed by main thread
                            service.SetFullAmountFromOverdueList();

                            tasks.Add(Task.Run(() =>
                            {
                                try
                                {
                                    service.SaveDataFromImage(id, now);
                                }
                                finally
                                {
                                    semaphore.Release();
                                }

                            }));
                        }
                        service.CloseOverdueListWindow();
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Otwórz okno wyboru konta! {ex.Message}");
                        Environment.Exit(0);
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }

                await Task.WhenAll(tasks);

                now = DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff");
                service.SaveData(now);

                stopwatch.Stop();
                Console.WriteLine(stopwatch.ElapsedMilliseconds + "ms");
            }
        }
    }
}
