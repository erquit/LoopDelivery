using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Oakhaven
{
    public sealed class NotebookSheet
    {
        public string date, location, headline, hint, waitPreview, restartPreview;
        public bool canWait, canRestart;
        public NotebookEntry[] today, memories;
    }

    public sealed class NotebookEntry
    {
        public string icon, title, text, pin, stamp, number;
        public bool done;
        public NotebookEntryDataSO fact;
    }

    /// <summary>
    /// Feeds the original Courier Ledger. The notebook holds permanent clues, Packages and
    /// Tasks describe today. The prefab owns all three tab buttons and the time prompt.
    /// </summary>
    public sealed class RouteNotebook
    {
        public event Action<string> Chosen;
        readonly TabMenu menu;
        readonly TownSession game;
        readonly NotebookTabPage notes;
        readonly PackagesTabPage packages;
        readonly TasksTabPage tasks;
        readonly ClueNode[] nodes = new ClueNode[6];
        readonly PackageListItem[] rows = new PackageListItem[5];
        readonly TMP_Text detail, deliveryHeader, noteHeader, empty;
        readonly Button pin, previous, next, previousParcel, nextParcel;
        readonly TMP_FontAsset font;
        readonly Color32 ink = new(49,67,55,255), seal = new(170,68,51,255), gold = new(179,146,83,255);
        NotebookSheet sheet;
        NotebookEntry[] parcels;
        int page, index, inputFrame;
        string pending;
        int Capacity => page == 0 ? nodes.Length : rows.Length;
        int Start => index / Capacity * Capacity;
        NotebookEntry[] Current => page == 0 ? sheet.memories : parcels;

        public RouteNotebook(TabMenu ledger,TownSession session)
        {
            menu = ledger;
            game = session;
            menu.BindRoute(this);
            notes = ledger.GetComponentInChildren<NotebookTabPage>(true);
            packages = ledger.GetComponentInChildren<PackagesTabPage>(true);
            tasks = ledger.GetComponentInChildren<TasksTabPage>(true);
            notes.RouteManaged = packages.RouteManaged = true;
            font = menu.transform.Find("Notebook/ContentMenu/SpineHeader").GetComponent<TMP_Text>().font;
            var templates = notes.Board.GetComponentsInChildren<ClueNode>(true);
            for (int i = 0; i < nodes.Length; i++)
            {
                var node = nodes[i] = i < templates.Length ? templates[i] : Object.Instantiate(templates[0],notes.Board);
                node.gameObject.SetActive(false);
            }
            for (int i = 0; i < nodes.Length; i++)
            {
                int slot = i;
                var node = nodes[i];
                var button = node.gameObject.AddComponent<Button>();
                button.targetGraphic = node.GetComponent<Image>();
                button.onClick.AddListener(() => Select(Start + slot));
                node.titleText.rectTransform.anchoredPosition = Vector2.zero;
            }
            noteHeader = Text(notes.transform,"Memory heading",.033f,.89f,.74f,.99f,24,true);
            detail = Text(notes.transform,"Selected clue",.035f,.025f,.72f,.232f,20);
            pin = CopyButton(notes.transform,"Pin Location",.74f,.06f,.97f,.17f,PinSelected);
            previous = CopyButton(notes.transform,"<",.8f,.902f,.875f,.978f,() => Turn(-1));
            next = CopyButton(notes.transform,">",.89f,.902f,.965f,.978f,() => Turn(1));
            deliveryHeader = Text(packages.transform,"Today's dispatch",.018f,.922f,.98f,.999f,23,true);
            previousParcel = CopyButton(packages.transform,"<",.8f,.922f,.875f,.996f,() => Turn(-1));
            nextParcel = CopyButton(packages.transform,">",.89f,.922f,.965f,.996f,() => Turn(1));
            empty = Text(packages.transform,"Empty bag",.1f,.42f,.9f,.6f,22);
            empty.text = "Your satchel is empty.";
            var list = (RectTransform)packages.List;
            list.offsetMax = new Vector2(list.offsetMax.x,-40f);
            for (int i = 0; i < rows.Length; i++)
                rows[i] = Object.Instantiate(packages.Item,list);
        }

        static void Place(RectTransform r,float l,float b,float right,float top)
        {
            r.anchorMin = new Vector2(l,b);
            r.anchorMax = new Vector2(right,top);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        TMP_Text Text(Transform parent,string name,float l,float b,float r,float t,int size,bool bold = false)
        {
            var label = new GameObject(name,typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(parent,false);
            Place(label.rectTransform,l,b,r,t);
            label.font = font;
            label.enableAutoSizing = true;
            label.fontSizeMin = 15;
            label.fontSizeMax = size;
            label.fontSize = size;
            label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.color = ink;
            label.raycastTarget = false;
            return label;
        }

        Button CopyButton(Transform parent,string title,float l,float b,float r,float t,Action click)
        {
            var button = Object.Instantiate(packages.Item.PinButton,parent);
            Place((RectTransform)button.transform,l,b,r,t);
            button.GetComponentInChildren<TMP_Text>(true).text = title;
            button.onClick.AddListener(() => click());
            return button;
        }

        public void Show(NotebookSheet data)
        {
            sheet = data;
            pending = null;
            inputFrame = Time.frameCount;
            parcels = sheet.today.Where(e => e.number != null).ToArray();
            var active = new List<TaskManager.TaskEntry>
            {
                new() { Id = "Route", Title = "Today   /   " + data.date + "   /   " + data.location, Description = data.headline }
            };
            foreach (var item in data.today)
                if (item.number == null || item.icon is "Valve" or "Mystery")
                    active.Add(new TaskManager.TaskEntry
                    {
                        Id = item.icon, Title = item.title + "    " + item.stamp, Description = item.text,
                        PersistAcrossLoops = item.done
                    });
            tasks.RouteTasks = active;
            menu.PrepareRoute(sheet,active.Count,game.settings.waitMinutes);
            SelectPage(page);
        }

        public void Hide() => menu.ShowPage(page,false);

        internal void SelectPage(int selected)
        {
            if (pending != null) return;
            inputFrame = Time.frameCount;
            page = Mathf.Clamp(selected,0,2);
            index = 0;
            menu.ShowPage(page,true);
            Canvas.ForceUpdateCanvases();
            Refresh();
        }

        void Refresh()
        {
            if (page == 0) ShowClues();
            if (page != 1) return;
            int pages = Mathf.CeilToInt(parcels.Length / (float)rows.Length);
            previousParcel.gameObject.SetActive(pages > 1);
            nextParcel.gameObject.SetActive(pages > 1);
            previousParcel.interactable = Start > 0;
            nextParcel.interactable = Start + rows.Length < parcels.Length;
            deliveryHeader.rectTransform.anchorMax = new Vector2(pages > 1 ? .78f : .98f,.999f);
            deliveryHeader.text = "Today   /   " + sheet.date + "   /   " + sheet.location +
                (pages > 1 ? $"     {Start / rows.Length + 1} / {pages}" : "");
            empty.gameObject.SetActive(parcels.Length == 0);
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                row.gameObject.SetActive(Start + i < parcels.Length);
                if (!row.gameObject.activeSelf) continue;
                var item = parcels[Start + i];
                row.RouteRow(item.number,item.title + "\n<size=75%>" + item.stamp + "</size>",item.done,
                    item.pin,game.map.PinnedId,Pin);
                row.FocusRow(Start + i == index);
            }
        }

        void ShowClues()
        {
            int length = Mathf.Min(nodes.Length,sheet.memories.Length - Start);
            int leaves = Mathf.CeilToInt((float)sheet.memories.Length / nodes.Length);
            noteHeader.text = "I Remember" + (leaves > 1 ? $"     {Start / nodes.Length + 1} / {leaves}" : "");
            previous.gameObject.SetActive(leaves > 1);
            next.gameObject.SetActive(leaves > 1);
            previous.interactable = Start > 0;
            next.interactable = Start + nodes.Length < sheet.memories.Length;
            for (int i = 0; i < nodes.Length; i++)
            {
                var node = nodes[i];
                node.gameObject.SetActive(i < length);
                if (i >= length) continue;
                var entry = sheet.memories[Start+i];
                node.clue = entry.fact;
                node.titleText.text = entry.title;
                node.GetComponent<Outline>().effectColor = Start + i == index ? seal : ink;
                int columns = length <= 4 ? 2 : 3;
                int col = i % columns;
                int row = i / columns;
                float x = length == 1 ? .5f : (col + .5f) / columns;
                float y = (length <= 2 ? .57f : row == 0 ? .736f : .413f) + (col % 2 == 0 ? .03f : -.03f);
                node.Rect.anchorMin = node.Rect.anchorMax = new Vector2(x,y);
                node.Rect.pivot = Vector2.one * .5f;
                node.Rect.anchoredPosition = Vector2.zero;
                node.Rect.sizeDelta = new Vector2(Mathf.Min(230,notes.Board.rect.width / columns - 26f),96);
            }
            notes.DrawConnections(nodes);
            var active = length == 0 ? null : sheet.memories[index];
            detail.text = active == null ? "No discoveries yet." : active.text;
            pin.gameObject.SetActive(!string.IsNullOrEmpty(active?.pin));
            bool pinned = active?.pin == game.map.PinnedId;
            pin.GetComponent<Image>().color = pinned ? seal : ink;
            pin.GetComponentInChildren<TMP_Text>(true).text = pinned ? "Pinned" : "Pin Location";
        }

        void Select(int slot)
        {
            if (page == 2 || Current.Length == 0) return;
            index = Mathf.Clamp(slot,0,Current.Length-1);
            Refresh();
        }

        void Turn(int direction) => Select(Mathf.Max(0,Start + direction * Capacity));
        void PinSelected()
        {
            if (page != 2 && index < Current.Length) Pin(Current[index].pin);
        }

        void Pin(string id)
        {
            if (!string.IsNullOrEmpty(id)) Choose("pin:" + id);
        }

        public void Tick()
        {
            var k = Keyboard.current;
            if (k == null || inputFrame == Time.frameCount) return;
            if (k.tabKey.wasPressedThisFrame) Choose("close");
            else if (pending != null)
            {
                if (k.escapeKey.wasPressedThisFrame) Back();
                else if (k.eKey.wasPressedThisFrame) Confirm();
            }
            else if (k.escapeKey.wasPressedThisFrame) Choose("close");
            else if (k.wKey.wasPressedThisFrame) Ask("wait");
            else if (k.rKey.wasPressedThisFrame) Ask("restart");
            else if (k.mKey.wasPressedThisFrame) Choose("map");
            else if (k.rightArrowKey.wasPressedThisFrame) SelectPage((page+1)%3);
            else if (k.leftArrowKey.wasPressedThisFrame) SelectPage((page+2)%3);
            else if (k.eKey.wasPressedThisFrame) PinSelected();
            else
            {
                int step = k.upArrowKey.wasPressedThisFrame ? -1 : k.downArrowKey.wasPressedThisFrame ? 1 : 0;
                int turn = k.pageUpKey.wasPressedThisFrame ? -1 : k.pageDownKey.wasPressedThisFrame ? 1 : 0;
                if (page == 2 && (step != 0 || turn != 0)) tasks.ScrollRoute(step + 4*turn);
                else if (turn != 0) Turn(turn);
                else if (step != 0) Select(index+step);
            }
        }

        internal void Ask(string action)
        {
            bool waiting = action == "wait";
            if (!(waiting ? sheet.canWait : sheet.canRestart)) return;
            pending = action;
            inputFrame = Time.frameCount;
            menu.TimePrompt(waiting ? "Fast forward?" : "Rewind this morning?",
                waiting ? sheet.waitPreview : sheet.restartPreview, waiting ? "E   Wait" : "E   Rewind");
        }

        internal void Back()
        {
            pending = null;
            inputFrame = Time.frameCount;
            menu.TimePrompt();
        }

        internal void Confirm()
        {
            if (pending == null) return;
            string action = pending;
            Back();
            Choose(action);
        }

        void Choose(string action)
        {
            inputFrame = Time.frameCount;
            Chosen?.Invoke(action);
        }
    }
}
