using System;
using LongReign;

static class Program
{
    static void Check(bool expected, string message)
    { if (!expected) throw new Exception(message); }
    static void Main()
    {
        var fixtures = new[] { (Destination.UpperPasture,4,8), (Destination.RiverMeadow,5,7), (Destination.TownMarket,10,4) };
        foreach (var (target,grain,herd) in fixtures) {
            var turn = new CampTurn();
            Check(!turn.EndSpring() && !turn.IsSummer, "No unselected commit");
            turn.Select((Destination)99); Check(turn.Order == null, "Unknown site");
            turn.Select(Destination.RiverMeadow); turn.Select(target);
            Check(turn.Order == target && turn.CampLocation == null && turn.Stores.Grain == 6 && turn.Stores.Herd == 5, "Selection must not spend");
            var preview = turn.Preview(); Check(preview.Grain == grain && preview.Herd == herd, "Preview balance");
            Check(turn.EndSpring() && turn.IsSummer && turn.CampLocation == target, "Arrival");
            turn.Select(Destination.UpperPasture); Check(!turn.EndSpring() && turn.Order == null, "Summer is terminal");
            Check(turn.CampLocation == target && turn.Stores.Grain == preview.Grain && turn.Stores.Herd == preview.Herd, "Commit once");
        }
        Console.WriteLine("PASS: all three destinations, revised orders, previews, arrival, and duplicate-input guards.");
    }
}
