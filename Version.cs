// Set by Installer\publish-update.ps1. Bump it there, not by hand.
using System.Reflection;

[assembly: AssemblyTitle("SoundDeck")]
[assembly: AssemblyProduct("SoundDeck")]
[assembly: AssemblyVersion("1.9.12.0")]
[assembly: AssemblyFileVersion("1.9.12.0")]

namespace SoundDeck
{
    static class AppVersion
    {
        public const string Value = "1.9.12";
        public const string Notes = "Fixed: if Stream Deck closed or the plugin crashed while you were holding a push-to-talk or bleep key, the key could stay stuck on (a live mic for friends, or a mic that stayed muted). SoundDeck now lets go of it.|Fixed: a bad burst of audio from a driver or app can no longer upset noise removal or echo removal.|Fixed: if SoundDeck hit a repeating error, it could fill your screen with error boxes. It now shows one at most once a minute.|Improved: the \"sound was going into your mic\" notice no longer repeats every second."; // shown in "What's new" after updating
    }
}
