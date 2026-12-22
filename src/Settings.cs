using System;
using BepInEx.Configuration;

namespace Spool
{
    public enum ReplenishCost
    {
        Free,
        ShellShards,
    }

    public enum ReplenishAmount
    {
        Percentage,
        AllAtOnce,
    }

    public enum CocoonLocation
    {
        PreviousDeath,
        LastDeath,
        NearRespawn,
    }

    public enum BlurQuality
    {
        Vanilla,
        Off,
        Medium,
        High,
        VeryHigh,
    }

    public enum CrossStitchRefund
    {
        Off,
        OnSuccess,
        OnFail,
    }

    public enum QuestHelp
    {
        Off,
        AutoComplete,
        OnePickup,
        Multiplier,
    }

    public enum MultibindSplit
    {
        OneOneTwo,
        OneTwoOne,
    }

    /// <summary>All config entries. Section names mirror the in-game menu (Tools.*, Collectibles.*).</summary>
    internal static class Settings
    {
        // Tools: Compass
        public static ConfigEntry<bool> CompassFree;
        public static ConfigEntry<bool> CompassAutoEquip;
        public static ConfigEntry<bool> CompassWithoutOwning;

        // Tools: Magnetite Brooch
        public static ConfigEntry<bool> BroochFree;
        public static ConfigEntry<bool> BroochAutoEquip;
        public static ConfigEntry<bool> BroochWithoutOwning;
        public static ConfigEntry<bool> BroochShellShards;
        public static ConfigEntry<bool> BroochAutoPickup;

        // Tools: Longclaw
        public static ConfigEntry<bool> LongclawAutoEquip;
        public static ConfigEntry<bool> LongclawWithoutOwning;
        public static ConfigEntry<float> LongclawRange;

        // Tools: Refund & Replenish
        public static ConfigEntry<bool> RefundOnDeath;
        public static ConfigEntry<bool> ReplenishEnabled;
        public static ConfigEntry<float> ReplenishIdleSeconds;
        public static ConfigEntry<ReplenishCost> ReplenishCostMode;
        public static ConfigEntry<ReplenishAmount> ReplenishAmountMode;
        public static ConfigEntry<int> ReplenishPercent;
        public static ConfigEntry<float> ReplenishInterval;

        // Tools: All Tools Unlockable
        public static ConfigEntry<bool> UnlockSilkshots;
        public static ConfigEntry<bool> UnlockPurseOrSatchel;
        public static ConfigEntry<bool> UnlockCurveclaw;
        public static ConfigEntry<bool> UnlockDruidsEye;
        public static ConfigEntry<bool> UnlockClawMirror;
        public static ConfigEntry<bool> UnlockSnareSetter;
        public static ConfigEntry<bool> UnlockNeedlePhial;

        // Tools: Silkspeed Anklets
        public static ConfigEntry<bool> AnkletsAutoEquip;
        public static ConfigEntry<bool> AnkletsWithoutOwning;
        public static ConfigEntry<bool> AnkletsNoSilk;

        // Tools: Scuttlebrace
        public static ConfigEntry<bool> ScuttlebraceFree;
        public static ConfigEntry<bool> ScuttlebraceAutoEquip;
        public static ConfigEntry<bool> ScuttlebraceWithoutOwning;

        // Collectibles: Rosaries
        public static ConfigEntry<float> RosaryMultiplier;
        public static ConfigEntry<bool> RosariesNeverLost;
        public static ConfigEntry<int> RosariesKeepPercent;
        public static ConfigEntry<CocoonLocation> CocoonPlacement;

        // Collectibles: Shell Shards
        public static ConfigEntry<float> ShardMultiplier;
        public static ConfigEntry<bool> ShardsUncapped;

        // Tools: Injector Band, Wreath of Purity
        public static ConfigEntry<bool> InjectorBandAutoEquip;
        public static ConfigEntry<bool> InjectorBandWithoutOwning;
        public static ConfigEntry<bool> WreathAutoEquip;
        public static ConfigEntry<bool> WreathWithoutOwning;
        public static ConfigEntry<bool> WreathNoDecay;

        // Crests
        public static ConfigEntry<float> WitchBindSize;
        public static ConfigEntry<float> WitchBindSizeLongclaw;
        public static ConfigEntry<bool> AnyColourSlots;

        // Silk
        public static ConfigEntry<int> SilkPerHit;
        public static ConfigEntry<int> ExtraSilkHearts;
        public static ConfigEntry<int> NeedleParrySilk;
        public static ConfigEntry<int> CrossStitchSilk;
        public static ConfigEntry<bool> ClawlineNoSilk;

        // Masks
        public static ConfigEntry<bool> MaskRegen;
        public static ConfigEntry<float> MaskRegenDelay;
        public static ConfigEntry<float> MaskRegenInterval;
        public static ConfigEntry<bool> NoDoubleDamage;

        // Collectibles: enemy drops
        public static ConfigEntry<bool> EnemyRosaries;
        public static ConfigEntry<int> HealthPerRosary;
        public static ConfigEntry<bool> EnemyShards;
        public static ConfigEntry<int> HealthPerShard;

        // Map
        public static ConfigEntry<bool> MapWithoutQuill;
        public static ConfigEntry<bool> MapAutoMapScene;
        public static ConfigEntry<bool> MapWithoutRegionMap;
        public static ConfigEntry<bool> MapRevealRoughRegion;

        // Wishes
        public static ConfigEntry<bool> DeliveryNoDamage;
        public static ConfigEntry<bool> DeliveryNoTimer;

        // Cosmetics
        public static ConfigEntry<bool> SkipIntro;
        public static ConfigEntry<BlurQuality> Blur;
        public static ConfigEntry<bool> NoVignette;
        public static ConfigEntry<bool> NoFlashes;

        /// <summary>Raised after any setting changes (menu or config file).</summary>
        public static event Action Changed;

        // Silk: Cross Stitch refund mode
        public static ConfigEntry<CrossStitchRefund> CrossStitchMode;

        // Crests: all crests crit, Shaman dive bind
        public static ConfigEntry<bool> CritAllCrests;
        public static ConfigEntry<float> CritChanceBonus;
        public static ConfigEntry<bool> ShamanDiveBind;
        public static ConfigEntry<float> PogoAngle;

        // Bind
        public static ConfigEntry<bool> BindFullHeal;
        public static ConfigEntry<int> BindExtraMasks;
        public static ConfigEntry<int> BindSilkCost;
        public static ConfigEntry<bool> BindSuture;
        public static ConfigEntry<MultibindSplit> SutureMultibind;
        public static ConfigEntry<bool> SutureWitch;
        public static ConfigEntry<bool> SutureBeast;
        public static ConfigEntry<bool> SutureShaman;
        public static ConfigEntry<bool> SutureMaggot;
        public static ConfigEntry<bool> SutureLifeblood;

        // Tools: Flea Brew, Flintslate, sprint throw
        public static ConfigEntry<bool> FleaBrewLonger;
        public static ConfigEntry<float> FleaBrewSeconds;
        public static ConfigEntry<bool> FleaBrewNoFlash;
        public static ConfigEntry<bool> FlintslateLonger;
        public static ConfigEntry<float> FlintslateSeconds;
        public static ConfigEntry<bool> FlintslateNoFlash;
        public static ConfigEntry<bool> ThrowWhileSprinting;

        // Journal
        public static ConfigEntry<bool> JournalOneKill;
        public static ConfigEntry<bool> FarsightAlways;

        // Wishes: quests
        public static ConfigEntry<QuestHelp> QuestMode;
        public static ConfigEntry<int> QuestMultiplier;

        // Map: Shakra
        public static ConfigEntry<bool> ShakraAlwaysOnsite;

        // Flea Festival
        public static ConfigEntry<float> JuggleScore;
        public static ConfigEntry<float> DodgeScore;
        public static ConfigEntry<float> BounceScore;
        public static ConfigEntry<float> JuggleSpeed;
        public static ConfigEntry<float> DodgeSpeed;
        public static ConfigEntry<float> BounceSpeed;

        // Menus
        public static ConfigEntry<bool> ReturnToBench;
        public static ConfigEntry<bool> ExtraSavePages;
        public static ConfigEntry<bool> NoSliderStickSnap;
        public static ConfigEntry<bool> SaveFileManager;
        public static ConfigEntry<int> MoveFrom;
        public static ConfigEntry<int> MoveTo;

        // HUD
        public static ConfigEntry<bool> AutoHideHud;
        public static ConfigEntry<float> AutoHideOpacity;
        public static ConfigEntry<float> AutoHideFadeSeconds;
        public static ConfigEntry<float> AutoHideLinger;
        public static ConfigEntry<float> AutoHideEnemyDistance;
        public static ConfigEntry<int> AutoHideHealthPercent;
        public static ConfigEntry<int> AutoHideSilkPercent;
        public static ConfigEntry<bool> RecentItems;
        public static ConfigEntry<int> RecentItemsCount;

        // Cosmetics: world rumble
        public static ConfigEntry<bool> NoWorldRumble;

        public static void Bind(ConfigFile cfg)
        {
            const string compass = "Tools.Compass";
            CompassFree = cfg.Bind(compass, "FreeToBuy", false, "The compass costs nothing in the shop.");
            CompassAutoEquip = cfg.Bind(compass, "AutoEquip", false, "Once owned, the compass works without taking a slot on a crest.");
            CompassWithoutOwning = cfg.Bind(compass, "WithoutOwning", false, "The compass works without a crest slot even before you own it.");

            const string brooch = "Tools.MagnetiteBrooch";
            BroochFree = cfg.Bind(brooch, "FreeToBuy", false, "The Magnetite Brooch costs nothing in the shop.");
            BroochAutoEquip = cfg.Bind(brooch, "AutoEquip", false, "Once owned, the brooch works without taking a slot on a crest.");
            BroochWithoutOwning = cfg.Bind(brooch, "WithoutOwning", false, "The brooch works without a crest slot even before you own it.");
            BroochShellShards = cfg.Bind(brooch, "AttractShellShards", false, "The brooch also works on shell shards, not only rosaries.");
            BroochAutoPickup = cfg.Bind(brooch, "AutoPickup", false, "Instead of pulling loot towards you, the brooch picks it up right away.");

            const string longclaw = "Tools.Longclaw";
            LongclawAutoEquip = cfg.Bind(longclaw, "AutoEquip", false, "Once owned, the Longclaw works without taking a slot on a crest.");
            LongclawWithoutOwning = cfg.Bind(longclaw, "WithoutOwning", false, "The Longclaw works without a crest slot even before you own it.");
            LongclawRange = cfg.Bind(longclaw, "Range", 1.25f, new ConfigDescription(
                "Needle range multiplier while the Longclaw is active. 1.25 is the game's own value.",
                new AcceptableValueRange<float>(1f, 2.5f)));

            const string refund = "Tools.RefundAndReplenish";
            RefundOnDeath = cfg.Bind(refund, "RefundOnDeath", false,
                "When you die, tools used since you last rested at a bench are given back for free.");
            ReplenishEnabled = cfg.Bind(refund, "ReplenishWhenIdle", false,
                "Equipped tools refill once you have not used any tool for a while. Moving and fighting with the needle do not count.");
            ReplenishIdleSeconds = cfg.Bind(refund, "IdleSeconds", 30f, new ConfigDescription(
                "Seconds without using any tool before tools start to refill.", new AcceptableValueRange<float>(5f, 120f)));
            ReplenishCostMode = cfg.Bind(refund, "Cost", ReplenishCost.ShellShards,
                "Free: refilling costs nothing. ShellShards: refilling costs what the game charges at a bench.");
            ReplenishAmountMode = cfg.Bind(refund, "Amount", ReplenishAmount.Percentage,
                "Percentage: refill a part of the tool every interval. AllAtOnce: refill the tool fully in one go.");
            ReplenishPercent = cfg.Bind(refund, "Percent", 25, new ConfigDescription(
                "Percentage of the tool's capacity refilled each interval (Percentage mode).", new AcceptableValueRange<int>(5, 100)));
            ReplenishInterval = cfg.Bind(refund, "IntervalSeconds", 5f, new ConfigDescription(
                "Seconds between refills (Percentage mode).", new AcceptableValueRange<float>(1f, 30f)));

            const string unlock = "Tools.AllToolsUnlockable";
            UnlockSilkshots = cfg.Bind(unlock, "Silkshots", false, "Owning one Silkshot unlocks the other two.");
            UnlockPurseOrSatchel = cfg.Bind(unlock, "PurseOrSatchel", false, "Owning Dead Bug's Purse or the Shell Satchel unlocks the other.");
            UnlockCurveclaw = cfg.Bind(unlock, "Curveclaw", false, "Upgrading to the Curvesickle gives the Curveclaw back.");
            UnlockDruidsEye = cfg.Bind(unlock, "DruidsEye", false, "Upgrading to Druid's Eyes gives Druid's Eye back.");
            UnlockClawMirror = cfg.Bind(unlock, "ClawMirror", false, "Upgrading to Claw Mirrors gives the Claw Mirror back.");
            UnlockSnareSetter = cfg.Bind(unlock, "SnareSetter", false, "The Snare Setter comes back in Act 3.");
            UnlockNeedlePhial = cfg.Bind(unlock, "NeedlePhial", false, "The Needle Phial comes back once you have the Plasmium Gland.");

            const string anklets = "Tools.SilkspeedAnklets";
            AnkletsAutoEquip = cfg.Bind(anklets, "AutoEquip", false, "Once owned, the Silkspeed Anklets work without taking a slot on a crest.");
            AnkletsWithoutOwning = cfg.Bind(anklets, "WithoutOwning", false, "The Silkspeed Anklets work without a crest slot even before you own them.");
            AnkletsNoSilk = cfg.Bind(anklets, "NoSilkCost", false, "Sprinting with the anklets no longer drains silk.");

            const string scuttle = "Tools.Scuttlebrace";
            ScuttlebraceFree = cfg.Bind(scuttle, "FreeToBuy", false, "The Scuttlebrace costs nothing in the shop.");
            ScuttlebraceAutoEquip = cfg.Bind(scuttle, "AutoEquip", false, "Once owned, the Scuttlebrace works without taking a slot on a crest.");
            ScuttlebraceWithoutOwning = cfg.Bind(scuttle, "WithoutOwning", false, "The Scuttlebrace works without a crest slot even before you own it.");

            const string rosaries = "Collectibles.Rosaries";
            RosaryMultiplier = cfg.Bind(rosaries, "Multiplier", 1f, new ConfigDescription(
                "Multiplier for collected rosaries. Fractions round up or down at random so the average matches. " +
                "Rosary strings in shops cost the same multiple, so buying and breaking them gains nothing.",
                new AcceptableValueRange<float>(1f, 10f)));
            RosariesNeverLost = cfg.Bind(rosaries, "NeverPermanentlyLost", false,
                "Dying again before you reach your cocoon keeps part of the old cocoon's rosaries.");
            RosariesKeepPercent = cfg.Bind(rosaries, "KeepPercent", 100, new ConfigDescription(
                "How much of the old cocoon's rosaries is kept on another death.", new AcceptableValueRange<int>(1, 100)));
            CocoonPlacement = cfg.Bind(rosaries, "CocoonLocation", CocoonLocation.PreviousDeath,
                "PreviousDeath: the cocoon stays where it was until you collect it. LastDeath: it moves to where you died last. " +
                "NearRespawn: it appears next to the bench you respawn at.");

            EnemyRosaries = cfg.Bind(rosaries, "EnemyDrops", false, "Every enemy that drops no rosaries drops some, based on its health.");
            HealthPerRosary = cfg.Bind(rosaries, "HealthPerRosary", 5, new ConfigDescription(
                "Enemy health per rosary dropped.", new AcceptableValueRange<int>(1, 50)));

            const string shards = "Collectibles.ShellShards";
            ShardMultiplier = cfg.Bind(shards, "Multiplier", 1f, new ConfigDescription(
                "Multiplier for collected shell shards. Fractions round up or down at random so the average matches.",
                new AcceptableValueRange<float>(1f, 10f)));
            ShardsUncapped = cfg.Bind(shards, "Uncapped", false, "Removes the cap on how many shell shards you can carry.");
            EnemyShards = cfg.Bind(shards, "EnemyDrops", false, "Every enemy that drops no shell shards drops some, based on its health.");
            HealthPerShard = cfg.Bind(shards, "HealthPerShard", 5, new ConfigDescription(
                "Enemy health per shell shard dropped.", new AcceptableValueRange<int>(1, 50)));

            const string injector = "Tools.InjectorBand";
            InjectorBandAutoEquip = cfg.Bind(injector, "AutoEquip", false, "Once owned, the Injector Band works without taking a slot on a crest.");
            InjectorBandWithoutOwning = cfg.Bind(injector, "WithoutOwning", false, "The Injector Band works without a crest slot even before you own it.");

            WreathAutoEquip = cfg.Bind("Tools.WreathOfPurity", "AutoEquip", false, "Once owned, the Wreath of Purity works without taking a slot on a crest.");
            WreathWithoutOwning = cfg.Bind("Tools.WreathOfPurity", "WithoutOwning", false, "The Wreath of Purity works without a crest slot even before you own it.");
            WreathNoDecay = cfg.Bind("Tools.WreathOfPurity", "NoDecay", false,
                "The Wreath of Purity no longer wears out over time. Maggot hits still break it.");

            const string witch = "Crests.WitchCrest";
            WitchBindSize = cfg.Bind(witch, "BindSize", 1f, new ConfigDescription(
                "Size of the Witch Crest's bind tendrils. 1 is the game's own size.", new AcceptableValueRange<float>(1f, 3f)));
            WitchBindSizeLongclaw = cfg.Bind(witch, "BindSizeWithLongclaw", 1f, new ConfigDescription(
                "Size of the tendrils while the Longclaw is active.", new AcceptableValueRange<float>(1f, 3f)));
            AnyColourSlots = cfg.Bind("Crests.Slots", "AnyColour", false,
                "Blue and yellow tools also fit into an empty slot of the other colour when their own colour is full.");

            const string silk = "Silk.Regen";
            SilkPerHit = cfg.Bind(silk, "SilkPerHit", 1, new ConfigDescription(
                "Silk gained for each needle hit on an enemy. 1 is the game's own value.", new AcceptableValueRange<int>(1, 5)));
            ExtraSilkHearts = cfg.Bind(silk, "ExtraSilkHearts", 0, new ConfigDescription(
                "Silk Hearts added on top of the ones you own; each one regenerates one more silk.", new AcceptableValueRange<int>(0, 10)));
            const string parry = "Silk.Parry";
            NeedleParrySilk = cfg.Bind(parry, "NeedleParrySilk", 0, new ConfigDescription(
                "Silk gained when your needle clashes with an attack (0 turns it off).", new AcceptableValueRange<int>(0, 9)));
            CrossStitchMode = cfg.Bind(parry, "CrossStitchRefund", CrossStitchRefund.Off,
                "Off: vanilla. OnSuccess: silk back after a successful Cross Stitch parry. OnFail: silk back after a missed one.");
            CrossStitchSilk = cfg.Bind(parry, "CrossStitchSilk", 4, new ConfigDescription(
                "Silk refunded by Cross Stitch.", new AcceptableValueRange<int>(1, 9)));
            ClawlineNoSilk = cfg.Bind("Silk.Clawline", "NoSilkCost", false, "The Clawline no longer costs silk.");

            const string masks = "Masks.Regen";
            MaskRegen = cfg.Bind(masks, "Enabled", false, "Masks slowly come back when you have not been hit for a while.");
            MaskRegenDelay = cfg.Bind(masks, "DelaySeconds", 20f, new ConfigDescription(
                "Seconds without being hit before masks start to come back.", new AcceptableValueRange<float>(5f, 120f)));
            MaskRegenInterval = cfg.Bind(masks, "IntervalSeconds", 15f, new ConfigDescription(
                "Seconds between each mask that comes back.", new AcceptableValueRange<float>(1f, 60f)));
            NoDoubleDamage = cfg.Bind("Masks.Damage", "NoDoubleDamage", false, "Every enemy hit takes one mask at most.");

            const string map = "Map";
            MapWithoutQuill = cfg.Bind(map, "WithoutQuill", false, "Automatic mapping also works before you own a quill.");
            MapAutoMapScene = cfg.Bind(map, "AutoMapScene", false, "The room you are in is mapped right away, without resting at a bench.");
            MapWithoutRegionMap = cfg.Bind(map, "WithoutRegionMap", false, "Rooms are mapped automatically even before you bought the region's map.");
            MapRevealRoughRegion = cfg.Bind(map, "RevealRoughRegion", false, "Shows the rough map of the region you are in, even without buying it.");

            const string wishes = "Wishes.Deliveries";
            DeliveryNoDamage = cfg.Bind(wishes, "NoDamage", false, "Delivery packages no longer break from hits, walls, death or fast travel.");
            DeliveryNoTimer = cfg.Bind(wishes, "NoTimer", false, "Timed deliveries, like the Courier's Rasher, no longer run out.");

            const string cosmetics = "Cosmetics";
            SkipIntro = cfg.Bind(cosmetics, "SkipIntro", false, "The logo animation at game start plays instantly.");
            Blur = cfg.Bind(cosmetics, "BackgroundBlur", BlurQuality.Vanilla,
                "Vanilla: the game decides. Off: no background blur. Medium, High, VeryHigh: smoother, higher resolution blur.");
            NoVignette = cfg.Bind(cosmetics, "NoVignette", false, "Removes the dark vignette around Hornet.");
            NoFlashes = cfg.Bind(cosmetics, "NoFlashes", false, "Removes white flashes: hit flashes, bench flash, failed bind burst and skill prompt glow.");

            const string crit = "Crests.AllCrests";
            CritAllCrests = cfg.Bind(crit, "CriticalHits", false,
                "Every crest can land the Wanderer Crest's critical hits while you have 9 or more silk.");
            CritChanceBonus = cfg.Bind(crit, "CritChanceBonus", 0.25f, new ConfigDescription(
                "Added to the critical hit chance (0.25 = +25%).", new AcceptableValueRange<float>(0f, 1f)));
            PogoAngle = cfg.Bind("Crests.AllCrests", "PogoAngle", WidePogo.Vanilla, new ConfigDescription(
                "How far to the side of straight down the stick can point and still pogo. 0 = 45°, 0.333 = 60° (vanilla, the default), 0.5 = 67.5°, 1 = anywhere below horizontal.",
                new AcceptableValueRange<float>(0f, 1f)));
            ShamanDiveBind = cfg.Bind("Crests.ShamanCrest", "DiveBind", false,
                "The Shaman Crest's falling bind dives faster with the Injector Band, has no height limit and slams enemies on landing.");

            const string bind = "Bind";
            BindFullHeal = cfg.Bind(bind, "FullHeal", false,
                "Binding with any crest but Beast and Witch heals to full. Beast and Witch heal up to full too.");
            BindExtraMasks = cfg.Bind(bind, "ExtraMasks", 0, new ConfigDescription(
                "With FullHeal on: 0 heals to full, any other number heals that many masks on top.", new AcceptableValueRange<int>(0, 10)));
            BindSilkCost = cfg.Bind(bind, "SilkCost", 9, new ConfigDescription(
                "Silk needed to bind. 9 is the game's own cost.", new AcceptableValueRange<int>(1, 9)));
            const string suture = "Bind.SilkSuture";
            BindSuture = cfg.Bind(suture, "Enabled", false,
                "A healing bind gives 1 mask the moment it starts and the rest when it completes. Total healing stays the same.");
            SutureMultibind = cfg.Bind(suture, "MultibinderSplit", MultibindSplit.OneOneTwo,
                "How the Multibinder's 4 masks are split: 1 at the start, then 1 + 2 or 2 + 1.");
            SutureWitch = cfg.Bind(suture, "WitchCrest", false, "Witch Crest binds also heal 1 mask at the start.");
            SutureBeast = cfg.Bind(suture, "BeastCrest", false, "Beast Crest binds also heal 1 mask at the start.");
            SutureShaman = cfg.Bind(suture, "ShamanCrest", false, "Shaman Crest binds also heal 1 mask at the start.");
            SutureMaggot = cfg.Bind(suture, "Maggoted", false, "Binding while maggoted heals 1 mask at the start.");
            SutureLifeblood = cfg.Bind(suture, "Lifeblood", false, "Binding with lifeblood masks also heals 1 mask at the start.");

            const string brew = "Tools.FleaBrew";
            FleaBrewLonger = cfg.Bind(brew, "LongerDuration", false, "Flea Brew lasts for the time set below.");
            FleaBrewSeconds = cfg.Bind(brew, "DurationSeconds", 60f, new ConfigDescription(
                "Seconds Flea Brew lasts. The game's own duration is 10.", new AcceptableValueRange<float>(5f, 300f)));
            FleaBrewNoFlash = cfg.Bind(brew, "NoFlashing", false, "Hornet no longer flashes while Flea Brew is active.");
            const string flint = "Tools.Flintslate";
            FlintslateLonger = cfg.Bind(flint, "LongerDuration", false, "Flintslate and Pollip Pouch needle coatings last for the time set below.");
            FlintslateSeconds = cfg.Bind(flint, "DurationSeconds", 60f, new ConfigDescription(
                "Seconds the needle coating lasts.", new AcceptableValueRange<float>(5f, 300f)));
            FlintslateNoFlash = cfg.Bind(flint, "NoFlashing", false, "Hornet no longer flashes while the needle is coated.");
            ThrowWhileSprinting = cfg.Bind("Tools.Throwing", "WhileSprinting", false, "Tools can be thrown while sprinting.");

            JournalOneKill = cfg.Bind("Journal.HuntersJournal", "OneKill", false, "One kill completes an enemy's Hunter's Journal entry.");
            FarsightAlways = cfg.Bind("Journal.Farsight", "AlwaysOwned", false,
                "You have the completed Farsight, which shows completion in the inventory. Turning it off takes it back, unless you built it yourself.");

            const string quests = "Wishes.Quests";
            QuestMode = cfg.Bind(quests, "GatherAndHunt", QuestHelp.Off,
                "Help with gather and hunt wishes. AutoComplete: their targets are filled the moment you accept them. " +
                "OnePickup: one item or kill fills a target. Multiplier: items and kills count several times.");
            QuestMultiplier = cfg.Bind(quests, "Multiplier", 2, new ConfigDescription(
                "How many times each item or kill counts (Multiplier mode).", new AcceptableValueRange<int>(2, 10)));

            ShakraAlwaysOnsite = cfg.Bind("Map.Shakra", "AlwaysOnsite", false,
                "Shakra, the mapper, stays at every spot she visits instead of moving on.");

            const string festival = "FleaFestival";
            JuggleScore = cfg.Bind(festival, "JuggleScore", 1f, new ConfigDescription(
                "Multiplier for the scores to beat in Flea Juggling.", new AcceptableValueRange<float>(0.1f, 3f)));
            DodgeScore = cfg.Bind(festival, "DodgeScore", 1f, new ConfigDescription(
                "Multiplier for the scores to beat in Flea Dodging.", new AcceptableValueRange<float>(0.1f, 3f)));
            BounceScore = cfg.Bind(festival, "BounceScore", 1f, new ConfigDescription(
                "Multiplier for the scores to beat in Flea Bouncing.", new AcceptableValueRange<float>(0.1f, 3f)));
            JuggleSpeed = cfg.Bind(festival, "JuggleSpeed", 1f, new ConfigDescription(
                "Speed of the fleas in Flea Juggling. Applies when you enter the festival.", new AcceptableValueRange<float>(0.25f, 3f)));
            DodgeSpeed = cfg.Bind(festival, "DodgeSpeed", 1f, new ConfigDescription(
                "Speed of the fleas in Flea Dodging. Applies when you enter the festival.", new AcceptableValueRange<float>(0.25f, 3f)));
            BounceSpeed = cfg.Bind(festival, "BounceSpeed", 1f, new ConfigDescription(
                "Speed of the fleas in Flea Bouncing. Applies when you enter the festival.", new AcceptableValueRange<float>(0.25f, 3f)));

            ReturnToBench = cfg.Bind("Menus", "ReturnToBench", false,
                "Adds Return to Bench to the pause menu. It takes you to your bench like a death, without losing rosaries.");
            NoSliderStickSnap = cfg.Bind("Menus", "NoSliderStickSnap", false,
                "Pushing the right stick no longer snaps volume and other sliders to 0 or 10.");
            ExtraSavePages = cfg.Bind("Menus", "ExtraSavePages", false,
                "Up to 99 pages of 4 save slots. Press [ and ] on the save select screen to change the page.");
            SaveFileManager = cfg.Bind("Menus", "SaveFileManager", false,
                "Shows each save's name on the save select screen. Names are set, and saves moved, under Menus and Saves > Saves.");
            MoveFrom = cfg.Bind("Menus", "MoveFrom", 1, new ConfigDescription(
                "Save slot to move.", new AcceptableValueRange<int>(1, SaveManager.MaxSlot)));
            MoveTo = cfg.Bind("Menus", "MoveTo", 5, new ConfigDescription(
                "Slot to move it to. A save already there swaps places.", new AcceptableValueRange<int>(1, SaveManager.MaxSlot)));

            const string hide = "HUD.AutoHide";
            AutoHideHud = cfg.Bind(hide, "Enabled", false,
                "The HUD fades out while you explore and comes back near enemies, in fights, on hits, when values change or when low.");
            AutoHideOpacity = cfg.Bind(hide, "HiddenOpacity", 0f, new ConfigDescription(
                "Opacity of the hidden HUD. 0 is invisible.", new AcceptableValueRange<float>(0f, 1f)));
            AutoHideFadeSeconds = cfg.Bind(hide, "FadeSeconds", 0.5f, new ConfigDescription(
                "Seconds the fade-out takes.", new AcceptableValueRange<float>(0.1f, 3f)));
            AutoHideLinger = cfg.Bind(hide, "LingerSeconds", 5f, new ConfigDescription(
                "Seconds the HUD stays after the last enemy, hit or change.", new AcceptableValueRange<float>(0f, 30f)));
            AutoHideEnemyDistance = cfg.Bind(hide, "EnemyDistance", 25f, new ConfigDescription(
                "Distance within which an enemy on screen shows the HUD. About 25 is one screen.", new AcceptableValueRange<float>(5f, 100f)));
            AutoHideHealthPercent = cfg.Bind(hide, "ShowBelowHealthPercent", 50, new ConfigDescription(
                "The HUD stays while health is below this share of the maximum.", new AcceptableValueRange<int>(0, 100)));
            AutoHideSilkPercent = cfg.Bind(hide, "ShowBelowSilkPercent", 0, new ConfigDescription(
                "The HUD stays while silk is below this share of the maximum.", new AcceptableValueRange<int>(0, 100)));

            RecentItems = cfg.Bind("HUD.RecentItems", "Enabled", false, "Shows the items you picked up last in the top right corner.");
            RecentItemsCount = cfg.Bind("HUD.RecentItems", "Count", 5, new ConfigDescription(
                "How many recent items are shown.", new AcceptableValueRange<int>(1, 15)));

            NoWorldRumble = cfg.Bind(cosmetics, "NoWorldRumble", false, "Stops the random world rumbles (screen shake and sound) in Act 3.");

            cfg.SettingChanged += (_, _) => Changed?.Invoke();
        }
    }
}
