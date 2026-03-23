using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ProcessTaskApp
{
    internal class ProcessManager
    {
        private readonly List<ManagedProcess> _processes = new();

        public void RunScenario()
        {
            Console.WriteLine("Створення 3 процесів...\n");

            
            _processes.Add(ProcessFactory.Create(1, 5));
            _processes.Add(ProcessFactory.Create(2, 15));
            _processes.Add(ProcessFactory.Create(3, 20));

            PrintAllStatuses();

            Console.WriteLine("\nОчікування до 10 секунд: чи завершиться хоч один процес...");

            bool anyExitedIn10Seconds = WaitForAnyExitWithin10Seconds();

            if (anyExitedIn10Seconds)
            {
                Console.WriteLine("\nХоч один процес завершився за 10 секунд.");
                Console.WriteLine("Завершуємо активні процеси з інтервалом 3 секунди у порядку зростання номерів...\n");

                TerminateActiveProcessesInOrder();
            }
            else
            {
                Console.WriteLine("\nЗа 10 секунд жоден процес не завершився.");
                Console.WriteLine("Завершуємо 2-й процес і чекаємо завершення інших...\n");

                KillSecondAndWaitOthers();
            }

            Console.WriteLine("\nФінальні стани:");
            PrintAllStatuses();
        }

        private bool WaitForAnyExitWithin10Seconds()
        {
            int totalChecks = 10;

            for (int i = 1; i <= totalChecks; i++)
            {
                Thread.Sleep(1000);

                Console.WriteLine($"\nМинуло {i} сек.");
                PrintAllStatuses();

                if (_processes.Any(p => p.IsExited))
                {
                    return true;
                }
            }

            return false;
        }

        private void TerminateActiveProcessesInOrder()
        {
            foreach (ManagedProcess process in _processes.OrderBy(p => p.Number))
            {
                if (!process.IsExited)
                {
                    Console.WriteLine($"Через 3 секунди буде завершено процес #{process.Number}...");
                    Thread.Sleep(3000);

                    Console.WriteLine($"Завершення процесу #{process.Number}");
                    process.Kill();

                    PrintAllStatuses();
                    Console.WriteLine();
                }
            }
        }

        private void KillSecondAndWaitOthers()
        {
            ManagedProcess? secondProcess = _processes.FirstOrDefault(p => p.Number == 2);

            if (secondProcess != null && !secondProcess.IsExited)
            {
                Console.WriteLine("Завершення процесу #2");
                secondProcess.Kill();
            }

            PrintAllStatuses();
            Console.WriteLine("\nОчікування завершення інших процесів...");

            foreach (ManagedProcess process in _processes.Where(p => p.Number != 2))
            {
                if (!process.IsExited)
                {
                    Console.WriteLine($"Очікуємо завершення процесу #{process.Number}...");
                    process.WaitForExit();
                    Console.WriteLine($"Процес #{process.Number} завершився.");
                }
            }
        }

        private void PrintAllStatuses()
        {
            foreach (ManagedProcess process in _processes.OrderBy(p => p.Number))
            {
                process.PrintStatus();
            }
        }
    }
}