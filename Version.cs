// Set by Installer\publish-update.ps1. Bump it there, not by hand.
using System.Reflection;

[assembly: AssemblyTitle("SoundDeck")]
[assembly: AssemblyProduct("SoundDeck")]
[assembly: AssemblyVersion("1.9.9.0")]
[assembly: AssemblyFileVersion("1.9.9.0")]

namespace SoundDeck
{
    static class AppVersion
    {
        public const string Value = "1.9.9";
        public const string Notes = "Fixed: if SoundDeck couldn't pick up an app's sound when it first tried (the app wasn't ready yet), that app's sound could stay out of your mic until something changed. SoundDeck now keeps trying.|Fixed: connecting to a slow app could make your mic cut out for a moment.|Fixed: if updating the Stream Deck plugin hit a problem, the update could show as failed and Stream Deck could be left closed. The plugin now updates safely and Stream Deck always comes back."; // shown in "What's new" after updating
    }
}
