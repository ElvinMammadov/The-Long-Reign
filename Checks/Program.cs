using System;
using LongReign;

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
    static void Main()
    {
        BattleChecks.Run();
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
