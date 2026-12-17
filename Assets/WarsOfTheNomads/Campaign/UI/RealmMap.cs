using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    internal sealed class MapPlace
    {
        public readonly string Name,Realm,Trade; public readonly int X,Y,Stock; public readonly bool IsCamp;
        public MapPlace(string name,string realm,string trade,int x,int y,int stock,bool camp=false){Name=name;Realm=realm;Trade=trade;X=x;Y=y;Stock=stock;IsCamp=camp;}
    }
    internal sealed class RealmMap
    {
        // Coordinates are schematic; individual markers are enlarged for touch.
        static readonly MapPlace[] Sites={
            new MapPlace("Seljuk camp","Seljuk following","Herding",53,33,0,true),
            new MapPlace("Baghdad","Buyid sphere","River trade",9,76,60),new MapPlace("Hamadan","Western Iranian lords","Caravans",24,61,21),
            new MapPlace("Rayy","Western Iranian lords","Textiles",36,49,29),new MapPlace("Nasa","Ghaznavid frontier","Grain market",55,49,16),
            new MapPlace("Nishapur","Ghaznavids","Pottery and textiles",53,68,38),new MapPlace("Merv","Ghaznavids","Irrigated farms",72,43,34),
            new MapPlace("Herat","Ghaznavids","Orchards and trade",74,76,24),new MapPlace("Bukhara","Qarakhanids","City markets",83,19,32)};
        readonly CampTurn turn; readonly Action<MapPlace> visit; readonly VisualElement root,board,bar,body,scrim;readonly Label heading,owner,economy,date,treasury;readonly Button[] pins=new Button[Sites.Length];readonly Button inspect,accounts,campOrders,close;int selected;
        public RealmMap(VisualElement parent,CampTurn model,Action<MapPlace> visit,Action orders){turn=model;this.visit=visit;root=new VisualElement();root.AddToClassList("atlas");root.styleSheets.Add(Resources.Load<StyleSheet>("RealmMap"));parent.Add(root);
            // The land fills the whole screen, under the notch; only the small bar respects the safe area.
            body=Box(root,"atlas-body");board=Box(body,"atlas-land");board.generateVisualContent+=Draw;
            bar=Box(root,"atlas-bar");date=Text(bar,"","atlas-date");bar.Add(new Button(orders){text="Camp orders"});treasury=Text(bar,"","atlas-treasury");
            void Territory(string name,float x,float y){var label=Text(board,name,"atlas-realm");label.pickingMode=PickingMode.Ignore;label.style.left=Length.Percent(x);label.style.top=Length.Percent(y);}
            Territory("BUYID",8,30);Territory("WESTERN LORDS",27,73);Territory("GHAZNAVID",62,88);Territory("QARAKHANID",72,5);
            for(int i=0;i<Sites.Length;i++){int id=i;var s=Sites[i];var b=new Button(()=>{if(pinInput(id))Select(id);}){tooltip=s.Name};pins[i]=b;BindPlace(b,id);b.Add(new SettlementStamp(s));Text(b,s.Name,"atlas-caption").pickingMode=PickingMode.Ignore;b.AddToClassList("atlas-pin");b.style.left=Length.Percent(s.X);b.style.top=Length.Percent(s.Y);board.Add(b);}
            scrim=Box(root,"atlas-scrim");var card=new ScrollView(ScrollViewMode.Vertical);card.AddToClassList("place-menu");scrim.Add(card);heading=Text(card,"","atlas-title");owner=Text(card,"","atlas-owner");
            accounts=new Button(()=>{bool reveal=economy.style.display.value==DisplayStyle.None;economy.style.display=reveal?DisplayStyle.Flex:DisplayStyle.None;accounts.text=reveal?"Hide economy":"Check economy";});card.Add(accounts);
            economy=Text(card,"","atlas-economy");inspect=new Button(()=>{Dismiss();visit(Sites[selected]);});card.Add(inspect);
            campOrders=new Button(()=>{Dismiss();orders();}){text="Give camp orders"};card.Add(campOrders);
            close=new Button(Dismiss){text="Back to map"};card.Add(close);
            scrim.RegisterCallback<PointerDownEvent>(e=>{if(e.target==scrim){Dismiss();e.StopPropagation();}});
            scrim.RegisterCallback<KeyDownEvent>(e=>{if(e.keyCode==KeyCode.Escape){Dismiss();e.StopPropagation();}});Show();}
        static VisualElement Box(VisualElement p,string c){var v=new VisualElement();v.AddToClassList(c);p.Add(v);return v;}
        static Label Text(VisualElement p,string s,string c){var l=new Label(s);l.AddToClassList(c);p.Add(l);return l;}
        public void Inset(float left,float top){bar.style.left=Length.Percent(left);bar.style.top=Length.Percent(top);}
        public void Show(){root.style.display=DisplayStyle.Flex; UpdateCampPin(); Select(selected);Dismiss();} public void Hide()=>root.style.display=DisplayStyle.None;
        void UpdateCampPin(){var loc=turn.CampLocation;float x=53,y=33;if(loc==Destination.UpperPasture){x=48;y=23;}if(loc==Destination.RiverMeadow){x=65;y=27;}if(loc==Destination.TownMarket){x=54;y=33;}pins[0].style.left=Length.Percent(x);pins[0].style.top=Length.Percent(y);}
        bool pinInput(int id)=>scrim.style.display.value==DisplayStyle.None && pins[id].enabledInHierarchy;
        void BindPlace(Button pin,int id){
            const int idle=-1;int active=idle;Vector2 down=default;IVisualElementScheduledItem timer=null;
            void Cancel(){timer?.Pause();active=idle;}
            pin.RegisterCallback<PointerDownEvent>(e=>{if(e.button!=0||active!=idle)return;active=e.pointerId;down=e.position;timer=pin.schedule.Execute(()=>{if(active!=idle && pin.enabledInHierarchy){Cancel();Open(id);}}).StartingIn(500);},TrickleDown.TrickleDown);
            pin.RegisterCallback<PointerMoveEvent>(e=>{if(e.pointerId==active && Vector2.Distance(down,e.position)>9)Cancel();});
            pin.RegisterCallback<PointerUpEvent>(e=>{if(e.pointerId!=active)return;Cancel();Select(id);},TrickleDown.TrickleDown);
            pin.RegisterCallback<PointerCancelEvent>(e=>Cancel());pin.RegisterCallback<PointerCaptureOutEvent>(e=>Cancel());pin.RegisterCallback<PointerLeaveEvent>(e=>Cancel());pin.RegisterCallback<DetachFromPanelEvent>(e=>Cancel());
            pin.RegisterCallback<NavigationSubmitEvent>(e=>{Open(id);e.StopPropagation();},TrickleDown.TrickleDown);
        }
        void Open(int id){Select(id);bar.SetEnabled(false);body.SetEnabled(false);economy.style.display=DisplayStyle.None;bool owned=Sites[id].IsCamp||turn.TryGetHolding(Sites[id].Name,out _);accounts.style.display=owned?DisplayStyle.Flex:DisplayStyle.None;accounts.text="Check economy";campOrders.style.display=Sites[id].IsCamp?DisplayStyle.Flex:DisplayStyle.None;scrim.style.display=DisplayStyle.Flex;if(owned)accounts.Focus();else inspect.Focus();}
        void Dismiss(){bar.SetEnabled(true);body.SetEnabled(true);scrim.style.display=DisplayStyle.None;pins[selected].Focus();}
        void Select(int i){selected=i;var s=Sites[i];for(int j=0;j<pins.Length;j++)pins[j].EnableInClassList("atlas-active",i==j);date.text=turn.Complete?"Year complete":turn.Current+" 1035";treasury.text=$"Each season  +{turn.YurtDinars} dinars  ·  +{turn.YurtHerd} herd";bool held=turn.TryGetHolding(s.Name,out var balance);heading.text=s.Name;owner.text=s.IsCamp||held?"Your nation · Seljuk following":s.Realm+" · "+s.Trade;inspect.text=s.IsCamp?"Visit yurts in 3D":"Visit city in 3D";
            if(s.IsCamp){var loc=turn.CampLocation;
                economy.text=$"Household economy\nGrain stores: {turn.Stores.Grain}\nDinars: {turn.Dinars}\nHerd condition: {turn.Stores.Herd}\nMounted squads: {turn.MountedSquads}\n\nLocation: {(loc.HasValue?turn.Describe(loc.Value).Name:"Nasa frontier")}";}
            else economy.text=held?$"{s.Trade}\nGrain stores: {balance.grain}\nDinars: {balance.dinars}":string.Empty;}
        void Draw(MeshGenerationContext ctx){var p=ctx.painter2D;float w=board.contentRect.width,h=board.contentRect.height;if(w<=0||h<=0)return; Vector2 P(float x,float y)=>new Vector2(w*x/100,h*y/100);
            void Poly(Color32 fill,params Vector2[] points){p.BeginPath();p.MoveTo(points[0]);for(int k=1;k<points.Length;k++)p.LineTo(points[k]);p.ClosePath();p.fillColor=fill;p.Fill();p.lineWidth=1.8f;p.strokeColor=new Color32(100,85,62,255);p.Stroke();}
            var west=new[]{P(19,0),P(27,25),P(15,50),P(22,80),P(29,100)};var east=new[]{P(45,0),P(54,20),P(47,39),P(45,63),P(39,82),P(43,100)};
            Poly(new Color32(201,168,141,255),P(0,0),west[0],west[1],west[2],west[3],west[4],P(0,100));
            Poly(new Color32(210,190,139,255),west[0],east[0],east[1],east[2],east[3],east[4],east[5],west[4],west[3],west[2],west[1]);
            Poly(new Color32(169,191,157,255),east[0],P(61,0),P(68,23),P(82,33),P(100,45),P(100,100),east[5],east[4],east[3],east[2],east[1]);
            Poly(new Color32(174,179,197,255),P(61,0),P(100,0),P(100,45),P(82,33),P(68,23));
            Poly(new Color32(134,175,178,255),P(24,0),P(41,0),P(40,15),P(44,24),P(39,30),P(32,27),P(28,17));
        }
    }
}
