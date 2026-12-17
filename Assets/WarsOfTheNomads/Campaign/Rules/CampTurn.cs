using System;

namespace WarsOfTheNomads
{
    public enum Destination { UpperPasture, RiverMeadow, TownMarket }
    public enum PastureClaim { Unseen, Offered, InBattle, Paid, Yielded, Won, Lost }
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
        // Private local accounts, separate from the mobile household. Grazing access
        // does not grant a land account. City governance can register one on acquisition.
        readonly System.Collections.Generic.Dictionary<string,(int grain,int silver)> holdings = new System.Collections.Generic.Dictionary<string,(int,int)>();
        public int Silver { get; private set; } // No silver income in the nomadic chapter.
        public bool TryGetHolding(string place,out (int grain,int silver) balance) => holdings.TryGetValue(place,out balance);
        public void RecordHolding(string place,int grain,int silver){if(string.IsNullOrWhiteSpace(place)||grain<0||silver<0)throw new ArgumentException("Invalid holding");holdings[place]=(grain,silver);}
        public const int GrazingFee = 5;
        public PastureClaim Claim { get; private set; }
        public int MountedSquads { get; private set; } = BannerBattle.PerSide;
        public bool ClaimPending => Claim == PastureClaim.Offered || Claim == PastureClaim.InBattle;
        public bool UpperOpen => Claim != PastureClaim.Yielded && Claim != PastureClaim.Lost;
        public bool PayForAccess(){
            if(Claim != PastureClaim.Offered || Stores.Grain < GrazingFee) return false;
            Stores = new Supplies(Stores.Grain-GrazingFee, Stores.Herd); Claim=PastureClaim.Paid; return true;
        }
        public bool YieldPasture(){if(Claim != PastureClaim.Offered)return false; Claim=PastureClaim.Yielded; return true;}
        // The campaign remains frozen in memory until the matching battle result returns.
        public (Season season, Destination? camp, Supplies stores, int squads)? BeforeBattle { get; private set; }
        public bool BeginClaimBattle(){
            if(Claim != PastureClaim.Offered)return false;
            BeforeBattle=(Current,CampLocation,Stores,MountedSquads); Claim=PastureClaim.InBattle;return true;
        }
        public bool FinishClaimBattle(BattleOutcome result,int survivors){
            if(Claim!=PastureClaim.InBattle || !BeforeBattle.HasValue || result==BattleOutcome.InPlay || !Enum.IsDefined(typeof(BattleOutcome),result) || survivors<0 || survivors>BeforeBattle.Value.squads)return false;
            MountedSquads=survivors; Claim=result==BattleOutcome.Victory?PastureClaim.Won:PastureClaim.Lost;BeforeBattle=null;return true;
        }
        public Site Describe(Destination site) => Seasons[(int)Current][(int)site];
        public int TravelGrain(Destination site) => Current != Season.Spring && site != CampLocation ? 1 : 0;
        public void Select(Destination site)
        {
            if (!Complete && !ClaimPending && (site!=Destination.UpperPasture || UpperOpen) && Enum.IsDefined(typeof(Destination), site)) Order = site;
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
            if (Complete || ClaimPending || !Order.HasValue) return false;
            var site = Order.Value;
            var after = Preview(out int shortfall);
            LastTurn = new TurnReceipt(Current, Describe(site), Stores, after, TravelGrain(site), shortfall);
            Stores = after;
            CampLocation = Order; Order = null;
            if (Current == Season.Winter) Complete = true;
            else { Current++; if(Current==Season.Summer && Claim==PastureClaim.Unseen) Claim=PastureClaim.Offered; }
            return true;
        }
    }
}
