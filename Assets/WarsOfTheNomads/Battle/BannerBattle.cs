using System;

namespace WarsOfTheNomads
{
    public enum BattleOutcome { InPlay, Victory, Defeat, Withdrawal, Draw }
    public sealed class Formation
    {
        public readonly bool Friendly;
        public float X { get; private set; }
        public float Y { get; private set; }
        public float GoalX { get; private set; }
        public float GoalY { get; private set; }
        public float Morale { get; internal set; } = 100;
        public bool Active => Morale > 0;
        internal Formation(bool friendly, float x, float y) { Friendly = friendly; X = x; Y = y; Move(x,y); }
        internal void Move(float x,float y) { GoalX = Math.Clamp(x,.05f,.95f); GoalY = Math.Clamp(y,.09f,.91f); }
        internal void Step(float dt) {
            float dx=GoalX-X, dy=GoalY-Y, distance=(float)Math.Sqrt(dx*dx+dy*dy);
            if (distance < .0001f) return;
            float step=Math.Min(1, dt*(Friendly?.135f:.065f)/distance); X+=dx*step; Y+=dy*step;
        }
        internal bool AtBanner => Active && (X-.5f)*(X-.5f)+(Y-.5f)*(Y-.5f) <= BannerBattle.Radius*BannerBattle.Radius;
    }
    // Normalized board coordinates. No references to campaign resources or Unity time.
    public sealed class BannerBattle
    {
        public const float Radius=.20f, Hold=12, Duration=75;
        public const int PerSide=3;
        public readonly Formation[] Units=new Formation[PerSide*2];
        public int Selected { get; private set; } = -1;
        public float YourScore { get; private set; }
        public float RivalScore { get; private set; }
        public float Elapsed { get; private set; }
        public bool Paused { get; private set; }
        public BattleOutcome Outcome { get; private set; }
        public int YourSurvivors => Array.FindAll(Units,u=>u.Friendly && u.Active).Length;
        public BannerBattle(){for(int i=0;i<PerSide;i++){Units[i]=new Formation(true,.12f,.25f+i*.25f); Units[i+PerSide]=new Formation(false,.88f,.25f+i*.25f);}}
        public void Select(int i){if(Outcome==BattleOutcome.InPlay && i>=0 && i<PerSide && Units[i].Active) Selected=i;}
        public void Order(float x,float y){if(!Paused && Outcome==BattleOutcome.InPlay && Selected>=0 && Units[Selected].Active) Units[Selected].Move(x,y);}
        public void TogglePause(){if(Outcome==BattleOutcome.InPlay) Paused=!Paused;}
        public void Withdraw(){if(Outcome==BattleOutcome.InPlay) Outcome=BattleOutcome.Withdrawal;}
        public void Step(float dt){
            if(Paused || Outcome!=BattleOutcome.InPlay || dt<=0)return;
            Elapsed+=dt;
            int friendly=0,rival=0;
            for(int i=0;i<Units.Length;i++){
                var u=Units[i]; if(!u.Active)continue;
                if(!u.Friendly && Elapsed>=(i-PerSide)*9) u.Move(.55f,.39f+(i-PerSide)*.11f);
                u.Step(dt); if(u.AtBanner){if(u.Friendly)friendly++;else rival++;}
            }
            if(friendly!=rival){bool lead=friendly>rival;
                if(lead) YourScore=Math.Min(Hold,YourScore+dt); else RivalScore=Math.Min(Hold,RivalScore+dt);
                foreach(var u in Units) if(u.AtBanner && u.Friendly!=lead) u.Morale=Math.Max(0,u.Morale-10*dt);
            }
            if(Selected>=0 && !Units[Selected].Active) Selected=-1;
            if(YourScore>=Hold) Outcome=BattleOutcome.Victory;
            else if(RivalScore>=Hold) Outcome=BattleOutcome.Defeat;
            else if(Elapsed>=Duration) Outcome=Math.Abs(YourScore-RivalScore)<.05f?BattleOutcome.Draw:YourScore>RivalScore?BattleOutcome.Victory:BattleOutcome.Defeat;
        }
    }
}
