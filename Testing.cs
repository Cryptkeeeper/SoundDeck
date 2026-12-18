// TEMPORARY: the "Testing" page. A checklist of things that need trying on real setups
// (GoXLR, Stream Deck, real voices), with Works / Broken / Skip per item and a "Copy results" button.
// To remove it later: delete this file, take it out of build.bat, and drop "Testing" from the nav and BuildTesting().

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SoundDeck
{
    partial class MainForm
    {
        class TestItem
        {
            public string Area, Id, Since, Title, How;
            public Button Ok, Bad, Skip;
            public TextBox Note;
            public TestItem(string area, string id, string since, string title, string how) { Area = area; Id = id; Since = since; Title = title; How = how; }
        }

        // Since = the version the feature was added or last changed. A result from an older version doesn't count.
        static readonly TestItem[] TestItems =
        {
            new TestItem("Voice effects", "fx.each", "1.8.0", "Try each voice effect", "Turn on Mic Mix and Hear yourself, then pick each effect on the Effects page and talk. Each should sound clean, with no crackles or sudden loud bits."),
            new TestItem("Voice effects", "fx.friends", "1.8.0", "Friends hear the effect", "Ask someone in Harmony: they should hear the effect while it's on, and your normal voice when it's off."),
            new TestItem("Voice effects", "fx.strength", "1.8.0", "Strength slider", "Move Strength while talking. The effect should get stronger or weaker smoothly."),
            new TestItem("Voice effects", "fx.hotkey", "1.8.0", "Effect hotkey", "Pick a hotkey on the Effects page and press it while a game is focused. The effect should switch on and off."),

            new TestItem("Bleep", "bleep.key", "1.8.0", "Bleep key", "Pick a bleep key and hold it while talking. Friends should hear a beep instead of your voice, and your voice again as soon as you let go."),
            new TestItem("Bleep", "bleep.game", "1.8.0", "Bleep in a game", "Hold the bleep key while a full-screen game is focused. It should still bleep."),
            new TestItem("Bleep", "bleep.stream", "1.8.0", "Bleep on stream", "Record or stream a few seconds while bleeping. The beep should be on the stream too."),

            new TestItem("Microphone", "mic.gate", "1.8.4", "Gate", "On the Microphone page, turn on the gate. When you're quiet, background noise should cut out. When you talk, the start of your words shouldn't be cut off."),
            new TestItem("Microphone", "mic.comp", "1.9.10", "Compressor", "Turn on the compressor, then talk quietly and then loudly, including a loud word or a sudden \"p\" or \"b\" sound close to the mic. Friends should hear a more even volume, with no crackling or distortion on the loud parts. (1.9.10 added a limiter that catches those peaks; tell us if loud words now sound squashed or pumpy.)"),
            new TestItem("Microphone", "mic.filters", "1.9.0", "Voice processing without Equalizer APO", "With Mic Mix on, tick and untick Clarity boost, Soften harsh \"s\" and Extra boost on the Microphone page while friends (or Hear yourself) listen. Each should change how you sound right away. If you used these before updating, you should sound the same as before, not doubled."),
            new TestItem("Microphone", "mic.follow", "1.9.2", "Mic follows your headset", "With Mic Mix on, unplug your headset (or its USB base station) and plug it into a different USB port. Within a few seconds the Microphone page should still show your headset mic (not Stereo Mix or another device), and friends should hear you again. Try it again after a restart too."),
            new TestItem("Microphone", "mic.musictag", "1.9.1", "MIC tag shows music in mic", "On the Mixer page, apps that can play in your mic (like Chrome in Media) have a MIC tag. It should be grey while \"Music in mic\" is off and turn pink as soon as you turn it on (hotkey, Stream Deck key or the Mic Mix page), and grey again when you turn it off."),
            new TestItem("Microphone", "mic.apps", "1.9.9", "Apps always reach the mic", "With Mic Mix on and Music in mic on, start the app you want friends to hear (music or a video) and let it play. Within a few seconds a friend should hear it in your mic, and the app's MIC tag on the Mixer page should be pink. If you close the app and open it again, it should come back by itself. Your own voice should never cut out while an app connects. Tell us if an app was ever missing or your voice glitched."),
            new TestItem("Microphone", "mic.noise", "1.9.6", "Noise removal and the Friends hear bar", "Open Noise and echo removal on the Microphone page. With Mic Mix on, sit quietly with some background sound (a fan, a video on your speakers): Your mic should move, but Friends hear should stay (nearly) empty. When you talk, both should move. Background should say Quiet, Some noise or Noisy, and the Mixer's Mic column should say whether noise removal is on (click it to come back here)."),
            new TestItem("Microphone", "mic.raw", "1.9.6", "Skip Windows' mic effects", "On the Microphone page, Skip Windows' mic effects (under Noise and echo removal) should be ticked and say Skipped while Mic Mix is on. Ask a friend how you sound: the same or better than before, with nothing choppy or cut off. If it's worse, untick it and tell us which mic you have."),
            new TestItem("Microphone", "mic.breath", "1.9.7", "Mute breathing and vape puffs", "Only if friends hear you breathe, sigh or vape: tick Mute breathing and vape puffs (under Noise and echo removal) with Mic Mix on. Breathe out or take a puff without talking: Friends hear should stay empty after the first moment, and the status should count it. Then talk normally, including words that start with \"s\", \"f\" or \"h\" and a laugh: friends should hear every word, with nothing cut off at the start or end. Tell us whether it helped."),
            new TestItem("Microphone", "mic.echo", "1.9.6", "Echo removal (beta)", "Only if friends hear your speakers, your game or themselves through your mic: tick Remove echo (beta), play the video or game the way you normally do, and stay quiet. After a few seconds the status should say Removing echo, and friends shouldn't hear it any more. Then talk over it: friends should hear you clearly, with nothing cut out. Tell us whether it helped."),
            new TestItem("Microphone", "mic.hear", "1.7.0", "Hear yourself", "Turn on Hear yourself. You should hear your mic in your headset with very little delay."),
            new TestItem("Microphone", "mic.ptt", "1.7.0", "Push-to-talk", "Set a push-to-talk key. Friends should only hear you while it's held, including while a game is focused."),

            new TestItem("Streaming", "mon.stream", "1.8.0", "Listen to your stream", "On the Streaming page, turn on Listen with \"What your stream hears\". You should hear your stream's mix in your headset."),
            new TestItem("Streaming", "mon.discord", "1.8.0", "Listen to what Harmony hears", "Switch Listen to \"What Harmony hears\". You should hear what your friends hear from you."),
            new TestItem("Streaming", "mon.voice", "1.8.0", "Include my voice", "Tick \"Include my voice\" while listening. You should hear yourself, slightly late."),

            new TestItem("Stream Deck", "sd.update", "1.8.0", "New keys showed up", "In the Stream Deck app, the SoundDeck list should have Voice effect, Bleep and Listen to stream, without reinstalling anything."),
            new TestItem("Stream Deck", "sd.fx", "1.8.0", "Voice effect key", "Press it: the effect turns on and the key lights up. Press again to turn it off."),
            new TestItem("Stream Deck", "sd.bleep", "1.8.0", "Bleep key", "Hold it while talking: you should be bleeped until you let go."),
            new TestItem("Stream Deck", "sd.mon", "1.8.0", "Listen to stream key", "Press it: Listen turns on (the key changes) and you hear your stream. Press again to stop."),
            new TestItem("Stream Deck", "sd.install", "1.8.9", "Add the plugin from Setup", "Only if SoundDeck's keys aren't in the Stream Deck app yet: on the Setup page, click Install next to Stream Deck plugin. The Stream Deck app should close, reopen and list SoundDeck's keys."),
            new TestItem("Stream Deck", "sd.old", "1.7.0", "Older keys still work", "Volume dials, mute, output and profile keys still do what they did before."),

            new TestItem("GoXLR", "gox.install", "1.8.6", "Add GoXLR control", "Close TC-Helicon's GoXLR App, then on the Settings page click Add GoXLR control. Windows should ask permission once, with no other setup windows, and it should say Connected within a minute."),
            new TestItem("GoXLR", "gox.auto", "1.8.6", "Starts by itself", "Restart the PC (or quit GoXLR Utility from its tray icon and reopen SoundDeck). SoundDeck should connect to the GoXLR again on its own."),
            new TestItem("GoXLR", "gox.setup", "1.7.0", "Set up GoXLR", "On the Settings page, click Set up GoXLR. SoundDeck's channels should go to the GoXLR's channels."),
            new TestItem("GoXLR", "gox.faders", "1.7.0", "Faders and mute buttons", "With GoXLR Utility running, moving a GoXLR fader or mute button should change the SoundDeck channel, and the other way around."),

            new TestItem("Setup and updates", "setup.page", "1.9.3", "Setup page", "Open Setup (Settings > Open Setup if it's not in the side menu). Each step should show the right tick or warning for your PC, and its button should do what it says. Steps you finish elsewhere should tick off within a second or two. Once every needed step is done, Setup should leave the side menu when you go to another page; if one comes undone, \"Finish setup\" should come back within about 10 seconds."),
            new TestItem("Setup and updates", "setup.fresh", "1.9.0", "Fresh setup", "Run SoundDeck-Setup.exe on a PC that doesn't have SoundDeck. It should finish and start SoundDeck, even if it asks you to restart part way. Noise removal should install without downloading anything, and Equalizer should be unticked."),
            new TestItem("Setup and updates", "setup.extras", "1.9.0", "Missing extras install", "Settings > Check for updates. If noise removal, VB-CABLE or GoXLR Utility is missing, it should offer to install it (not Equalizer APO any more). Install one: Windows should ask permission and it should finish without an error."),
            new TestItem("Setup and updates", "setup.micback", "1.8.9", "Mic comes back when SoundDeck closes", "With step 4 on the Setup page done, join a call and quit SoundDeck from its tray icon. Friends should still hear you (your normal mic). Open SoundDeck again: within a few seconds they should hear you through SoundDeck."),
            new TestItem("Setup and updates", "upd.auto", "1.8.4", "Updated by itself", "This version arrived through the update check, and the What's new window showed afterwards."),
            new TestItem("Setup and updates", "upd.whatsnew", "1.9.4", "What's new lists what you missed", "If you skipped an update (for example you were on 1.9.2 and got 1.9.4), the What's new window should list each version since the one you had, newest first, each with its own notes. If you didn't skip one, it should show just this version, one note per line."),
            new TestItem("Setup and updates", "upd.hotkeys", "1.8.4", "Hotkeys kept", "Hotkeys you had set before updating still work."),

            new TestItem("Everything else", "out.follow", "1.9.5", "Outputs and EQ follow your headset", "Plug your headset (or its USB base station) into a different USB port. Within a few seconds each Mixer channel should still play through it (not say Unplugged), Hear yourself should still play in it, and the Equalizer page should still show your EQ for it. If the Equalizer page says Equalizer APO isn't set up on the device, Set up this device should open Equalizer APO's window."),
            new TestItem("Everything else", "gen.look", "1.9.3", "Everything looks right", "Click through every page at your normal window size, and open and close each section on the Microphone page (it should remember which are open). Nothing should be cut off, overlapping or hard to read, and the GoXLR part of Settings should only show with a GoXLR plugged in."),
            new TestItem("Everything else", "gen.crash", "1.7.0", "No crashes or freezes", "Use SoundDeck normally for a day. It shouldn't crash, freeze, or make your audio stutter."),
        };

        Label testProgress, testCopied;
        static readonly Color TestBad = Color.FromArgb(232, 72, 72);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")] static extern IntPtr SendCue(IntPtr h, int msg, IntPtr w, string l);

        void BuildTesting()
        {
            var p = NewPage("Testing", "Help test", "Things that need trying on real setups. Mark each one, add a note if something's off, then copy the results and send them over. Skip anything you don't have (like a GoXLR).");

            testProgress = Lbl(p, "", 25, 96, 10f, true, Fg);
            var copy = Btn(p, "Copy results", 700, 88, 150, 34);
            copy.BackColor = Accent; copy.ForeColor = Color.White;
            copy.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            copy.Click += (s, e) =>
            {
                try { Clipboard.SetText(TestReport()); testCopied.Text = "Copied. Paste it in a message."; testCopied.ForeColor = Good; }
                catch { testCopied.Text = "Couldn't copy. Try again."; testCopied.ForeColor = Warn; }
            };
            var clear = Btn(p, "Start over", 860, 88, 110, 34);
            clear.Click += (s, e) =>
            {
                if (MessageBox.Show(this, "Clear all your test results and notes?", "SoundDeck", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                foreach (var t in TestItems) { Settings.Remove("test." + t.Id); Settings.Remove("test." + t.Id + ".note"); t.Note.Text = ""; ShowTest(t); }
                TestChanged();
            };
            testCopied = Lbl(p, "", 980, 96, 9f, false, Dim);

            int y = 140;
            string area = null;
            foreach (var t in TestItems)
            {
                var it = t;
                if (t.Area != area)
                {
                    area = t.Area;
                    y += 14;
                    Lbl(p, area, 22, y, 12f, true, Fg);
                    y += 34;
                }
                Lbl(p, t.Title, 25, y, 10f, true, Fg);
                var how = Lbl(p, t.How, 25, y + 22, 9f, false, Dim);
                how.MaximumSize = new Size(640, 0);
                int textH = 22 + TextRenderer.MeasureText(t.How, how.Font, new Size(640, 0), TextFormatFlags.WordBreak).Height;

                t.Ok = Btn(p, "Works", 700, y, 76, 30);
                t.Bad = Btn(p, "Broken", 782, y, 76, 30);
                t.Skip = Btn(p, "Skip", 864, y, 60, 30);
                t.Ok.Click += (s, e) => SetTest(it, "ok");
                t.Bad.Click += (s, e) => SetTest(it, "bad");
                t.Skip.Click += (s, e) => SetTest(it, "skip");

                t.Note = new TextBox { Left = 940, Top = y + 2, Width = 220, BackColor = Card2, ForeColor = Fg, BorderStyle = BorderStyle.FixedSingle };
                t.Note.Text = TestResult(t) != null ? Settings.Get("test." + t.Id + ".note", "") : "";
                t.Note.HandleCreated += (s, e) => SendCue(it.Note.Handle, 0x1501, (IntPtr)1, "Note (what went wrong?)");
                t.Note.TextChanged += (s, e) =>
                {
                    string n = it.Note.Text.Trim();
                    if (n.Length == 0) Settings.Remove("test." + it.Id + ".note"); else Settings.Set("test." + it.Id + ".note", n);
                    // Writing a note about a problem counts as trying it.
                    if (n.Length > 0 && TestResult(it) == null) SetTest(it, "bad"); else TestChanged();
                };
                p.Controls.Add(t.Note);
                ShowTest(t);

                y += Math.Max(textH, 36) + 18;
            }
            new Panel { Parent = p, Left = 0, Top = y, Width = 10, Height = 24, BackColor = Bg }; // bottom padding when scrolling
            TestChanged();
        }

        // "ok", "bad", "skip", or null when not tried in a version that has the current feature.
        string TestResult(TestItem t)
        {
            string v = Settings.Get("test." + t.Id, null);
            if (v == null) return null;
            int bar = v.IndexOf('|');
            if (bar < 0) return null;
            Version at, since;
            if (!Version.TryParse(v.Substring(bar + 1), out at) || !Version.TryParse(t.Since, out since) || at < since) return null;
            return v.Substring(0, bar);
        }

        void SetTest(TestItem t, string r)
        {
            // Clicking the selected button again un-marks it.
            if (TestResult(t) == r) Settings.Remove("test." + t.Id);
            else Settings.Set("test." + t.Id, r + "|" + AppVersion.Value);
            ShowTest(t);
            TestChanged();
        }

        void ShowTest(TestItem t)
        {
            string r = TestResult(t);
            MarkTestButton(t.Ok, r == "ok", Good, Bg);
            MarkTestButton(t.Bad, r == "bad", TestBad, Color.White);
            MarkTestButton(t.Skip, r == "skip", Color.FromArgb(90, 96, 108), Color.White);
        }

        static void MarkTestButton(Button b, bool on, Color back, Color fore)
        {
            b.BackColor = on ? back : Card2;
            b.ForeColor = on ? fore : Dim;
            b.Font = new Font("Segoe UI", 9.5f, on ? FontStyle.Bold : FontStyle.Regular);
        }

        void TestChanged()
        {
            int done = 0, bad = 0;
            foreach (var t in TestItems)
            {
                string r = TestResult(t);
                if (r != null) done++;
                if (r == "bad") bad++;
            }
            testProgress.Text = done + " of " + TestItems.Length + " checked" + (bad > 0 ? ",  " + bad + " broken" : "");
            testProgress.ForeColor = bad > 0 ? TestBad : done == TestItems.Length ? Good : Fg;
            if (testCopied != null) testCopied.Text = "";
            // Also kept as a file next to the settings, so results on this PC can be read without copying.
            try { File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SoundDeck", "test-results.txt"), TestReport()); }
            catch { }
        }

        // Environment.OSVersion says 6.2 without an app manifest, so read the real build from the registry.
        static string WindowsName()
        {
            try
            {
                using (var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    int build; int.TryParse(Convert.ToString(k.GetValue("CurrentBuild")), out build);
                    string disp = Convert.ToString(k.GetValue("DisplayVersion"));
                    return "Windows " + (build >= 22000 ? "11" : "10") + (disp.Length > 0 ? " " + disp : "") + " (build " + build + ")";
                }
            }
            catch { return "Windows " + Environment.OSVersion.Version; }
        }

        string TestReport()
        {
            bool sd = File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Elgato\StreamDeck\StreamDeck.exe"));
            var sb = new StringBuilder();
            sb.AppendLine("SoundDeck test results");
            sb.AppendLine("Version " + AppVersion.Value + ", " + WindowsName() + ", GoXLR " + (HasGoXlr ? "yes" : "no") + ", Stream Deck " + (sd ? "yes" : "no"));
            var groups = new[] { "bad", "ok", "skip", null };
            var heads = new[] { "BROKEN", "Works", "Skipped", "Not tried yet" };
            for (int g = 0; g < groups.Length; g++)
            {
                var lines = new List<string>();
                foreach (var t in TestItems)
                {
                    if (TestResult(t) != groups[g]) continue;
                    string note = groups[g] == null ? "" : Settings.Get("test." + t.Id + ".note", "");
                    lines.Add("- " + t.Area + ": " + t.Title + (note.Length > 0 ? "  (" + note + ")" : ""));
                }
                if (lines.Count == 0) continue;
                sb.AppendLine();
                sb.AppendLine(heads[g] + " (" + lines.Count + ")");
                foreach (var l in lines) sb.AppendLine(l);
            }
            return sb.ToString();
        }
    }
}
