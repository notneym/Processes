using System;
using System.Diagnostics;

namespace ProcessTaskApp
{
    internal class ManagedProcess
    {
        public int Number { get; }
        public Process Process { get; }

        public ManagedProcess(int number, Process process)
        {
            Number = number;
            Process = process;
        }

        public bool IsExited
        {
            get
            {
                try
                {
                    return Process.HasExited;
                }
                catch
                {
                    return true;
                }
            }
        }

        public void PrintStatus()
        {
            string status = IsExited ? "ЗАВЕРШЕНИЙ" : "АКТИВНИЙ";
            Console.WriteLine($"Процес #{Number} | PID: {Process.Id} | Стан: {status}");
        }

        public void Kill()
        {
            if (!IsExited)
            {
                Process.Kill(true);
                Process.WaitForExit();
            }
        }

        public void WaitForExit()
        {
            if (!IsExited)
            {
                Process.WaitForExit();
            }
        }
    }
}