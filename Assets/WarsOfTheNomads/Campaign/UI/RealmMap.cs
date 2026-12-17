using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    internal sealed class MapPlace
    {
        public readonly string Name,Realm,Trade; public readonly float Lon,Lat; public readonly int Stock,Sphere; public readonly bool IsCamp;
        // sphere: 0 Buyid, 1 western Iranian lords, 2 Ghaznavid, 3 Qarakhanid. Used only to tint the relief.
        public MapPlace(string name,string realm,string trade,float lon,float lat,int stock,int sphere,bool camp=false){Name=name;Realm=realm;Trade=trade;Lon=lon;Lat=lat;Stock=stock;Sphere=sphere;IsCamp=camp;}
    }
    internal sealed class RealmMap
    {
        // Modern coordinates of the medieval sites, rounded; markers are enlarged for touch.
        // The camp stands on the Nasa–Farava frontier north of the Kopet Dagh.
        static readonly MapPlace[] Sites={
            new MapPlace("Seljuk camp","Seljuk following","Herding",55.9f,39.0f,0,2,true),
            new MapPlace("Baghdad","Buyid sphere","River trade",44.37f,33.31f,60,0),new MapPlace("Hamadan","Western Iranian lords","Caravans",48.51f,34.80f,21,1),
            new MapPlace("Rayy","Western Iranian lords","Textiles",51.44f,35.59f,29,1),new MapPlace("Nasa","Ghaznavid frontier","Grain market",58.20f,37.98f,16,2),
            new MapPlace("Nishapur","Ghaznavids","Pottery and textiles",58.80f,36.21f,38,2),new MapPlace("Merv","Ghaznavids","Irrigated farms",62.19f,37.66f,34,2),
            new MapPlace("Herat","Ghaznavids","Orchards and trade",62.20f,34.35f,24,2),new MapPlace("Bukhara","Qarakhanids","City markets",64.42f,39.77f,32,3)};
        static readonly (string name,float lon,float lat)[] Realms={("BUYID",46.2f,31.6f),("WESTERN LORDS",50.2f,33.4f),("GHAZNAVID",61f,35.6f),("QARAKHANID",65.6f,41.2f)};
        readonly RealmTerrain terrain; readonly Label[] realmLabels=new Label[Realms.Length]; float campLon=55.9f,campLat=39.0f;
        int drag=-1; bool dragging; Vector2 dragFrom;
        readonly CampTurn turn; readonly Action<MapPlace> visit; readonly VisualElement root,board,bar,body,scrim;readonly Label heading,owner,economy,date,treasury;readonly Button[] pins=new Button[Sites.Length];readonly Button inspect,accounts,campOrders,close;int selected;
        public RealmMap(VisualElement parent,CampTurn model,Action<MapPlace> visit,Action orders){turn=model;this.visit=visit;root=new VisualElement();root.AddToClassList("atlas");root.styleSheets.Add(Resources.Load<StyleSheet>("RealmMap"));parent.Add(root);
            // The land fills the whole screen, under the notch; only the small bar respects the safe area.
            body=Box(root,"atlas-body");board=Box(body,"atlas-land");
            var cities=new System.Collections.Generic.List<(float,float,int)>();foreach(var s in Sites)if(!s.IsCamp)cities.Add((s.Lon,s.Lat,s.Sphere));terrain=new RealmTerrain(cities.ToArray());
            // Drag the land to pan; pinch, the wheel or the bar buttons zoom. Pins keep their own tap and hold.
            board.RegisterCallback<PointerDownEvent>(e=>{if(e.target!=board||drag!=-1)return;drag=e.pointerId;dragFrom=e.position;dragging=false;board.CapturePointer(drag);});
            board.RegisterCallback<PointerMoveEvent>(e=>{if(e.pointerId!=drag||Input.touchCount>1)return;Vector2 now=e.position;if(!dragging&&(now-dragFrom).magnitude<7)return;dragging=true;terrain.Pan(board,dragFrom,now);dragFrom=now;Reposition();});
            board.RegisterCallback<PointerUpEvent>(e=>{if(e.pointerId!=drag)return;board.ReleasePointer(drag);drag=-1;});
            board.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==drag)drag=-1;});board.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId==drag)drag=-1;});
            board.RegisterCallback<WheelEvent>(e=>{terrain.Zoom(1+Mathf.Clamp(e.delta.y,-3,3)*.05f);Reposition();});board.RegisterCallback<GeometryChangedEvent>(e=>terrain.Moved=true);
            bar=Box(root,"atlas-bar");date=Text(bar,"","atlas-date");bar.Add(new Button(orders){text="Camp orders"});treasury=Text(bar,"","atlas-treasury");bar.Add(new Button(()=>{terrain.Zoom(1.25f);Reposition();}){text="−"});bar.Add(new Button(()=>{terrain.Zoom(.8f);Reposition();}){text="+"});
            for(int i=0;i<Realms.Length;i++){realmLabels[i]=Text(board,Realms[i].name,"atlas-realm");realmLabels[i].pickingMode=PickingMode.Ignore;}
            for(int i=0;i<Sites.Length;i++){int id=i;var s=Sites[i];var b=new Button(()=>{if(pinInput(id))Select(id);}){tooltip=s.Name};pins[i]=b;BindPlace(b,id);b.Add(new SettlementStamp(s));Text(b,s.Name,"atlas-caption").pickingMode=PickingMode.Ignore;b.AddToClassList("atlas-pin");board.Add(b);}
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
        public void Show(){root.style.display=DisplayStyle.Flex;terrain.Show(); UpdateCampPin(); Select(selected);Dismiss();}
        public void Hide(){root.style.display=DisplayStyle.None;terrain.Hide();}
        public void Dispose()=>terrain.Dispose();
        // The camp's three sites are game places, set near Nasa: the pasture in the hills, the meadow on the plain, the market by the town.
        void UpdateCampPin(){var loc=turn.CampLocation;campLon=55.9f;campLat=39.0f;if(loc==Destination.UpperPasture){campLon=56.3f;campLat=38.35f;}if(loc==Destination.RiverMeadow){campLon=60.2f;campLat=38.7f;}if(loc==Destination.TownMarket){campLon=57.0f;campLat=38.8f;}terrain.Moved=true;}
        public void Tick(){
            if(root.style.display.value==DisplayStyle.None)return;
            if(Input.touchCount==2 && scrim.style.display.value==DisplayStyle.None){var a=Input.GetTouch(0);var b=Input.GetTouch(1);float now=(a.position-b.position).magnitude,old=(a.position-a.deltaPosition-b.position+b.deltaPosition).magnitude;if(now>10&&old>10)terrain.Zoom(old/now);}
            Reposition();
        }
        // Markers follow the camera in the same frame it moves: called from the gesture that moved it
        // and again late in the frame, so they never trail the land by a frame.
        void Reposition(){
            if(!terrain.Moved||board.panel==null||float.IsNaN(board.layout.width))return;terrain.Moved=false;
            void Put(VisualElement e,float lon,float lat){var p=board.WorldToLocal(terrain.PanelPoint(board,terrain.Place(lon,lat)));e.style.left=p.x;e.style.top=p.y;}
            for(int i=0;i<Sites.Length;i++)if(Sites[i].IsCamp)Put(pins[i],campLon,campLat);else Put(pins[i],Sites[i].Lon,Sites[i].Lat);
            for(int i=0;i<Realms.Length;i++)Put(realmLabels[i],Realms[i].lon,Realms[i].lat);
        }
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
    }
}
