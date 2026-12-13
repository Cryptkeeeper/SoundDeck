// Set by Installer\publish-update.ps1. Bump it there, not by hand.
using System.Reflection;

[assembly: AssemblyTitle("SoundDeck")]
[assembly: AssemblyProduct("SoundDeck")]
[assembly: AssemblyVersion("1.9.8.0")]
[assembly: AssemblyFileVersion("1.9.8.0")]

namespace SoundDeck
{
    static class AppVersion
    {
        public const string Value = "1.9.8";
        public const string Notes = "Fixed: when you stream your PC to a TV with Moonlight or Steam Remote Play, game and app sound now plays on the TV. Before, SoundDeck kept sending games to your PC's speakers, so the TV was silent.|Your normal outputs come back on their own when the stream ends."; // shown in "What's new" after updating
    }
}
