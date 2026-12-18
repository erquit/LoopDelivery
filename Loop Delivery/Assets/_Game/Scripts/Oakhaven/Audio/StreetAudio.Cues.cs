using UnityEngine;

namespace Oakhaven
{
    public sealed partial class StreetAudio
    {
        void Play(Sound cue, float level = 1, float pan = 0, int variation = 0)
        {
            if (level <= 0) return;
            var track = mix.Get(cue);
            var src = accents[accentIndex++ % accents.Length];
            src.clip = track.clips[variation % track.clips.Length];
            src.panStereo = pan;
            src.pitch = 1 + Random.Range(-track.variation,track.variation);
            src.volume = Mathf.Clamp01(track.gain * level);
            src.Play();
            Played?.Invoke(cue,AudioSettings.dspTime);
        }

        static Sound Receipt(Parcel id) => id switch
        {
            Parcel.Valve => Sound.Valve,
            Parcel.Maps => Sound.Maps,
            Parcel.Wheel => Sound.Wheel,
            Parcel.Bearings => Sound.Bearings,
            Parcel.Reel => Sound.Reel,
            _ => Sound.Mystery
        };

        void Signature(Parcel parcel) => Play(Receipt(parcel),mix.signatures);

        // Separate voices let the bearings ring into the chord at any frame rate, even
        // while the dialogue freezes the game clock. The exact order is retained at dawn.
        void Schedule(int slot, Sound cue, double when)
        {
            var src = beats[slot];
            var recording = mix.Get(cue);
            src.Stop();
            src.clip = recording.clips[0];
            src.volume = recording.gain * mix.signatures;
            src.PlayScheduled(when);
            Played?.Invoke(cue,when);
        }

        void Rhythm(Parcel[] order, bool resolve)
        {
            double start = AudioSettings.dspTime + .075;
            for (int i = 0; i < 4; i++) Schedule(i,Receipt(order[i]),start + mix.beatSeconds[i]);
            double end = start + mix.resolutionSeconds;
            if (resolve) Schedule(4,Sound.DayTwo,end);
            quietUntil = end + (resolve ? 3.6 : 0);
        }

        void Page()
        {
            if (!cut && AudioSettings.dspTime > quietUntil) Play(Sound.Tap,mix.action);
        }

        void Cue(string message)
        {
            float gain = mix.action;
            switch (message)
            {
                case "rewind":
                    cut = true;
                    Play(Sound.Rewind,gain);
                    break;
                case "dawn":
                    cut = false;
                    break;
                case "midnight":
                    cut = true;
                    break;
                case "wednesday":
                    cut = false;
                    quietUntil = AudioSettings.dspTime + 2.15;
                    Play(Sound.FirstLight,mix.signatures);
                    break;
                case "paper": Play(Sound.OpenBook,gain); break;
                case "close": Play(Sound.CloseBook,gain); break;
                case "page": Play(Sound.Page,gain); break;
                case "talk": Play(Sound.Fabric,gain * .52f); break;
                case "oven": Play(Sound.Warning,gain); break;
                case "bell":
                    Play(Sound.BridgeBell,gain);
                    if (town.settings.BridgeRaised(story.Minute)) Play(Sound.BargeHorn,gain);
                    Play(town.settings.BridgeRaised(story.Minute) ? Sound.BridgeHinge : Sound.BridgeLock,gain);
                    break;
                case "hour": Play(Sound.ClockBell,gain); break;
                case "parcel": Play(Sound.Paper,gain); break;
                case "pen": Play(Sound.Ink,gain); break;
                case "board": Play(Sound.StepOff,gain); break;
                case "unlock": Play(Sound.Unlock,gain); break;
                case "keypad":
                    Play(Sound.Key,gain);
                    Play(Sound.Gate,gain);
                    break;
                case "spring": Play(Sound.Wind,gain); break;
                case "breaker": Play(Sound.Breaker,gain); break;
                case "seeds": Play(Sound.SeedPacket,gain); break;
                case "paint": Play(Sound.PaintTins,gain); break;
                case "tools": Play(Sound.ToolCase,gain); break;
                case "thermos": Play(Sound.Thermos,gain); break;
                case "cup": Play(Sound.Glass,gain); break;
            }
        }
    }
}
