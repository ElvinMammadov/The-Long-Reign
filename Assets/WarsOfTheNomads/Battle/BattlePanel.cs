using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WarsOfTheNomads
{
    internal sealed class BattlePanel
    {
        readonly BannerBattle battle = new BannerBattle();
        readonly MountedField world=new MountedField();
        readonly VisualElement root, field;
        readonly Label status, hint;
        readonly Label[] names=new Label[6], orders=new Label[3];
        readonly Button[] roster=new Button[3]; readonly Button pause,leave;
        static readonly string[] Roles={"Archers","Retainers","Scouts"};
        static readonly string[] Ids={"I","II","III","A","B","C"};
        int lastScore=-1,lastRival=-1,lastSecond=-1,lastSelection=-2,lastMorale=-1;
        readonly bool campaign; readonly string won,lost;
        public BattlePanel(VisualElement parent, Action<BattleOutcome,int> close, bool campaign=false,
            string won="Upper pasture secured. Return with your surviving squads.",string lost="Upper pasture lost. Meadow and market remain open."){
            this.campaign=campaign;this.won=won;this.lost=lost;
            root=new VisualElement();root.AddToClassList("practice");parent.Add(root);root.styleSheets.Add(Resources.Load<StyleSheet>("PracticeField"));
            var bar=new VisualElement();bar.AddToClassList("practice-bar");root.Add(bar);
            status=new Label();status.AddToClassList("score");bar.Add(status);
            pause=new Button(()=>{battle.TogglePause();Refresh(true);}){text="Pause"};bar.Add(pause);
            leave=new Button(()=>{if(battle.Outcome==BattleOutcome.InPlay){battle.Withdraw();Refresh(true);}else{root.RemoveFromHierarchy();close(battle.Outcome,battle.YourSurvivors);}}){text="Withdraw"};bar.Add(leave);
            field=new VisualElement();field.AddToClassList("field");root.Add(field);
            for(int i=0;i<names.Length;i++){
                int id=i;var tag=new Label(Ids[i]);tag.AddToClassList("squad-tag");tag.AddToClassList(i<3?"friendly":"rival");field.Add(tag);names[i]=tag;
                if(i<3){tag.RegisterCallback<PointerDownEvent>(e=>{if(!battle.Paused)battle.Select(id);Refresh(true);e.StopPropagation();});var marker=new Label(Ids[i]+" ×"){pickingMode=PickingMode.Ignore};marker.AddToClassList("order");field.Add(marker);orders[i]=marker;}
                else tag.pickingMode=PickingMode.Ignore;
            }
            field.RegisterCallback<PointerDownEvent>(e=>{world.Tap(field,e.position,battle);Refresh(true);});
            var row=new VisualElement();row.AddToClassList("practice-bar");root.Add(row);
            for(int i=0;i<3;i++){int id=i;roster[i]=new Button(()=>{battle.Select(id);Refresh(true);}){text=Ids[i]+"  "+Roles[i]};row.Add(roster[i]);}
            hint=new Label();hint.AddToClassList("practice-hint");row.Add(hint);Refresh(true);
        }
        static void Place(VisualElement tag,Vector2 local){tag.style.left=local.x;tag.style.top=local.y;}
        public void Tick(float dt){dt=Math.Min(dt,.1f);battle.Step(dt);Refresh(false,dt);}
        void Refresh(bool force,float dt=0){world.Update(battle,dt);bool done=battle.Outcome!=BattleOutcome.InPlay;
            for(int i=0;i<names.Length;i++){bool active=battle.Units[i].Active;Place(names[i],field.WorldToLocal(world.SquadLabel(field,i)));names[i].style.display=active?DisplayStyle.Flex:DisplayStyle.None;names[i].EnableInClassList("selected",i==battle.Selected);
                if(i<3){roster[i].SetEnabled(!done&&!battle.Paused&&active);roster[i].EnableInClassList("selected",i==battle.Selected);orders[i].style.display=world.IsMoving(i)?DisplayStyle.Flex:DisplayStyle.None;if(world.IsMoving(i))Place(orders[i],field.WorldToLocal(world.GoalLabel(field,i)));}}
            int s=(int)battle.YourScore,r=(int)battle.RivalScore,sec=(int)Math.Ceiling(Math.Max(0,BannerBattle.Duration-battle.Elapsed));int morale=battle.Selected>=0?(int)Math.Ceiling(battle.Units[battle.Selected].Morale):-1;
            if(!force && lastScore==s && lastRival==r && lastSecond==sec && lastSelection==battle.Selected && lastMorale==morale)return;
            lastScore=s;lastRival=r;lastSecond=sec;lastSelection=battle.Selected;lastMorale=morale;
            status.text=done?$"{battle.Outcome} · {battle.YourSurvivors}/3 squads remain":$"Dry Pass   {s} : {r}    ·    {sec}s";
            pause.SetEnabled(!done);pause.text=battle.Paused?"Resume":"Pause";leave.text=done?"Return to camp":"Withdraw";
            hint.text=done?(campaign?(battle.Outcome==BattleOutcome.Victory?won:lost):"Practice ended. Campaign unchanged."):battle.Paused?"Paused · orders held.":battle.Selected<0?"Select riders. Outnumber rivals in the ring for 12s total.":$"{Roles[battle.Selected]} · Morale {morale}/100. Tap ground to move.";
        }
        public void Dispose()=>world.Dispose();
    }
}
