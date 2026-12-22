using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static Oakhaven.PaperUI;

namespace Oakhaven
{
    /// <summary>Unscaled visual beats for the midnight cut and the postmaster's envelope.</summary>
    public sealed class Daybreak
    {
        static readonly Color32 NightBlue = new(25, 38, 72, 131);
        static readonly Color32 MidnightBlue = new(22, 32, 57, 255);
        static readonly Color32 FogWhite = new(211, 230, 222, 255);
        static readonly Color32 Sunlight = new(255, 216, 145, 255);
        static readonly Color32 TicketGreen = new(26, 82, 72, 255);

        readonly PaperUI ui;
        readonly RectTransform night, transition;
        readonly CanvasGroup nightOpacity, fogOpacity, clockOpacity;
        readonly UnityEngine.UI.Image veil, clockIcon;
        readonly TextMeshProUGUI clockDay, clockTime;
        readonly RectTransform[] fog = new RectTransform[3];

        readonly RectTransform award, awardStage, pass, envelope, stamp;
        readonly CanvasGroup awardOpacity, passOpacity, stampOpacity, promptOpacity;
        readonly UnityEngine.UI.Button dismiss;
        bool tuckedAway;

        public Daybreak(RectTransform canvas, TownSettings settings)
        {
            ui = new PaperUI(settings);

            night = Stretch(canvas, "Night Wash");
            night.SetAsFirstSibling();
            nightOpacity = night.gameObject.AddComponent<CanvasGroup>();
            Paint(night, NightBlue);
            AddNightGrain(night);
            Night(false);

            transition = Stretch(canvas, "Midnight Cut");
            var banks = Stretch(transition, "Fog Banks");
            fogOpacity = banks.gameObject.AddComponent<CanvasGroup>();
            fog[0] = BuildFogBank(banks, 0, new Color32(170, 197, 200, 219), new Color32(195, 220, 218, 180));
            fog[1] = BuildFogBank(banks, 1, new Color32(185, 210, 206, 242), new Color32(221, 237, 227, 194));
            fog[2] = BuildFogBank(banks, 2, new Color32(201, 222, 215, 255), new Color32(238, 246, 230, 213));
            veil = Paint(Stretch(transition, "Match Cut"), Color.clear);

            var dial = Box(transition, "Time Card", 0, 25, 210, 79, new Vector2(.5f, 1f));
            clockOpacity = dial.gameObject.AddComponent<CanvasGroup>();
            Strip(dial, "Shadow", 0, 4, 210, 75, new Color32(16, 29, 42, 138));
            Strip(dial, "Frame", 0, 2, 210, 72, Rule);
            Strip(dial, "Face", 2, 4, 206, 68, MidnightBlue);
            Strip(dial, "Emblem Well", 9, 10, 52, 56, new Color32(38, 59, 82, 255));
            Strip(dial, "Divider", 69, 13, 1, 50, new Color32(106, 121, 126, 255));
            clockIcon = ui.Icon(dial, "Clock", 14, 15, 42);
            clockDay = ui.Label(dial, "Day", 81, 8, 118, 22, "", 17, Gold);
            clockTime = ui.Label(dial, "Time", 79, 24, 126, 43, "", 42, Cream, true);
            transition.gameObject.SetActive(false);

            award = Stretch(canvas, "Staff Pass Reveal");
            awardOpacity = award.gameObject.AddComponent<CanvasGroup>();
            // The modal scrim consumes stray clicks while the envelope is opening.
            Paint(award, new Color32(18, 30, 42, 192)).raycastTarget = true;
            awardStage = Box(award, "Envelope and Pass", 0, 0, 540, 430, Mid);

            pass = Box(awardStage, "Staff Pass", 0, 0, 438, 214, Mid);
            passOpacity = pass.gameObject.AddComponent<CanvasGroup>();
            stamp = BuildPass(pass);
            stampOpacity = stamp.gameObject.AddComponent<CanvasGroup>();

            envelope = Box(awardStage, "Envelope", 0, 0, 320, 320, Mid);
            var letterShadow = ui.Icon(envelope, "Letter", 4, 7, 320);
            letterShadow.color = new Color32(16, 26, 32, 100);
            ui.Icon(envelope, "Letter", 0, 0, 320);

            var prompt = Box(awardStage, "Tuck Away", 49, 184, 296, 46, Mid);
            promptOpacity = prompt.gameObject.AddComponent<CanvasGroup>();
            Strip(prompt, "Shadow", 0, 3, 296, 46, new Color32(10, 28, 35, 182));
            var buttonInk = Paint(prompt, Cream);
            buttonInk.raycastTarget = true;
            dismiss = prompt.gameObject.AddComponent<UnityEngine.UI.Button>();
            dismiss.targetGraphic = buttonInk;
            dismiss.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
            var colors = dismiss.colors;
            colors.highlightedColor = new Color32(255, 229, 174, 255);
            colors.pressedColor = new Color32(230, 200, 147, 255);
            colors.disabledColor = Color.white;
            dismiss.colors = colors;
            dismiss.onClick.AddListener(() => tuckedAway = true);
            Strip(prompt, "Keycap", 11, 8, 30, 30, TicketGreen);
            ui.Label(prompt, "Key", 11, 7, 30, 30, "E", 24, Cream, true, TextAlignmentOptions.Center);
            ui.Label(prompt, "Action", 51, 0, 235, 46, "Press E or click to tuck it away", 16, Ink);
            award.gameObject.SetActive(false);
        }

        public void Night(bool dark)
        {
            nightOpacity.alpha = dark ? 1f : 0f;
            night.gameObject.SetActive(dark);
        }

        /// <summary>Closes the fog over the shot, then awaits the location reset at full opacity.</summary>
        public IEnumerator Rewind(Func<IEnumerator> reset, float seconds)
        {
            seconds = Mathf.Max(.1f, seconds);
            BeginCut("Tuesday", "23:59", "Clock");
            fogOpacity.gameObject.SetActive(true);
            fogOpacity.alpha = 1f;
            PlaceFog(0f);
            Night(true);

            yield return Animate(seconds * .56f, t =>
            {
                PlaceFog(Ease(Mathf.InverseLerp(.08f, .85f, t)));
                SetVeil(FogWhite, Ease(Mathf.InverseLerp(.62f, .98f, t)));
            });
            if (reset != null) yield return reset();

            Night(false);
            SetClock("Tuesday", TownSettings.TimeText(ui.theme.start), "Sun");
            yield return Animate(seconds * .44f, t =>
            {
                PlaceFog(1f - Ease(t));
                fogOpacity.alpha = 1f - Ease(Mathf.InverseLerp(0f, .8f, t));
                SetVeil(Color.Lerp(FogWhite, Sunlight, t), (1f - Ease(t)) * (1f - Ease(t)));
                clockOpacity.alpha = 1f - Ease(Mathf.InverseLerp(.55f, 1f, t));
            });
            EndCut();
        }

        /// <summary>Keeps the destination hidden through both the match cut and the clock tick.</summary>
        public IEnumerator Wednesday(Func<IEnumerator> returnToOffice, Action onNewDay, float seconds)
        {
            seconds = Mathf.Max(.1f, seconds);
            BeginCut("Tuesday", "23:59", "Clock");
            yield return Animate(seconds * .2f, t => SetVeil(MidnightBlue, Ease(t)));
            if (returnToOffice != null) yield return returnToOffice();
            Night(true);

            yield return new WaitForSecondsRealtime(seconds * .3f);
            SetClock("Wednesday", "00:01", "Clock");
            onNewDay?.Invoke();
            yield return Animate(seconds * .5f, t =>
            {
                SetVeil(MidnightBlue, 1f - Ease(Mathf.InverseLerp(0f, .46f, t)));
                clockOpacity.alpha = 1f - Ease(Mathf.InverseLerp(.62f, 1f, t));
            });
            EndCut();
        }

        public IEnumerator Morning(float seconds)
        {
            BeginCut("Wednesday", TownSettings.TimeText(ui.theme.start), "Sun");
            Night(true);
            yield return Animate(Mathf.Max(.1f, seconds), t =>
            {
                nightOpacity.alpha = 1f - Ease(Mathf.InverseLerp(.05f, .65f, t));
                float gold = Ease(Mathf.InverseLerp(0f, .28f, t)) * (1f - Ease(Mathf.InverseLerp(.28f, 1f, t)));
                SetVeil(Sunlight, .34f * gold);
                clockOpacity.alpha = 1f - Ease(Mathf.InverseLerp(.69f, 1f, t));
            });
            Night(false);
            EndCut();
        }

        const float ShowEnvelope = .34f, SlidePass = .48f;
        public const float OpeningDuration = ShowEnvelope + SlidePass;
        public IEnumerator Award(Action onOpen)
        {
            award.SetAsLastSibling();
            award.gameObject.SetActive(true);
            awardStage.localScale = Vector3.one * Mathf.Min(1f, award.rect.width / 570f, award.rect.height / 465f);
            tuckedAway = false;
            dismiss.interactable = false;
            stampOpacity.alpha = 0f;
            promptOpacity.alpha = 0f;

            yield return Animate(ShowEnvelope, t =>
            {
                awardOpacity.alpha = Ease(t);
                envelope.anchoredPosition = new Vector2(0, Mathf.Lerp(-36, -4, Ease(t)));
                envelope.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-11, -3, Ease(t)));
                passOpacity.alpha = 0f;
            });
            yield return Animate(SlidePass, t =>
            {
                float rise = Ease(t);
                envelope.anchoredPosition = Vector2.Lerp(new Vector2(0, -4), new Vector2(-175, -111), rise);
                envelope.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-3, -13, rise));
                envelope.localScale = Vector3.one * Mathf.Lerp(1f, .66f, rise);
                pass.localScale = Vector3.one * Mathf.Lerp(.55f, 1f, rise);
                pass.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-7, 0, rise));
                pass.anchoredPosition = Vector2.Lerp(new Vector2(0, -24), new Vector2(0, 36), rise);
                passOpacity.alpha = Ease(Mathf.InverseLerp(.02f, .42f, t));
            });
            onOpen?.Invoke();
            yield return Animate(.25f, t =>
            {
                float strike = Ease(Mathf.InverseLerp(0f, .52f, t));
                stampOpacity.alpha = strike;
                stamp.localScale = Vector3.one * Mathf.Lerp(1.7f, 1f, strike);
                promptOpacity.alpha = Ease(Mathf.InverseLerp(.36f, 1f, t));
            });

            dismiss.interactable = true;
            yield return null;
            while (!tuckedAway && !(Keyboard.current?.eKey.wasPressedThisFrame ?? false)) yield return null;

            dismiss.interactable = false;
            yield return Animate(.19f, t =>
            {
                awardOpacity.alpha = 1f - Ease(t);
                pass.anchoredPosition = new Vector2(0, Mathf.Lerp(36, 11, Ease(t)));
                pass.localScale = Vector3.one * Mathf.Lerp(1f, .91f, Ease(t));
            });
            award.gameObject.SetActive(false);
            envelope.localScale = Vector3.one;
        }

        RectTransform BuildPass(RectTransform card)
        {
            Strip(card, "Shadow", 5, 6, 438, 214, new Color32(16, 29, 33, 180));
            Strip(card, "Ink", 0, 0, 438, 214, Ink);
            Strip(card, "Stock", 2, 2, 434, 210, Cream);
            Strip(card, "Masthead", 2, 2, 434, 58, TicketGreen);
            Strip(card, "Foil Rule", 2, 58, 434, 3, Gold);
            ui.Label(card, "Postmark Header", 22, 7, 394, 45, "Oakhaven Express", 38, Cream, true);

            Strip(card, "Illustration Mat", 20, 78, 80, 113, new Color32(235, 216, 167, 255));
            Strip(card, "Illustration Keyline", 24, 82, 72, 68, TicketGreen);
            ui.Icon(card, "Staff", 30, 86, 60);
            Strip(card, "Illustration Rule", 31, 165, 58, 2, new Color32(169, 135, 87, 255));
            Strip(card, "Illustration Rule", 40, 174, 40, 2, new Color32(169, 135, 87, 255));

            ui.Label(card, "Pass Type", 119, 80, 193, 24, "STAFF PASS", 18, TicketGreen);
            ui.Label(card, "Day Two", 116, 105, 212, 65, "Day Two", 60, Ink, true);
            Strip(card, "Baseline", 120, 177, 298, 2, Rule);
            Strip(card, "Baseline Accent", 120, 177, 31, 2, Red);
            for (int i = 0; i < 6; i++)
                Strip(card, "Perforation", 310, 81 + i * 14, 2, 7, Rule);

            var mark = Box(card, "Issued Stamp", 367, 123, 86, 68, TL, Mid);
            mark.localRotation = Quaternion.Euler(0, 0, 7);
            Strip(mark, "Top", 0, 0, 86, 2, Red);
            Strip(mark, "Bottom", 0, 66, 86, 2, Red);
            Strip(mark, "Left", 0, 0, 2, 68, Red);
            Strip(mark, "Right", 84, 0, 2, 68, Red);
            ui.Label(mark, "Day", 0, 5, 86, 25, "WED", 22, Red, true, TextAlignmentOptions.Center);
            Strip(mark, "Rule", 11, 32, 64, 1, Red);
            ui.Label(mark, "Time", 0, 34, 86, 27, TownSettings.TimeText(ui.theme.start), 24, Red, true, TextAlignmentOptions.Center);
            return mark;
        }

        void BeginCut(string day, string time, string icon)
        {
            transition.SetAsLastSibling();
            transition.gameObject.SetActive(true);
            fogOpacity.gameObject.SetActive(false);
            SetVeil(MidnightBlue, 0f);
            clockOpacity.alpha = 1f;
            SetClock(day, time, icon);
        }

        void EndCut() => transition.gameObject.SetActive(false);

        void SetClock(string day, string time, string icon)
        {
            clockDay.text = day;
            clockTime.text = time;
            clockIcon.sprite = ui.theme.Icon(icon);
            clockIcon.enabled = clockIcon.sprite;
        }

        void SetVeil(Color color, float alpha)
        {
            color.a = alpha;
            veil.color = color;
        }

        void PlaceFog(float lift)
        {
            for (int i = 0; i < fog.Length; i++)
            {
                // Each bank rises at a different speed and advances in whole pixel rows.
                float height = Mathf.Lerp(-1.06f - i * .15f, .18f - i * .16f, lift);
                height = Mathf.Round(height * 96f) / 96f;
                fog[i].anchorMin = new Vector2(0f, height);
                fog[i].anchorMax = new Vector2(1f, 1f + height);
            }
        }

        static RectTransform BuildFogBank(RectTransform parent, int bank, Color32 body, Color32 edge)
        {
            const int columns = 160;
            const int rows = 96;
            var blocks = new List<DaybreakPixels.Block>();
            for (int x = 0; x < columns; x += 2)
            {
                float wave = Mathf.Sin((x + bank * 19) * .092f) * 7f + Mathf.Cos((x - bank * 21) * .036f) * 8f;
                int crest = 74 + 2 * Mathf.RoundToInt(wave * .5f);
                blocks.Add(new DaybreakPixels.Block(x, 0, 2, crest - 2, body));
                blocks.Add(new DaybreakPixels.Block(x, crest - 3, 2, 3, edge));
                if ((x * 29 + bank * 13) % 17 < 6)
                    blocks.Add(new DaybreakPixels.Block(x, crest - 7 - x % 9, 4, 1, edge));
                if ((x * 17 + bank * 7) % 29 < 4)
                    blocks.Add(new DaybreakPixels.Block(x, crest + 3 + x % 5, 3, 1, edge));
            }

            var layer = Stretch(parent, "Mist Bank " + (bank + 1));
            layer.gameObject.AddComponent<DaybreakPixels>().SetGrid(columns, rows, blocks);
            return layer;
        }

        static void AddNightGrain(RectTransform root)
        {
            var grain = Stretch(root, "Dithered Edges").gameObject.AddComponent<DaybreakPixels>();
            var blocks = new List<DaybreakPixels.Block>();
            const int columns = 160;
            const int rows = 96;
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < columns; x++)
            {
                int edge = Mathf.Min(Mathf.Min(x, columns - 1 - x), Mathf.Min(y, rows - 1 - y));
                if (edge < 13 && (x + y * 3) % 4 == 0)
                    blocks.Add(new DaybreakPixels.Block(x, y, 1, 1, new Color32(17, 29, 60, (byte)(36 - edge * 2))));
            }
            grain.SetGrid(columns, rows, blocks);
        }

        static RectTransform Stretch(Transform parent, string name)
        {
            var rect = Box(parent, name, 0, 0, 0, 0, Mid);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        static float Ease(float t) => t * t * (3f - 2f * t);

        static IEnumerator Animate(float seconds, Action<float> sample)
        {
            sample(0f);
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                sample(Mathf.Clamp01(elapsed / seconds));
            }
        }
    }
}
