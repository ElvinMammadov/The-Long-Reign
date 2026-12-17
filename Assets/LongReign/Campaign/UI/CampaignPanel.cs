using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LongReign
{
    // Built-in UI Toolkit buttons share pointer, touch and keyboard activation.
    public sealed class CampaignPanel : MonoBehaviour
    {
        readonly CampTurn turn = new CampTurn();
        readonly Button[] markers = new Button[3];
        readonly string[] mapClasses = { "upper", "river", "town" };
        Label season, ledger, detail, forecast, title, home;
        Button commit;
        VisualElement frame;
        BattlePanel practice;
        PanelSettings settings;
        Rect lastSafe;
        void Start()
        {
            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = Resources.Load<ThemeStyleSheet>("CampaignTheme");
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(850, 420);
            settings.screenMatchMode = PanelScreenMatchMode.Expand;
            var doc = gameObject.AddComponent<UIDocument>();
            doc.panelSettings = settings;
            var root = doc.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("Campaign"));
            root.AddToClassList("canvas");
            frame = Box(root,"frame");
            var header = Box(frame,"header");
            Text(header,"THE LONG REIGN   /   BEFORE NISHAPUR","brand");
            var content = Box(frame,"content");
            var practiceEntry = Action(header,"Practice battle", () => {
                content.style.display = DisplayStyle.None;
                header.style.display = DisplayStyle.None;
                practice = new BattlePanel(frame, () => {
                    practice = null;
                    header.style.display = DisplayStyle.Flex;
                    content.style.display = DisplayStyle.Flex;
                });
            });
            practiceEntry.style.minHeight = 42;
            season = Text(header,"","season");
            var map = Box(content,"map");
            Text(map,"KHORASAN  /  CAMPAIGN MAP","map-title");
            home = Text(map,"▲  Your camp","home");
            foreach (Destination site in Enum.GetValues(typeof(Destination)))
            {
                int i = (int)site;
                markers[i] = Action(map, turn.Describe(site).Name, () => { turn.Select(site); Refresh(); });
                markers[i].AddToClassList("site"); markers[i].AddToClassList(mapClasses[i]);
            }
            var panel = Box(content,"ledger");
            ledger = Text(panel,"","stores"); title = Text(panel,"","title");
            detail = Text(panel,"","detail"); forecast = Text(panel,"","forecast");
            commit = Action(panel,"End spring",()=> { if (turn.EndSeason()) Refresh(); });
            commit.AddToClassList("commit");
            SafeArea(); Refresh();
        }
        void Update(){ if (Screen.safeArea != lastSafe) SafeArea(); practice?.Tick(Time.unscaledDeltaTime); }
        void SafeArea()
        {
            lastSafe = Screen.safeArea;
            if (frame == null || Screen.width < 1 || Screen.height < 1) return;
            frame.style.left = Length.Percent(100f * lastSafe.xMin / Screen.width);
            frame.style.right = Length.Percent(100f * (1 - lastSafe.xMax / Screen.width));
            frame.style.top = Length.Percent(100f * (1 - lastSafe.yMax / Screen.height));
            frame.style.bottom = Length.Percent(100f * lastSafe.yMin / Screen.height);
        }
        void Refresh()
        {
            var chosen = turn.Order ?? turn.CampLocation;
            season.text = turn.Complete ? "Year complete" : $"{turn.Current} 1035";
            ledger.text = $"Grain  {turn.Stores.Grain}     Herd condition  {turn.Stores.Herd}";
            home.text = turn.CampLocation.HasValue ? "Old camp" : "▲  Your camp";
            for (int i=0; i<markers.Length; i++) {
                var site = (Destination)i; var current = turn.CampLocation == site;
                markers[i].text = (current ? "▲ Camp: " : "") + turn.Describe(site).Name;
                markers[i].EnableInClassList("chosen",chosen == site); markers[i].SetEnabled(!turn.Complete);
            }
            title.text = chosen.HasValue ? turn.Describe(chosen.Value).Name : "Move your camp";
            var receipt = turn.LastTurn;
            if (!turn.Order.HasValue && receipt != null) {
                title.text = $"{receipt.Season}: {receipt.Site.Name}";
                detail.text = $"Grain {receipt.Before.Grain} → {receipt.After.Grain}    Herd {receipt.Before.Herd} → {receipt.After.Herd}\n{receipt.Site.Note}";
                if (receipt.Travel > 0) detail.text += $" Travel: {receipt.Travel} grain.";
                if (receipt.Season == Season.Winter) detail.text += receipt.Shortfall == 0
                    ? $" Rations met: {CampTurn.WinterRations} grain."
                    : $" Rations: {CampTurn.WinterRations - receipt.Shortfall} of {CampTurn.WinterRations}. Shortage cost {receipt.Shortfall} herd condition.";
            }
            else if (turn.Order.HasValue) {
                var site = turn.Order.Value;
                detail.text = turn.Describe(site).Note;
                if (turn.Current != Season.Spring) detail.text += turn.TravelGrain(site) == 0 ? " No travel cost." : " Travel: 1 grain.";
            } else detail.text = turn.Current == Season.Spring ? "Tap a pasture or the market to compare your supplies before you move." : "Tap your camp to stay or another site to move.";
            var after = turn.Preview(out int shortage);
            forecast.text = turn.Order.HasValue ? $"After turn: {after.Grain} grain  /  {after.Herd} herd" : turn.Complete ? "Four seasons completed" : "Choose a site for this season";
            if (!turn.Complete && (turn.Current == Season.Autumn || turn.Current == Season.Winter)) {
                forecast.text += $"\nWinter rations: {CampTurn.WinterRations} grain.";
                if (turn.Current == Season.Winter && turn.Order.HasValue) forecast.text += shortage == 0 ? " Fully covered." : $" Short {shortage}: −{shortage} herd.";
            }
            commit.text = turn.Complete ? "Year complete" : $"End {turn.Current.ToString().ToLowerInvariant()}"; commit.SetEnabled(turn.Order.HasValue && !turn.Complete);
        }
        static VisualElement Box(VisualElement p,string cls){var e=new VisualElement(); e.AddToClassList(cls);p.Add(e);return e;}
        static Label Text(VisualElement p,string text,string cls){var e=new Label(text);e.AddToClassList(cls);p.Add(e);return e;}
        static Button Action(VisualElement p,string text,System.Action cb){var e=new Button(cb){text=text};p.Add(e);return e;}
        void OnDestroy(){if(settings != null) Destroy(settings);}
    }
}
