// Set by Installer\publish-update.ps1. Bump it there, not by hand.
using System.Reflection;

[assembly: AssemblyTitle("SoundDeck")]
[assembly: AssemblyProduct("SoundDeck")]
[assembly: AssemblyVersion("1.9.11.0")]
[assembly: AssemblyFileVersion("1.9.11.0")]

namespace SoundDeck
{
    static class AppVersion
    {
        public const string Value = "1.9.11";
        public const string Notes = "Fixed: if the Stream Deck plugin stopped responding, SoundDeck's window could freeze. SoundDeck now lets go of a stuck plugin, and the keys reconnect on their own.|Fixed: in rare cases a setting could fail to save, or SoundDeck could hit an error, when it was checking for updates while you changed settings.|Improved: updates can now replace files SoundDeck is using, and if an update can't be read, SoundDeck says what's wrong instead of showing a confusing message."; // shown in "What's new" after updating
    }
}
