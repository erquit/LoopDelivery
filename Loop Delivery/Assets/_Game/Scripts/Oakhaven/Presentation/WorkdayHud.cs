using TMPro;
using UnityEngine;
using static Oakhaven.PaperUI;
using static Oakhaven.TownSettings;

namespace Oakhaven
{
    /// <summary>Always-on route slip, short receipts and a separate end card.</summary>
    public sealed class WorkdayHud
    {
        readonly PaperUI ui;
        readonly RectTransform root, toast, footer, credits;
        readonly TextMeshProUGUI day, clock, subline, headline, tools, receipt, message;
        readonly UnityEngine.UI.Image badge, receiptIcon;
        float remaining;

        public WorkdayHud(RectTransform canvas, TownSettings settings)
        {
            ui = new PaperUI(settings);
            root = Box(canvas,"Courier's shift",0,0,0,0,Mid);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            var dial = ui.Card(root,"Postmark",20,18,211,91);
            Strip(dial,"Band",2,2,207,29,Pine);
            day = ui.Label(dial,"Day",13,1,187,29,"",16,Cream,true);
            badge = ui.Icon(dial,"Clock",12,40,39);
            clock = ui.Label(dial,"Time",59,30,91,55,"",29,Ink,true);
            subline = ui.Label(dial,"Status",142,31,59,54,"",14,Pine,true,TextAlignmentOptions.Center,true);

            footer = ui.Card(root,"Route slip",20,-21,366,81,BL);
            Strip(footer,"Red edge",2,2,6,77,Red);
            headline = ui.Label(footer,"Next stop",19,5,334,46,"",17,Ink,true,wrap:true);
            tools = ui.Label(footer,"Controls",19,49,335,23,"",15,Pine);
            toast = ui.Card(root,"Receipt",0,23,530,52,new Vector2(.5f,1f),Ink);
            receiptIcon = ui.Icon(toast,"Letter",9,6,39);
            receipt = ui.Label(toast,"Message",57,1,460,49,"",17,Cream,wrap:true);
            toast.gameObject.SetActive(false);

            credits = Box(canvas,"End card",0,0,0,0,Mid);
            credits.anchorMin = Vector2.zero;
            credits.anchorMax = Vector2.one;
            Paint(credits,new Color32(16,37,44,198)).raycastTarget = true;
            var card = ui.Card(credits,"Oakhaven Post",0,0,608,454,Mid);
            Strip(card,"Band",2,2,604,85,Pine);
            ui.Icon(card,"Staff",28,16,56);
            ui.Label(card,"Title",104,4,474,80,"Loop Delivery",37,Cream,true);
            ui.Label(card,"Heading",32,104,550,37,"Oakhaven Post   /   Wednesday",22,Red,true);
            message = ui.Label(card,"Delivery",32,145,542,63,"",20,Ink,wrap:true);
            Strip(card,"Rule",32,225,544,2,Rule);
            ui.Label(card,"Team",32,239,544,31,"A game by the Loop Delivery team",20,Ink,true);
            ui.Label(card,"Art",32,275,544,93,
                "Town and characters by LimeZu\nSmoke & Fire by KnoblePersona (CC BY 3.0)\nThank you for making the rounds.",18,Pine,wrap:true);
            Strip(card,"Footer",2,390,604,62,Ink);
            ui.Label(card,"Back",32,389,295,60,"Esc   Keep walking",18,Cream,true);
            ui.Label(card,"Title screen",307,389,264,60,"E   Title screen",18,Gold,true,TextAlignmentOptions.MidlineRight);
            credits.gameObject.SetActive(false);
            Visible(false);
        }

        public void Visible(bool value)
        {
            if (value != root.gameObject.activeSelf) root.gameObject.SetActive(value);
        }

        public void Notify(string text, string icon)
        {
            receipt.text = text;
            receiptIcon.sprite = ui.theme.Icon(icon) ?? ui.theme.Icon("Letter");
            remaining = 3.35f;
        }

        public void Draw(RouteProgress run, int minute, string goal, bool closed, bool fire)
        {
            bool closing = run.Part == DayPart.Closing;
            bool touring = run.Wednesday;
            var player = run.game.player;
            day.text = closing ? "Tuesday   /   Closing" : touring ? "Wednesday   /   Day 2" :
                $"Tuesday   /   Loop {run.Loop}";
            badge.sprite = ui.theme.Icon(touring ? "Staff" : closed ? "Clock" : closing ? "Letter" : "Sun");
            clock.text = TimeText(minute);
            clock.color = closed || fire && !run.Signed(Parcel.Valve) ? Red : Ink;
            subline.text = closing ? "" : touring ? "Day 2" : run.game.Zone.interior ? "Paused" :
                run.Part == DayPart.Workshop ? "Paused" : run.Carrying(Parcel.Mystery) ? "#0000" : $"{run.Today.signed.Count} / 4";
            headline.text = goal;
            tools.text = closing ? "E   Interact" : "Tab   Notebook     M   Map" +
                (player.HasBike ? "     Space   Bike" : run.memory.HasBoard ? "     C   Board" : "");
            if (toast.gameObject.activeSelf != (remaining > 0)) toast.gameObject.SetActive(remaining > 0);
            if (remaining > 0) remaining -= Time.unscaledDeltaTime;
        }

        public void ShowCredits(RouteProgress run)
        {
            message.text = $"Parcel #0000 delivered. After {run.Loop} " +
                (run.Loop == 1 ? "Tuesday" : "Tuesdays") + ", you have a second day on the job.";
            credits.SetAsLastSibling();
            credits.gameObject.SetActive(true);
        }

        public void HideCredits() => credits.gameObject.SetActive(false);
    }
}
