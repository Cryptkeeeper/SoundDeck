// Noise gate + compressor for the mic, run inside SoundDeck after noise removal.
// Settings are shared (VoiceDynamics); each audio stream has its own Dynamics state.

using System;

namespace SoundDeck
{
    static class VoiceDynamics
    {
        public static volatile bool GateOn, CompOn;
        public static volatile float GateThresholdDb = -50f;  // below this the mic is silenced
        public static volatile float GateReleaseMs = 200f;    // how fast it closes after you stop talking
        public static volatile float CompThresholdDb = -20f;  // above this, loud sounds get turned down
        public static volatile float CompRatio = 4f;          // 4 = every 4 dB over the threshold becomes 1 dB
        public static volatile float CompMakeupDb = 6f;       // boost after compressing, so you're not quieter overall

        // Live readouts from the chat-mic stream, for the Microphone page.
        public static volatile bool GateOpen = true;
        public static volatile float GainReductionDb;
    }

    class Dynamics
    {
        const float Rate = MixFormat.Rate;
        float gateEnv, gateGain = 1f, compEnv, compGainDb;
        int holdLeft;
        readonly bool report;

        // Peak limiter after the compressor. The compressor's 8 ms attack lets the start of a loud sound through at
        // full level and the makeup gain then lifts it, so a plosive or a loud word used to hit the hard clip at 0 dBFS
        // (harsh crackle). The limiter looks 1 ms ahead and turns the gain down just in time instead; the hard clip
        // below stays only as a last safety net. It adds 1 ms of delay, and only while the compressor is on.
        const int LimLook = 48;                   // 1 ms lookahead at 48 kHz
        const float LimCeiling = 0.95f;           // -0.45 dBFS
        static readonly float limAtk = (float)Math.Exp(-1.0 / (Rate * 0.00025)); // gain falls in ~0.25 ms
        static readonly float limRel = (float)Math.Exp(-1.0 / (Rate * 0.08));    // and recovers over ~80 ms
        readonly float[] limAudio = new float[LimLook * 2];       // the audio, delayed by the lookahead
        readonly float[] limNeed = new float[LimLook + 1];        // gain each of the last LimLook+1 sounds needs
        int limAudioPos, limNeedPos;
        float limGain = 1f;
        bool limWasOn;

        void LimiterReset()
        {
            Array.Clear(limAudio, 0, limAudio.Length);
            for (int i = 0; i < limNeed.Length; i++) limNeed[i] = 1f;
            limAudioPos = limNeedPos = 0; limGain = 1f;
        }

        // One stereo frame in, the frame from 1 ms ago out, with the gain already low enough for whatever is coming.
        void Limit(ref float l, ref float r)
        {
            float pk = Math.Max(Math.Abs(l), Math.Abs(r));
            limNeed[limNeedPos] = pk > LimCeiling ? LimCeiling / pk : 1f;
            if (++limNeedPos == limNeed.Length) limNeedPos = 0;
            float need = 1f;
            for (int i = 0; i < limNeed.Length; i++) if (limNeed[i] < need) need = limNeed[i];
            limGain = need < limGain ? need + (limGain - need) * limAtk : limGain + (need - limGain) * (1f - limRel);

            int a = limAudioPos * 2;
            float outL = limAudio[a], outR = limAudio[a + 1];
            limAudio[a] = l; limAudio[a + 1] = r;
            if (++limAudioPos == LimLook) limAudioPos = 0;
            l = outL * limGain; r = outR * limGain;
        }

        // report: this stream updates the live readouts (only the chat mic does, so they don't flicker).
        public Dynamics(bool report) { this.report = report; }

        static float Coef(float ms) { return (float)Math.Exp(-1.0 / (Rate * ms / 1000.0)); }
        static float Db(float lin) { return lin <= 1e-9f ? -180f : (float)(20 * Math.Log10(lin)); }
        static float Lin(float db) { return (float)Math.Pow(10, db / 20.0); }

        public void Process(float[] buf, int frames)
        {
            bool gate = VoiceDynamics.GateOn, comp = VoiceDynamics.CompOn;
            if (comp != limWasOn) { limWasOn = comp; LimiterReset(); } // a fresh start whenever the compressor is switched
            if (!gate && !comp) { gateGain = 1f; compGainDb = 0f; if (report) { VoiceDynamics.GateOpen = true; VoiceDynamics.GainReductionDb = 0f; } return; }

            float openLin = Lin(VoiceDynamics.GateThresholdDb), closeLin = Lin(VoiceDynamics.GateThresholdDb - 4f); // 4 dB hysteresis
            // "Closes after" = time for the gate to fade 40 dB (practically silent), not just its time constant.
            float envRel = Coef(50f), gAtk = Coef(1.5f);
            float gRel = (float)Math.Exp(Math.Log(0.01) / (Rate * Math.Max(20f, VoiceDynamics.GateReleaseMs) / 1000.0));
            int hold = (int)(Rate * 0.08f); // stay open 80 ms after the level drops, so word endings aren't cut
            float cThr = VoiceDynamics.CompThresholdDb, ratio = Math.Max(1f, VoiceDynamics.CompRatio), makeup = VoiceDynamics.CompMakeupDb;
            float cAtk = Coef(8f), cRel = Coef(150f);
            float maxGr = 0f;
            bool open = gateGain > 0.5f;

            for (int i = 0; i < frames; i++)
            {
                float l = buf[i * 2], r = buf[i * 2 + 1];
                float a = Math.Max(Math.Abs(l), Math.Abs(r));
                float g = 1f;

                if (gate)
                {
                    gateEnv = a > gateEnv ? a : gateEnv * envRel;
                    bool wantOpen = gateEnv > openLin || (gateGain > 0.5f && gateEnv > closeLin);
                    if (wantOpen) holdLeft = hold;
                    else if (holdLeft > 0) { holdLeft--; wantOpen = true; }
                    float target = wantOpen ? 1f : 0f;
                    gateGain = target > gateGain ? target + (gateGain - target) * gAtk : target + (gateGain - target) * gRel;
                    g *= gateGain;
                    open = gateGain > 0.5f;
                }
                else gateGain = 1f;

                if (comp)
                {
                    float x = a * g;
                    compEnv = x > compEnv ? x + (compEnv - x) * cAtk : x + (compEnv - x) * cRel;
                    float lvl = Db(compEnv);
                    float want = lvl > cThr ? (cThr + (lvl - cThr) / ratio) - lvl : 0f; // negative = turn down
                    compGainDb = want < compGainDb ? want + (compGainDb - want) * cAtk : want + (compGainDb - want) * cRel;
                    if (-compGainDb > maxGr) maxGr = -compGainDb;
                    g *= Lin(compGainDb + makeup);
                }

                l *= g; r *= g;
                if (comp) Limit(ref l, ref r);
                buf[i * 2] = l > 1f ? 1f : l < -1f ? -1f : l;
                buf[i * 2 + 1] = r > 1f ? 1f : r < -1f ? -1f : r;
            }

            if (report) { VoiceDynamics.GateOpen = !gate || open; VoiceDynamics.GainReductionDb = comp ? maxGr : 0f; }
        }
    }
}
