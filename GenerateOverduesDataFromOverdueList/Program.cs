using FlaUI.UIA3;
using GenerateOverduesDataFromOverdueList.Classes;
using GenerateOverduesDataFromOverdueList.CLasses;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UIAutomationCore.Exceptions;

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

                // save data when the program is closed by user with ctrl+c
                Console.CancelKeyPress += (object s, ConsoleCancelEventArgs e) =>
                {
                    string dateNow = DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff");
                    service.SaveData(dateNow);
                };

                ActionsWithDb actionsWithDb = new ActionsWithDb(conf);
                List<int> accountIds = new List<int>();

                int systemId = 0;

                Program.Input(ref systemId, "Wprowadż id systemu: ");

                // set system id for future use in methods of ActionsWithDb class and get user ids from database
                actionsWithDb.SetSystemId(systemId);

                // set user ids from database to field in ActionsWithDb class, because it will be used more than once and it is better to get it once than every time when we need it
                actionsWithDb.SetUserIds();


                // 1 - select all accounts
                // 2 - select a range of account ids
                int selectingAccIds = 0;

                while(true)
                {
                    Program.Input(ref selectingAccIds, "Z jakich kont chcesz korzystać?\n1 - Wszystkie znajdujące się w bazie danych\n2 - Wybrany przedział\n- ");

                    if (selectingAccIds != 1 && selectingAccIds != 2) { continue; }
                    else { break; }
                }



                if(selectingAccIds == 1)
                {
                    accountIds = actionsWithDb.userIds;
                }
                else if(selectingAccIds == 2)
                {
                    int startRange = 0, endRange = 0;
                    while (true)
                    {
                        try
                        {
                            Program.Input(ref startRange, "Wprowadź początek przedziału:  ");

                            Program.Input(ref endRange, "Wprowadź koniec przedziału:  ");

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

                int countOfChangingDate = 0;

                Program.Input(ref countOfChangingDate, "Ile razy chcesz zmienić datę: ");

                List<Task> tasks = new List<Task>();
                SemaphoreSlim semaphore = new SemaphoreSlim(1,10);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();


                

                foreach (int id in accountIds)
                {

                    try
                    {
                        if (!actionsWithDb.IsAccountExists(id))
                        {
                            service.AddNonExistedAccount(id);
                            continue;
                        }

                        //if(actionsWithDb.IsAccountEmpty(id, systemId))
                        //{
                        //    service.AddNonExistedAccount(id, "The account is empty");
                        //    continue;
                        //}

                        service.LoginAndGoToOverdueList(id.ToString());
                        for (int i = 0; i < countOfChangingDate; i++)
                        {
                            string dateNow = DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff");

                            service.ChangeDate();
                            service.MakeScreenshot(dateNow);

                            await semaphore.WaitAsync();

                            // do it because it is another thread and window where this info is located can be changed by main thread
                            service.SetFullAmountFromOverdueList();

                            tasks.Add(Task.Run(() =>
                            {
                                try
                                {
                                    service.SaveDataFromImage(id, dateNow);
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
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }

                await Task.WhenAll(tasks);

                string now = DateTime.Now.ToString("yyyyMMdd_HHmmss_ffff");
                service.SaveData(now);

                stopwatch.Stop();
                Console.WriteLine(stopwatch.ElapsedMilliseconds + "ms");
            }
        }


        static void Input<T>(ref T value, string prompt) where T : IConvertible
        {
            var type = typeof(T);
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    value = (T)Convert.ChangeType(Console.ReadLine(), type);

                    break;
                }
                catch (FormatException fe)
                {
                    Console.WriteLine("Niepoprawny format! Spróbuj ponownie.");
                }
                catch (OverflowException oe)
                {
                    Console.WriteLine("Wprowadzona liczba jest zbyt duża lub zbyt mała! Spróbuj ponownie.");
                }
                catch (InvalidCastException ice)
                {
                    Console.WriteLine("Nie można przekonwertować wprowadzonej wartości! Spróbuj ponownie.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Spróbuj ponownie!");
                }
            }
        }
    }
}
