using System;
using System.Diagnostics;

namespace ProcessMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                ListProcesses();
                Console.WriteLine("\n---------МЕНЮ---------\n1.Завершение процессов\n2.Запуск процесса\n3.Детали процесса\n4.Выход");
                Console.WriteLine();
                char key = Console.ReadKey().KeyChar;
                Console.WriteLine("\n");
                switch (key)
                {
                    case '1':
                        char choise = '0';
                        while (true)
                        {
                            if (choise != '0')
                            {
                                choise = '0';
                                break;
                            }
                            Console.WriteLine("\nВведите ID процесса, который необходимо завершить, или введите q для возврата в меню.");
                            string input = Console.ReadLine();
                            if (input.ToLower() == "q")
                            {
                                break;
                            }
                            if (int.TryParse(input, out int id))
                            {
                                Console.Clear();
                                Console.WriteLine("\n1.Мягкое завершение процесса\n2.Жёсткое завершение процесса\n3.Выход");
                                choise = Console.ReadKey().KeyChar;
                                    switch (choise)
                                    {
                                        case '1': CloseProcess(id); ListProcesses(); break;
                                        case '2': KillProcess(id); ListProcesses(); break;
                                        case '3': break;
                                        default: break;
                                    }
                                
                            }
                        }
                        break;

                    case '2':
                        while (true)
                        {
                            Console.WriteLine("\nВведите путь к исполняемому файлу приложения или введите q для возврата в меню");
                            string input = Console.ReadLine();
                            if (input.ToLower() == "q")
                            {
                                break;
                            }
                            else
                            {
                                StartProcess(input);
                            }
                        }
                        break;
                    case '3':
                        while (true)
                        {
                            Console.WriteLine("\nВведите ID процесса для вывода детальной информации, или введите q для возврата в меню.");
                            string input = Console.ReadLine();
                            if (input.ToLower() == "q")
                            {
                                break;
                            }
                            if (int.TryParse(input, out int id))
                            {
                                InspectProcess(id);
                                Console.WriteLine("\nНажмите любую клавишу для выхода");
                                Console.ReadKey();
                                break;
                            }
                        }
                        break;
                    case '4': return;
                    default: break;
                }
            }
            
        }

        //список процессов
        public static void ListProcesses()
        {
            Process[] Processes = Process.GetProcesses();
            try
            {
                Console.WriteLine("-------------------СПИСОК ПРОЦЕССОВ-------------------\n");
                Console.WriteLine("  ID  |   Имя   |   Время запуска   |  Приоритет");
                foreach (Process p in Processes)
                {
                    Console.WriteLine($"{p.Id.ToString()} | {p.ProcessName} | {p.StartTime} | {p.PriorityClass}\n");
                }

            }
            catch (System.ComponentModel.Win32Exception)
            {
                Console.WriteLine("Некоторые процессы невозможно отобразить - недостаточно прав");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            
        }

        //мягкое завершение процесса
        public static void CloseProcess(int p)
        {
            try
            {
                Process process = Process.GetProcessById(p);
                process.CloseMainWindow();
                Console.Clear();
                Console.WriteLine("Процесс успешно завершён\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        //ЖЁСТКОЕ завершение процесса
        public static void KillProcess(int p)
        {
            try
            {
                Process process = Process.GetProcessById(p);
                process.Kill();
                process.WaitForExit();
                Console.Clear();
                Console.WriteLine("Процесс успешно завершён\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        //запуск процесса
        public static void StartProcess(string path)
        {
            try
            {
                Process process = Process.Start(path);
                Console.Clear();
                Console.WriteLine($"Процесс успешно запущен, ID: {process.Id}\n");
                ListProcesses();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        //детальная информация о процессе
        public static void InspectProcess(int pid)
        {
            Console.Clear();
            Process process = Process.GetProcessById(pid);
            try
            {
                Console.WriteLine($"Процесс: {process.ProcessName},\nID: {pid},\nВремя запуска: {process.StartTime},\nПриоритет: {process.PriorityClass},\nВремя работы: {DateTime.Now - process.StartTime},\nИспользовано памяти (Мб): {process.WorkingSet64 / 1000000},\nКол-во потоков: {process.Threads.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            
        }
    }
}