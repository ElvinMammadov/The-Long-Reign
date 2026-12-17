using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LongReign
{
    internal sealed class BattlePanel
    {
        readonly BannerBattle battle = new BannerBattle();
        readonly VisualElement root, field, goal;
        readonly Label status, hint;
        readonly Label[] tokens = new Label[BannerBattle.PerSide*2];
        readonly Button pause, leave;
        static readonly string[] Names={"I", "II", "III", "A", "B", "C"};
        int lastScore=-1,lastRival=-1,lastSecond=-1,lastSelection=-2,lastMorale=-1;
        public BattlePanel(VisualElement parent, Action close)
        {
            root=new VisualElement(); root.AddToClassList("practice"); parent.Add(root);
            root.styleSheets.Add(Resources.Load<StyleSheet>("PracticeField"));
            var bar=new VisualElement();bar.AddToClassList("practice-bar");root.Add(bar);
            status=new Label();status.AddToClassList("score");bar.Add(status);
            pause=new Button(()=>{battle.TogglePause();Refresh(true);}){text="Pause"};bar.Add(pause);
            leave=new Button(()=>{if(battle.Outcome==BattleOutcome.InPlay){battle.Withdraw();Refresh(true);}else{root.RemoveFromHierarchy();close();}}){text="Withdraw"};bar.Add(leave);
            field=new VisualElement();field.AddToClassList("field");root.Add(field);
            var circle=new VisualElement{pickingMode=PickingMode.Ignore};circle.AddToClassList("objective");field.Add(circle);
            var banner=new Label("⚑"){pickingMode=PickingMode.Ignore};banner.AddToClassList("flag");circle.Add(banner);
            goal=new Label("×"){pickingMode=PickingMode.Ignore};goal.AddToClassList("goal");field.Add(goal);
            for(int i=0;i<tokens.Length;i++){
                int id=i;var t=new Label(Names[i]);tokens[i]=t;t.AddToClassList("token");t.AddToClassList(battle.Units[i].Friendly?"riders":"rivals"); field.Add(t);
                if(battle.Units[i].Friendly)t.RegisterCallback<PointerDownEvent>(e=>{battle.Select(id);Refresh(true);e.StopPropagation();});
                else t.pickingMode=PickingMode.Ignore;
            }
            field.RegisterCallback<PointerDownEvent>(e=>{var p=field.WorldToLocal(e.position);battle.Order(p.x/field.contentRect.width,p.y/field.contentRect.height);Refresh(true);});
            hint=new Label();hint.AddToClassList("practice-hint");root.Add(hint);
            Refresh(true);
        }
        static void Place(VisualElement v,float x,float y){v.style.left=Length.Percent(100*x);v.style.top=Length.Percent(100*y);}
        public void Tick(float dt){battle.Step(Math.Min(dt,.1f));Refresh(false);}
        void Refresh(bool force){
            bool done=battle.Outcome!=BattleOutcome.InPlay;
            for(int i=0;i<tokens.Length;i++){
                var u=battle.Units[i];Place(tokens[i],u.X,u.Y);tokens[i].EnableInClassList("selected",i==battle.Selected);
                tokens[i].style.display=u.Active?DisplayStyle.Flex:DisplayStyle.None;
            }
            bool selected=battle.Selected>=0;goal.style.display=selected&&!done?DisplayStyle.Flex:DisplayStyle.None;
            if(selected){var u=battle.Units[battle.Selected];Place(goal,u.GoalX,u.GoalY);}
            int s=(int)battle.YourScore,r=(int)battle.RivalScore,sec=(int)Math.Ceiling(Math.Max(0,BannerBattle.Duration-battle.Elapsed));
            int morale=selected?(int)Math.Ceiling(battle.Units[battle.Selected].Morale):-1;
            if(!force && lastScore==s && lastRival==r && lastSecond==sec && lastSelection==battle.Selected && lastMorale==morale && !done)return;
            if(!force && leave.text=="Return to camp" && done)return;
            lastScore=s;lastRival=r;lastSecond=sec;lastSelection=battle.Selected;lastMorale=morale;
            status.text=done?$"{battle.Outcome} · {battle.YourSurvivors}/3 squads remain":$"Banner   You {s} : {r} Rival    ·    {sec}s";
            pause.SetEnabled(!done);pause.text=battle.Paused?"Resume":"Pause";leave.text=done?"Return to camp":"Withdraw";
            hint.text=done? $"{(battle.Outcome==BattleOutcome.Withdrawal?"You left the field.":"Banner contest finished.")} Practice does not change your campaign.":battle.Paused?"Paused. Resume to move.":!selected?"Tap a round squad, then the ground. Outnumber rivals inside the ring for 12 seconds total.":$"Riders {Names[battle.Selected]} · Morale {morale}/100. Tap ground to move. Outnumber rivals in the ring to score.";
        }
    }
}
