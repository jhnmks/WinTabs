using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Win32;

namespace wintabs.Utilities
{
    internal sealed record AutostartUpdateResult(bool IsCurrent, bool? IsEnabled, Exception? Error);

    /// <summary>Serializes startup-setting writes and lets only the newest request update the UI.</summary>
    internal sealed class AutostartUpdateCoordinator(Func<bool, Task> apply, Func<bool> read)
    {
        private readonly SemaphoreSlim m_gate = new(1, 1);
        private int m_latestRequest;

        public async Task<AutostartUpdateResult> RequestAsync(bool enabled)
        {
            int request = Interlocked.Increment(ref m_latestRequest);
            await m_gate.WaitAsync();
            try
            {
                if (request != Volatile.Read(ref m_latestRequest))
                    return new(false, null, null);

                Exception? error = null;
                try
                {
                    await apply(enabled);
                }
                catch (Exception ex)
                {
                    error = ex;
                }

                bool? actual = null;
                try
                {
                    actual = read();
                }
                catch (Exception ex)
                {
                    error = error == null ? ex : new AggregateException(error, ex);
                }

                return new(request == Volatile.Read(ref m_latestRequest), actual, error);
            }
            finally
            {
                m_gate.Release();
            }
        }
    }

    /// <summary>
    /// Starts WinTabs at sign-in through the current user's Run registry key.
    /// </summary>
    internal static class Autostart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValue = "wintabs";

        public static Task<bool> IsEnabledAsync() => Task.FromResult(IsEnabled());

        public static bool IsEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunValue) is string;
        }

        public static Task<bool> EnableAsync()
        {
            if (Environment.ProcessPath is not string executable)
                return Task.FromResult(false);

            using (var key = Registry.CurrentUser.CreateSubKey(RunKey))
                key.SetValue(RunValue, $"\"{executable}\"", RegistryValueKind.String);
            return IsEnabledAsync();
        }

        public static async Task<bool> DisableAsync()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true))
                key?.DeleteValue(RunValue, throwOnMissingValue: false);
            return !await IsEnabledAsync();
        }
    }
}
