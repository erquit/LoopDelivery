using System;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>
    /// Lives beside the session in Main. Exterior and interior scenes only describe acoustic
    /// locations, so adding a district does not add listeners or leave looping sources behind.
    /// </summary>
    [RequireComponent(typeof(DeliveryGame)), DefaultExecutionOrder(-5)]
    public sealed partial class StreetAudio : MonoBehaviour
    {
        public TownSoundtrack mix;
        public event Action<Sound,double> Played;
        public TownSoundtrack.District District { get; private set; }

        TownSession town;
        DeliveryGame story;
        MusicPlayer music;
        TownPoint focus, oven;
        AudioSource bed, detail, wheels, fire;
        readonly AudioSource[] accents = new AudioSource[10];
        readonly AudioSource[] beats = new AudioSource[5];
        int accentIndex;
        bool cut, predicting, tick, cycling, skating;
        double nextTick, quietUntil;
        Vector2 previous;
        const float ReferenceWalkingSpeed = 3.5f;
        float stepElapsed, lastMotion, roomLevel;
        int stoneIndex, woodIndex;
        string pinned;

        void Awake()
        {
            town = GetComponent<TownSession>();
            story = GetComponent<DeliveryGame>();
            music = MusicPlayer.EnsureInstance();
            music.SceneGain = 0;
            bed = Source("Room tone", true);
            detail = Source("Landmark", true);
            wheels = Source("Road", true);
            fire = Source("Oven", true);
            for (int i = 0; i < accents.Length; i++) accents[i] = Source("Action " + i);
            for (int i = 0; i < beats.Length; i++) beats[i] = Source("Receipt " + (i+1), false, 16);
            town.Entered += Enter;
            town.Leaving += Leave;
            story.Signed += Signature;
            story.Cue += Cue;
            story.Rhythm += Rhythm;
        }

        AudioSource Source(string label, bool loop = false, int priority = 128)
        {
            var obj = new GameObject(label);
            obj.transform.SetParent(transform,false);
            var src = obj.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0;
            src.loop = loop;
            src.priority = priority;
            src.volume = 0;
            return src;
        }

        void Start() => story.Talk.OnLineAdvanced += Page;
        void OnDestroy()
        {
            if (town)
            {
                town.Entered -= Enter;
                town.Leaving -= Leave;
            }
            if (story)
            {
                story.Signed -= Signature;
                story.Cue -= Cue;
                story.Rhythm -= Rhythm;
                if (story.Talk) story.Talk.OnLineAdvanced -= Page;
            }
            if (music) music.SceneGain = 1;
        }

        void Leave(string destination)
        {
            wheels.Stop();
            wheels.volume = 0;
            if (cut || story.Run.Part == DayPart.Closing) return;
            if (town.Zone.interior) Play(Sound.DoorOut);
            else if (destination.EndsWith("Interior", StringComparison.Ordinal) || destination == "ClockTowerWorkshop")
                Play(Sound.DoorIn);
        }

        void Enter(TownZone zone)
        {
            District = mix.Region(zone.id);
            focus = zone.Find(District.point);
            oven = zone.Find("Rosa");
            previous = town.player.transform.position;
            cycling = town.player.Cycling;
            skating = town.player.Skating;
            lastMotion = -1;
            stepElapsed = 0;
            nextTick = AudioSettings.dspTime + .45;
            music.PlayOrKeep(District.music, District.musicGain, mix.crossfade);
            if (!cut && story.Run.Part != DayPart.Closing && zone.interior) Play(Sound.Chime,.48f);
        }

        void Update()
        {
            if (District == null || !music) return;
            var now = AudioSettings.dspTime;
            bool silence = cut || now < quietUntil;
            bool night = story.Run.Part == DayPart.Closing;
            float target = silence ? 0 : town.Paused ? mix.pausedLevel :
                town.Travelling ? .15f : town.Occupied ? mix.readingLevel : 1f;
            float dt = Time.unscaledDeltaTime;
            roomLevel = Mathf.MoveTowards(roomLevel,target,dt * (target < roomLevel ? 6f : 1.65f));
            music.SceneGain = night ? 0 : roomLevel * mix.music;
            if (town.Travelling) return;
            var here = (Vector2)town.player.transform.position;

            // Focus follows the landmark if an artist moves the site in the layout window.
            Vector2 offset = focus ? focus.Position - here : default;
            float near = Mathf.SmoothStep(1,0,offset.magnitude / Mathf.Max(District.range,1));
            float atmosphere = mix.atmosphere * roomLevel;
            float exterior = night ? 0 : atmosphere;
            Loop(bed,District.bed,District.bedGain * exterior);
            Loop(detail,District.detail,District.detailGain * near * exterior,Pan(offset));
            bool burning = oven && town.Zone.scenery && town.Zone.scenery.OvenSmoking;
            var toOven = oven ? oven.Position - here : default;
            Loop(fire,Sound.Fire,burning ? Mathf.SmoothStep(1,0,toOven.magnitude / 15) * exterior : 0, Pan(toOven));
            if (now >= nextTick)
            {
                nextTick = now + 1;
                float level = night ? .76f : District.ticking * Mathf.Lerp(.3f,1,near);
                if (level > 0 && !silence && !town.Paused)
                    Play(tick ? Sound.Tock : Sound.Tick, atmosphere * level, Pan(offset));
                tick = !tick;
            }
            Movement(here);
            if (story.Talk && story.Talk.Predicting != predicting)
            {
                predicting = story.Talk.Predicting;
                if (predicting) Play(Sound.Predict);
            }
            if (town.map.PinnedId != pinned)
            {
                pinned = town.map.PinnedId;
                if (!string.IsNullOrEmpty(pinned)) Play(Sound.Key,.62f);
            }
        }

        static float Pan(Vector2 offset) => Mathf.Clamp(offset.x / 16f,-.65f,.65f);

        void Movement(Vector2 here)
        {
            float distance = Vector2.Distance(here,previous);
            previous = here;
            bool bike = town.player.Cycling;
            bool board = town.player.Skating;
            bool free = !town.Occupied && !town.Paused;
            if (free && (cycling != bike || skating != board))
            {
                Play(bike ? Sound.BicycleBell : board ? Sound.BoardDrop : Sound.StepOff,mix.movement);
                lastMotion = -1;
                stepElapsed = 0;
            }
            cycling = bike;
            skating = board;
            // Do not generate steps from input alone. A wall, scene cut or dialogue is still.
            bool moved = free && distance > .0001f && distance < 1.25f;
            if (moved) lastMotion = Time.unscaledTime;
            bool rolling = free && (board || bike) && Time.unscaledTime - lastMotion < .075f;
            Loop(wheels, bike ? Sound.Bicycle : Sound.Wheels, rolling ? mix.movement : 0);
            if (!free || board || bike || !moved) return;
            // Preserve the soundtrack's cadence at the reference walking speed.
            float stepInterval = mix.tilesPerStep / ReferenceWalkingSpeed;
            stepElapsed += Time.deltaTime;
            if (stepElapsed < stepInterval) return;
            stepElapsed %= stepInterval;
            bool wood = town.Zone.IsWood(here);
            int i = wood ? woodIndex++ : stoneIndex++;
            Play(wood ? Sound.Wood : Sound.Stone, mix.movement, (i & 1) == 0 ? -.07f : .07f, i);
        }

        void Loop(AudioSource src, Sound cue, float gain, float pan = 0)
        {
            var track = mix.Get(cue);
            var clip = track.clips[0];
            float target = src.clip == clip ? gain * track.gain : 0;
            float step = Time.unscaledDeltaTime * (src == wheels ? 4.5f : 1.6f);
            src.volume = Mathf.MoveTowards(src.volume,target,step);
            src.panStereo = pan;
            if (src.volume > .0001f) return;
            if (src.isPlaying) src.Stop();
            if (gain * track.gain <= .0001f) return;
            src.clip = clip;
            src.Play();
            Played?.Invoke(cue,AudioSettings.dspTime);
        }
    }
}
