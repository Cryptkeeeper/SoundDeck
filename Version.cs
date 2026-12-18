// Set by Installer\publish-update.ps1. Bump it there, not by hand.
using System.Reflection;

[assembly: AssemblyTitle("SoundDeck")]
[assembly: AssemblyProduct("SoundDeck")]
[assembly: AssemblyVersion("1.9.10.0")]
[assembly: AssemblyFileVersion("1.9.10.0")]

namespace SoundDeck
{
    static class AppVersion
    {
        public const string Value = "1.9.10";
        public const string Notes = "Fixed: with the compressor on, loud words and sudden loud sounds could crackle. A limiter now catches those peaks smoothly. It adds 1 ms of delay, and only while the compressor is on.|Improved: SoundDeck's audio loop was waking up about three times slower than intended on Windows, which could make your mic reach friends in uneven bursts. It now keeps a steady rhythm."; // shown in "What's new" after updating
    }
}
