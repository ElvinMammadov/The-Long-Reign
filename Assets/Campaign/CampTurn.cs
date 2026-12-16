using System;

namespace LongReign
{
    public enum Destination { UpperPasture, RiverMeadow, TownMarket }

    public readonly struct Supplies
    {
        public readonly int Grain, Herd;
        public Supplies(int grain, int herd) { Grain = grain; Herd = herd; }
    }

    // Prototype balance, not historical prices. The map and ledger read this same table.
    public sealed class Site
    {
        public readonly string Name, Note;
        public readonly int GrainChange, HerdChange;
        public Site(string name, string note, int grain, int herd)
        { Name = name; Note = note; GrainChange = grain; HerdChange = herd; }
    }

    public sealed class CampTurn
    {
        private static readonly Site[] Sites = {
            new Site("Upper pasture", "The longer climb costs grain but brings the flock to fresh grass.", -2, 3),
            new Site("River meadow", "Stay close to water. The short journey uses fewer stores.", -1, 2),
            new Site("Town market", "Trade part of the flock for grain to put into storage.", 4, -1)
        };
        public Supplies Stores { get; private set; } = new Supplies(6, 5);
        public Destination? Order { get; private set; }
        public Destination? CampLocation { get; private set; }
        public bool IsSummer => CampLocation.HasValue;
        public static Site Describe(Destination site) => Sites[(int)site];
        public void Select(Destination site)
        {
            if (!IsSummer && Enum.IsDefined(typeof(Destination), site)) Order = site;
        }
        public Supplies Preview()
        {
            if (IsSummer || !Order.HasValue) return Stores;
            var rule = Describe(Order.Value);
            return new Supplies(Stores.Grain + rule.GrainChange, Stores.Herd + rule.HerdChange);
        }
        public bool EndSpring()
        {
            if (IsSummer || !Order.HasValue) return false;
            Stores = Preview(); CampLocation = Order; Order = null;
            return true;
        }
    }
}
