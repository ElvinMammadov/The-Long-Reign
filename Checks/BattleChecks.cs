using System;
using WarsOfTheNomads;
static class BattleChecks
{
    static void Expect(bool ok,string msg){if(!ok)throw new Exception(msg);}
    static void Finish(BannerBattle b){for(int i=0;i<1600 && b.Outcome==BattleOutcome.InPlay;i++) b.Step(.05f);}
    public static void Run(){
        var b=new BannerBattle(); b.Order(.5f,.5f); b.Select(3); Expect(b.Selected==-1,"Cannot command rivals");
        for(int i=0;i<3;i++){b.Select(i);b.Order(.45f,.4f+.1f*i);}
        float x=b.Units[2].X; b.TogglePause(); b.Order(.8f,.1f); b.Step(.05f);
        Expect(b.Elapsed==0 && b.Units[2].X==x && b.Units[2].GoalX==.45f,"Pause freezes time and orders");
        b.TogglePause();Finish(b); Expect(b.Outcome==BattleOutcome.Victory && b.YourSurvivors==3,"Banner victory");
        b.Withdraw();float time=b.Elapsed;b.Step(.05f);Expect(b.Elapsed==time && b.Outcome==BattleOutcome.Victory,"Outcome is final");
        var idle=new BannerBattle();Finish(idle);Expect(idle.Outcome==BattleOutcome.Defeat && idle.RivalScore==BannerBattle.Hold,"Uncontested rival wins");
        var lone=new BannerBattle();lone.Select(0);lone.Order(.5f,.5f);Finish(lone);Expect(lone.YourSurvivors==2 && lone.Selected==-1,"Outnumbered squad loses morale and leaves");
        var retreat=new BannerBattle();retreat.TogglePause();retreat.Withdraw();Expect(retreat.Outcome==BattleOutcome.Withdrawal && retreat.YourSurvivors==3,"Withdraw while paused");
        Console.WriteLine("PASS: selection, orders, pause/resume, rival movement, morale, victory, defeat, withdrawal and final results.");
    }
}
