using System.Diagnostics;

namespace ProcessTaskApp
{
    internal static class ProcessFactory
    {
        public static ManagedProcess Create(int number, int lifetimeSeconds)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c ping 127.0.0.1 -n {lifetimeSeconds + 1} > nul",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process process = new Process
            {
                StartInfo = psi
            };

            process.Start();

            return new ManagedProcess(number, process);
        }
    }
}