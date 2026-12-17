using System;

namespace LongReign
{
    public enum Destination { UpperPasture, RiverMeadow, TownMarket }
    public enum Season { Spring, Summer, Autumn, Winter }

    public readonly struct Supplies
    {
        public readonly int Grain, Herd;
        public Supplies(int grain, int herd) { Grain = grain; Herd = herd; }
    }

    // Seasonal yields before travel. Prototype values, not historical prices.
    public sealed class Site
    {
        public readonly string Name, Note;
        public readonly int GrainChange, HerdChange;
        public Site(string name, string note, int grain, int herd)
        { Name = name; Note = note; GrainChange = grain; HerdChange = herd; }
    }

    // Captured before the calendar advances: next season may have different site yields.
    public sealed class TurnReceipt
    {
        public readonly Season Season;
        public readonly Site Site;
        public readonly Supplies Before, After;
        public readonly int Travel, Shortfall;
        public TurnReceipt(Season season, Site site, Supplies before, Supplies after, int travel, int shortfall)
        { Season = season; Site = site; Before = before; After = after; Travel = travel; Shortfall = shortfall; }
    }

    public sealed class CampTurn
    {
        static readonly Site[] Spring = {
            new Site("Upper pasture", "The longer climb costs grain but brings the flock to fresh grass.", -2, 3),
            new Site("River meadow", "Stay close to water. The short journey uses fewer stores.", -1, 2),
            new Site("Town market", "Trade part of the flock for grain to put into storage.", 4, -1)
        };
        static readonly Site[] Summer = {
            new Site("Upper pasture", "Summer grass improves the herd by 4, using 2 grain.", -2, 4),
            new Site("River meadow", "Water and grazing improve the herd by 2 without using grain.", 0, 2),
            new Site("Town market", "Sell livestock for 3 grain at a cost of 1 herd condition.", 3, -1)
        };
        static readonly Site[] Autumn = {
            new Site("Upper pasture", "Late grazing improves herd condition by 2.", 0, 2),
            new Site("River meadow", "Gather 2 grain at the river harvest.", 2, 0),
            new Site("Town market", "Trade 1 herd condition for 5 grain before winter.", 5, -1)
        };
        static readonly Site[] Winter = {
            new Site("Upper pasture", "Shelter the flock. Rations come from your stores.", 0, 0),
            new Site("River meadow", "Gather 1 grain from the river settlement.", 1, 0),
            new Site("Town market", "Trade 1 herd condition for 3 grain before rations.", 3, -1)
        };
        static readonly Site[][] Seasons = { Spring, Summer, Autumn, Winter };
        public const int WinterRations = 6;
        public TurnReceipt LastTurn { get; private set; }
        public Season Current { get; private set; } = Season.Spring;
        public bool Complete { get; private set; }
        public Supplies Stores { get; private set; } = new Supplies(6, 5);
        public Destination? Order { get; private set; }
        public Destination? CampLocation { get; private set; }
        public Site Describe(Destination site) => Seasons[(int)Current][(int)site];
        public int TravelGrain(Destination site) => Current != Season.Spring && site != CampLocation ? 1 : 0;
        public void Select(Destination site)
        {
            if (!Complete && Enum.IsDefined(typeof(Destination), site)) Order = site;
        }
        public Supplies Preview() => Preview(out _);
        public Supplies Preview(out int shortfall)
        {
            shortfall = 0;
            if (!Order.HasValue) return Stores;
            var site = Order.Value;
            var rule = Describe(site);
            int grain = Stores.Grain + rule.GrainChange - TravelGrain(site);
            if (Current == Season.Winter) {
                grain -= WinterRations;
                shortfall = Math.Max(0, -grain);
            }
            return new Supplies(Math.Max(0, grain), Math.Max(0, Stores.Herd + rule.HerdChange - shortfall));
        }
        public bool EndSeason()
        {
            if (Complete || !Order.HasValue) return false;
            var site = Order.Value;
            var after = Preview(out int shortfall);
            LastTurn = new TurnReceipt(Current, Describe(site), Stores, after, TravelGrain(site), shortfall);
            Stores = after;
            CampLocation = Order; Order = null;
            if (Current == Season.Winter) Complete = true;
            else Current++;
            return true;
        }
    }
}
