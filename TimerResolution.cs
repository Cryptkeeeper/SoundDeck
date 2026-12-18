// Asks Windows for a 1 ms system timer for as long as SoundDeck runs. The audio loops (Mic Mix, Hear yourself) wake up
// with Thread.Sleep(5); at the default 15.6 ms timer tick that really means 15-16 ms, so mic sound reached the cable in
// uneven bursts and the loops had much less slack against the 40 ms target. Windows 11 also ignores a program's timer
// request while it has no visible window (SoundDeck lives in the tray), unless the program opts out of that.

using System;
using System.Runtime.InteropServices;

namespace SoundDeck
{
    static class TimerResolution
    {
        [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
        [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);
        [DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetProcessInformation(IntPtr process, int infoClass, ref PowerThrottling info, int size);

        [StructLayout(LayoutKind.Sequential)]
        struct PowerThrottling { public uint Version, ControlMask, StateMask; }

        const int ProcessPowerThrottling = 4;
        const uint IgnoreTimerResolution = 0x4;

        static bool on;
        public static bool Active { get { return on; } }

        // Safe to call more than once. Never throws (older Windows simply keeps the default tick).
        public static void Begin()
        {
            if (on) return;
            try
            {
                // Windows 11: keep honouring the timer request when the window is hidden or minimized.
                var t = new PowerThrottling { Version = 1, ControlMask = IgnoreTimerResolution, StateMask = 0 };
                SetProcessInformation(GetCurrentProcess(), ProcessPowerThrottling, ref t, Marshal.SizeOf(typeof(PowerThrottling)));
            }
            catch { }
            try { on = timeBeginPeriod(1) == 0; } catch { }
        }

        public static void End()
        {
            if (!on) return;
            on = false;
            try { timeEndPeriod(1); } catch { }
        }
    }
}
