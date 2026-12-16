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
            season = Text(header,"","season");
            var content = Box(frame,"content");
            var map = Box(content,"map");
            Text(map,"KHORASAN  /  CAMPAIGN MAP","map-title");
            home = Text(map,"▲  Your camp","home");
            foreach (Destination site in Enum.GetValues(typeof(Destination)))
            {
                int i = (int)site;
                markers[i] = Action(map, CampTurn.Describe(site).Name, () => { turn.Select(site); Refresh(); });
                markers[i].AddToClassList("site"); markers[i].AddToClassList(mapClasses[i]);
            }
            var panel = Box(content,"ledger");
            ledger = Text(panel,"","stores"); title = Text(panel,"","title");
            detail = Text(panel,"","detail"); forecast = Text(panel,"","forecast");
            commit = Action(panel,"End spring",()=> { if (turn.EndSpring()) Refresh(); });
            commit.AddToClassList("commit");
            SafeArea(); Refresh();
        }
        void Update(){ if (Screen.safeArea != lastSafe) SafeArea(); }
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
            var chosen = turn.CampLocation ?? turn.Order;
            season.text = turn.IsSummer ? "Summer 1035" : "Spring 1035";
            ledger.text = $"Grain  {turn.Stores.Grain}     Herd condition  {turn.Stores.Herd}";
            home.text = turn.IsSummer ? "Old camp" : "▲  Your camp";
            for (int i=0; i<markers.Length; i++) {
                var site = (Destination)i; var current = turn.CampLocation == site;
                markers[i].text = (current ? "▲ Camp: " : "") + CampTurn.Describe(site).Name;
                markers[i].EnableInClassList("chosen",chosen == site); markers[i].SetEnabled(!turn.IsSummer);
            }
            title.text = chosen.HasValue ? CampTurn.Describe(chosen.Value).Name : "Move your camp";
            detail.text = turn.IsSummer ? "Your camp has arrived. This is the end of the first playable turn." : chosen.HasValue ? CampTurn.Describe(chosen.Value).Note : "Tap a pasture or the market to compare your supplies before you move.";
            var after = turn.Preview();
            forecast.text = turn.Order.HasValue ? $"After moving: {after.Grain} grain  /  {after.Herd} herd" : turn.IsSummer ? "Spring order completed" : "No destination selected";
            commit.text = turn.IsSummer ? "Spring complete" : "End spring"; commit.SetEnabled(turn.Order.HasValue && !turn.IsSummer);
        }
        static VisualElement Box(VisualElement p,string cls){var e=new VisualElement(); e.AddToClassList(cls);p.Add(e);return e;}
        static Label Text(VisualElement p,string text,string cls){var e=new Label(text);e.AddToClassList(cls);p.Add(e);return e;}
        static Button Action(VisualElement p,string text,System.Action cb){var e=new Button(cb){text=text};p.Add(e);return e;}
        void OnDestroy(){if(settings != null) Destroy(settings);}
    }
}
