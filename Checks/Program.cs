using System;
using WarsOfTheNomads;

static class Program
{
    static void Check(bool ok, string why) { if (!ok) throw new Exception(why); }
    static bool Equal(Supplies a, Supplies b) => a.Grain == b.Grain && a.Herd == b.Herd;
    static void Receipt(CampTurn t, Season season, Destination site, Supplies before, Supplies after, int travel, int shortfall = 0)
    {
        var r = t.LastTurn;
        Check(r != null && r.Season == season && r.Site.Name == t.Describe(site).Name &&
            Equal(r.Before,before) && Equal(r.After,after) && r.Travel == travel && r.Shortfall == shortfall, "Incorrect receipt: " + season);
    }
    static void ClaimChecks()
    {
        CampTurn Summer(Destination start){var t=new CampTurn();t.Select(start);Check(t.EndSeason() && t.Claim==PastureClaim.Offered,"Claim appears");return t;}
        var pay=Summer(Destination.TownMarket);Check(pay.PayForAccess() && !pay.PayForAccess() && pay.Stores.Grain==5 && pay.Current==Season.Summer && pay.CampLocation==Destination.TownMarket,"Pay once");
        var leave=Summer(Destination.UpperPasture);Check(!leave.PayForAccess() && leave.Stores.Grain==4 && leave.YieldPasture() && !leave.BeginClaimBattle(),"Short of grain / yield");
        leave.Select(Destination.UpperPasture);Check(!leave.EndSeason(),"Closed pasture");leave.Select(Destination.TownMarket);Check(leave.EndSeason() && leave.Current==Season.Autumn && !leave.ClaimPending,"Alternative route");
        foreach(var outcome in new[]{BattleOutcome.Victory,BattleOutcome.Withdrawal,BattleOutcome.Defeat,BattleOutcome.Draw}){
            var t=Summer(Destination.RiverMeadow);Check(t.BeginClaimBattle() && !t.BeginClaimBattle() && t.BeforeBattle.Value.stores.Grain==5,"Snapshot");
            t.Select(Destination.TownMarket);Check(!t.EndSeason() && !t.PayForAccess() && !t.YieldPasture() && !t.FinishClaimBattle(BattleOutcome.InPlay,2) && !t.FinishClaimBattle(outcome,4),"Frozen until valid result");
            Check(t.FinishClaimBattle(outcome,1) && !t.FinishClaimBattle(outcome,3) && t.MountedSquads==1 && !t.BeforeBattle.HasValue && t.Current==Season.Summer && t.CampLocation==Destination.RiverMeadow && Equal(t.Stores,new Supplies(5,7)),"One result, no season cost");
            Check(t.UpperOpen==(outcome==BattleOutcome.Victory),"Access tracks result");t.Select(Destination.RiverMeadow);Check(t.EndSeason() && !t.ClaimPending,"Playable after return");
        }
        Console.WriteLine("PASS: pay, insufficient grain, yield, victory, defeat, draw, withdrawal, freeze, survivors and one-shot settlement.");
    }
    // Ends seasons at the given sites, settling the summer claim by victory on the way.
    static CampTurn Reach(params Destination[] sites)
    {
        var t=new CampTurn();
        foreach(var site in sites){
            if(t.ClaimPending)Check(t.BeginClaimBattle() && t.FinishClaimBattle(BattleOutcome.Victory,3),"Settle claim");
            t.Select(site);Check(t.EndSeason(),"Reach "+site);
        }
        if(t.ClaimPending)Check(t.BeginClaimBattle() && t.FinishClaimBattle(BattleOutcome.Victory,3),"Settle claim");
        return t;
    }
    static void EconomyChecks()
    {
        const Destination Up=Destination.UpperPasture, River=Destination.RiverMeadow, Town=Destination.TownMarket;
        // Produce: herd 5 sells wool for 2 in spring; pastures earn nothing; previewing earns nothing.
        var t=new CampTurn();t.Select(Town);Check(t.MarketSilver(Town)==2 && t.MarketSilver(Up)==0 && t.Silver==0 && !t.BuyGrain(),"Spring wool preview");
        Check(t.EndSeason() && t.Silver==2 && t.LastTurn.Silver==2 && Equal(t.Stores,new Supplies(10,4)),"Spring wool sold once");
        // Summer dairy is herd/3, autumn horses herd/2, winter nothing.
        t=Reach(Up);Check(t.Silver==0 && t.Stores.Herd==8 && t.MarketSilver(Town)==2,"Summer dairy");
        t=Reach(Up,Up);Check(t.Stores.Herd==12 && t.MarketSilver(Town)==6,"Autumn horses");
        t=Reach(Up,Up,Town);Check(t.Silver==6 && t.Current==Season.Winter && t.MarketSilver(Town)==0,"No winter produce");
        // Buying grain: only camped at the market, one silver each, never below zero, no season spent.
        Check(t.CanBuyGrain && t.BuyGrain() && t.BuyGrain() && t.Silver==4 && Equal(t.Stores,new Supplies(8,11)) && t.Current==Season.Winter,"Buy grain");
        t.Select(River);Check(Equal(t.Preview(),new Supplies(2,11)),"Bought grain counts toward winter");
        for(int i=0;i<9;i++)t.BuyGrain();Check(t.Silver==0 && t.Stores.Grain==12 && !t.CanBuyGrain,"Silver never negative");
        t=Reach(Town,River);Check(t.Silver==2 && !t.BuyGrain(),"No purchase away from the market");
        // Raid: not in spring, once a year, frozen while in battle, plunder only on victory.
        t=new CampTurn();Check(!t.CanRaid && !t.BeginRaid(),"No spring raid");
        t=new CampTurn();t.Select(River);t.EndSeason();Check(t.ClaimPending && !t.BeginRaid(),"Settle the claim before raiding");
        foreach(var outcome in new[]{BattleOutcome.Victory,BattleOutcome.Withdrawal,BattleOutcome.Defeat,BattleOutcome.Draw}){
            t=Reach(Town);var before=t.Stores;t.Select(Town);
            Check(t.CanRaid && t.BeginRaid() && !t.BeginRaid() && t.Busy,"Raid begins once");
            t.Select(River);Check(!t.EndSeason() && !t.BuyGrain() && !t.FinishRaid(BattleOutcome.InPlay,2) && !t.FinishRaid(outcome,4) && !t.FinishRaid(outcome,-1),"Frozen until a valid result");
            Check(t.FinishRaid(outcome,2) && !t.FinishRaid(outcome,2) && !t.CanRaid && t.Raid==RaidState.Done && t.MountedSquads==2 && t.Current==Season.Summer,"One result, no season spent");
            bool won=outcome==BattleOutcome.Victory;
            Check(t.Silver==2+(won?CampTurn.RaidSilver:0) && Equal(t.Stores,new Supplies(before.Grain+(won?CampTurn.RaidGrain:0),before.Herd)),"Plunder only on victory");
            // The market shuts for this season and the next, then reopens.
            Check(!t.MarketOpen && t.Order==null && !t.BuyGrain(),"Market shut, market order dropped");
            t.Select(Town);Check(t.Order==null && !t.EndSeason(),"Cannot order the shut market");
            t.Select(River);Check(t.EndSeason() && !t.MarketOpen && t.Current==Season.Autumn,"Shut through the next season");
            t.Select(Town);Check(t.Order==null,"Still shut in autumn");
            t.Select(River);Check(t.EndSeason() && t.MarketOpen && t.Current==Season.Winter && !t.CanRaid,"Reopens for winter; no winter raid");
            t.Select(Town);Check(t.Order==Town && t.EndSeason() && t.Complete,"Year completes");
        }
        // Survivors never exceed the squads the camp brought.
        t=new CampTurn();t.Select(River);t.EndSeason();Check(t.BeginClaimBattle() && t.FinishClaimBattle(BattleOutcome.Defeat,1),"Lose squads");
        Check(t.BeginRaid() && t.FinishRaid(BattleOutcome.Victory,3) && t.MountedSquads==1,"Raid cannot add squads");
        t=new CampTurn();t.Select(River);t.EndSeason();t.BeginClaimBattle();t.FinishClaimBattle(BattleOutcome.Defeat,0);Check(!t.CanRaid,"No riders, no raid");
        // An autumn raid keeps the market shut through winter.
        t=Reach(River,River);Check(t.BeginRaid() && t.FinishRaid(BattleOutcome.Defeat,3),"Autumn raid");t.Select(River);t.EndSeason();Check(t.Current==Season.Winter && !t.MarketOpen,"Autumn raid shuts the winter market");
        Console.WriteLine("PASS: seasonal produce, grain purchases, one raid a year, plunder, lost squads and the market shutting and reopening.");
    }
    static void Main()
    {
        BattleChecks.Run();
        ClaimChecks();
        EconomyChecks();
        var spring = new[] { new Supplies(4,8), new Supplies(5,7), new Supplies(10,4) };
        var summer = new[] { new Supplies(-2,4), new Supplies(0,2), new Supplies(3,-1) };
        int routes = 0, shortages = 0, covered = 0;
        var harvest = new[] { new Supplies(0,2), new Supplies(2,0), new Supplies(5,-1) };
        var winter = new[] { new Supplies(0,0), new Supplies(1,0), new Supplies(3,-1) };
        foreach (Destination from in Enum.GetValues(typeof(Destination)))
        foreach (Destination to in Enum.GetValues(typeof(Destination)))
        foreach (Destination a in Enum.GetValues(typeof(Destination)))
        foreach (Destination w in Enum.GetValues(typeof(Destination))) {
            var t = new CampTurn(); var first = spring[(int)from];
            t.Select((Destination)99); Check(t.Order == null && !t.EndSeason(),"No invalid order");
            t.Select(Destination.RiverMeadow); t.Select(from);
            Check(t.Current == Season.Spring && Equal(t.Stores,new Supplies(6,5)) && t.CampLocation == null && Equal(t.Preview(),first), "Spring preview");
            Check(t.EndSeason() && t.Current == Season.Summer && t.CampLocation == from && Equal(t.Stores,first) && !t.EndSeason(),"Summer arrival / no double tap");
            Receipt(t,Season.Spring,from,new Supplies(6,5),first,0);
            Check(t.BeginClaimBattle() && t.FinishClaimBattle(BattleOutcome.Victory,3),"Secure pasture before testing seasonal yields");
            t.Select(Destination.UpperPasture); t.Select(to);
            var delta = summer[(int)to]; var expected = new Supplies(first.Grain + delta.Grain - (from==to?0:1),first.Herd+delta.Herd);
            Check(Equal(t.Stores,first) && t.CampLocation==from && Equal(t.Preview(),expected),"Summer preview");
            Check(t.EndSeason() && t.Current==Season.Autumn && !t.Complete && Equal(t.Stores,expected) && t.CampLocation==to,"Autumn arrival");
            Receipt(t,Season.Summer,to,first,expected,from==to?0:1);
            Check(!t.EndSeason(),"Autumn requires a new order");
            t.Select(a); var h = harvest[(int)a];
            var harvested = new Supplies(expected.Grain + h.Grain - (a==to?0:1),expected.Herd+h.Herd);
            Check(Equal(t.Preview(),harvested) && t.EndSeason() && t.Current==Season.Winter && Equal(t.Stores,harvested),"Harvest");
            Receipt(t,Season.Autumn,a,expected,harvested,to==a?0:1);
            Check(!t.EndSeason(),"No repeated winter commit"); t.Select(Destination.RiverMeadow); t.Select(w);
            var y=winter[(int)w]; int grain=harvested.Grain+y.Grain-(w==a?0:1)-6;
            int shortfall=Math.Max(0,-grain);
            var closing=new Supplies(Math.Max(0,grain),Math.Max(0,harvested.Herd+y.Herd-shortfall));
            Check(Equal(t.Preview(out var forecastShort),closing) && forecastShort==shortfall && Equal(t.Stores,harvested),"Winter forecast");
            Check(t.EndSeason() && t.Complete && t.CampLocation==w && Equal(t.Stores,closing),"Winter settlement");
            t.Select(from); Check(t.Order==null && !t.EndSeason() && Equal(t.Stores,closing),"Cannot collect twice");
            Receipt(t,Season.Winter,w,harvested,closing,a==w?0:1,shortfall);
            routes++; if(shortfall>0) shortages++; else covered++;
        }
        Check(routes==81 && shortages>0 && covered>0,"Expected both winter outcomes");
        Console.WriteLine($"PASS: {routes} full-year routes; {covered} winters covered, {shortages} shortages; previews and duplicate commits checked.");
    }
}
