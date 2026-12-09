using UnityEngine;

namespace Landscaper;

/// <summary>
/// Built-in pieces. Each entry is cloned as "Landscaper_{prefab}_{tool}" (scaled entries add their
/// display name), the name placed pieces are known by. Moving a prefab to a different tool is safe
/// (see DecorativePieceManager.RegisterAliases).
/// </summary>
public static class PieceCatalog
{
    public static IEnumerable<DecorativePieceDefinition> Entries() => Definitions(Groups);

    /// <summary>
    /// Pieces taken out of the menus. They're still registered, so copies already placed keep loading
    /// as Landscaper pieces and can be removed (with the remove button or landscaper_remove); left to
    /// the game they'd be objects nothing can remove.
    /// </summary>
    public static IEnumerable<DecorativePieceDefinition> Retired() => Definitions(RetiredGroups);

    private static readonly Group[] RetiredGroups =
    {
        new(BuildTool.Hammer, "Dungeon Decor",
            // The game keeps its model hidden (it only holds the egg in eagle nests), so it was invisible.
            E("Dragon Egg Cup", "dragoneggcup"),
            // Invisible when placed.
            E("Sunken Crypt Tower Wall", "SunkenKit_int_towerwall_LOD"))
    };

    private static IEnumerable<DecorativePieceDefinition> Definitions(IEnumerable<Group> groups)
    {
        foreach (var group in groups)
        {
            foreach (var entry in group.Entries)
            {
                yield return new DecorativePieceDefinition
                {
                    DisplayName = entry.Name,
                    PrefabName = entry.Prefab,
                    Description = entry.Description,
                    Tool = group.Tool,
                    Category = group.Category,
                    Scale = entry.Scale,
                    OnWater = entry.OnWater,
                    ListAfter = entry.ListAfter,
                    FunctionFrom = entry.FunctionFrom,
                    FormerNames = entry.FormerNames,
                    ExtraParts = entry.Parts,
                    Variant = entry.Variant,
                    LiftGate = entry.LiftGate
                };
            }
        }
    }

    /// <summary>The variant of a door that doesn't fill the room with smoke while open.</summary>
    public const string NoSmokeVariant = "NoSmoke";

    /// <summary>The variant of a fabric piece with its red fabric made white (see FabricWhitening).</summary>
    public const string WhiteVariant = "White";

    /// <summary>The white copy of a fabric piece, listed as "{name} (White)".</summary>
    private static Entry White(string name, string prefab) => E(name + " (White)", prefab, variant: WhiteVariant);

    private sealed class Entry
    {
        public Entry(string name, string prefab, string description, Vector3 scale, bool onWater, string? listAfter, string? functionFrom,
            string[] formerNames, string[] parts, string? variant, bool liftGate)
        {
            Variant = variant;
            LiftGate = liftGate;
            Parts = parts;
            FormerNames = formerNames;
            FunctionFrom = functionFrom;
            OnWater = onWater;
            ListAfter = listAfter;
            Name = name;
            Prefab = prefab;
            Description = description;
            Scale = scale;
        }

        public string Name { get; }
        public string Prefab { get; }
        public string Description { get; }
        public Vector3 Scale { get; }
        public bool OnWater { get; }
        public string? ListAfter { get; }
        public string? FunctionFrom { get; }
        public string[] FormerNames { get; }
        public string[] Parts { get; }
        public string? Variant { get; }
        public bool LiftGate { get; }
    }

    private sealed class Group
    {
        public Group(BuildTool tool, string category, params Entry[] entries)
        {
            Tool = tool;
            Category = category;
            Entries = entries;
        }

        public BuildTool Tool { get; }
        public string Category { get; }
        public Entry[] Entries { get; }
    }

    /// <param name="formerNames">
    /// Full names ("Landscaper_...") the piece was saved under before, when renaming a scaled variant or
    /// changing its prefab, so copies already placed keep loading. Moving a piece to another tool
    /// needs nothing here; see DecorativePieceManager.RegisterAliases.
    /// </param>
    /// <param name="parts">Prefabs whose models are added to this one at the same spot; see DecorativePieceDefinition.ExtraParts.</param>
    private static Entry E(string name, string prefab, string description = "", Vector3? scale = null, bool onWater = false,
        string? listAfter = null, string? functionFrom = null, string[]? formerNames = null, string[]? parts = null,
        string? variant = null, bool liftGate = false) =>
        new(name, prefab, description, scale ?? Vector3.one, onWater, listAfter, functionFrom, formerNames ?? Array.Empty<string>(),
            parts ?? Array.Empty<string>(), variant, liftGate);

    /// <summary>The parts of a whole Jotun statue other than its legs, optionally the big ones.</summary>
    private static string[] StatueParts(string suffix = "") =>
        new[] { "Feet", "Torso", "ArmR", "ArmL", "Sword", "Face", "Horn", "Horn2" }
            .Select(part => $"Morkhalla_StatuePiece{part}{suffix}").ToArray();

    private static readonly Group[] Groups =
    {
        new(BuildTool.Cultivator, "Trees",
            // Vanilla saplings that never grow: Landscaper pieces have no Plant component.
            E("Forever Beech Sapling", "Beech_Sapling", "A beech sapling that stays a sapling."),
            E("Forever Birch Sapling", "Birch_Sapling", "A birch sapling that stays a sapling."),
            E("Forever Oak Sapling", "Oak_Sapling", "An oak sapling that stays a sapling."),
            E("Forever Fir Sapling", "FirTree_Sapling", "A fir sapling that stays a sapling."),
            E("Forever Pine Sapling", "PineTree_Sapling", "A pine sapling that stays a sapling."),
            E("Forever Big Fir Sapling", "FirTree_big_Sapling", "A big fir sapling that stays a sapling."),
            E("Beech Tree", "Beech1", "A beech tree for woodland landscaping."),
            E("Small Beech Tree 1", "Beech_small1"), E("Small Beech Tree 2", "Beech_small2"),
            E("Birch Tree 1", "Birch1_aut", "A birch tree for woodland landscaping."), E("Birch Tree 2", "Birch2_aut"),
            E("Meadows Birch 1", "Birch1"), E("Meadows Birch 2", "Birch2"),
            E("Fir Tree", "FirTree", "A fir tree for woodland landscaping."),
            E("Small Fir", "FirTree_small"), E("Dead Small Fir", "FirTree_small_dead"), E("Big Fir", "FirTree_big"),
            E("Oak Tree", "Oak1", "An oak tree for woodland landscaping."),
            E("Pine Tree 1", "Pinetree_01", "A pine tree for woodland landscaping."), E("Pine Tree 2", "PineTree"),
            E("Swamp Tree", "SwampTree1"), E("Swamp Tree 2", "SwampTree2"), E("Dark Swamp Tree", "SwampTree2_darkland"),
            E("Snowy Pine", "Pinetree_Snow"), E("Dead Snowy Pine", "Pinetree_Snow_dead"),
            E("Snowy Fir", "SnowFirTree"), E("Snowy Fir 2", "SnowFirTree 2"), E("Small Snowy Fir", "SnowFirTree_small"),
            E("Yggdrasil Shoot 1", "YggaShoot1"), E("Yggdrasil Shoot 2", "YggaShoot2"), E("Yggdrasil Shoot 3", "YggaShoot3"),
            E("Small Yggdrasil Shoot", "YggaShoot_small1"),
            E("Ashlands Tree 1", "AshlandsTree1"), E("Ashlands Tree 2", "AshlandsTree3"), E("Ashlands Tree 3", "AshlandsTree4"),
            E("Ashlands Tree 4", "AshlandsTree5"), E("Ashlands Tree 5", "AshlandsTree6"), E("Large Ashlands Tree", "AshlandsTree6_big")),

        new(BuildTool.Cultivator, "Stumps & Logs",
            E("Beech Stump", "Beech_Stub"), E("Birch Stump", "BirchStub"), E("Fir Stump", "FirTree_Stub"),
            E("Oak Stump", "OakStub"), E("Pine Stump", "Pinetree_01_Stub"),
            E("Swamp Tree Stump", "SwampTree1_Stub"), E("Snowy Fir Stump", "FirTree_Snow_Stub"),
            E("Snowy Pine Stump", "Pinetree_Snow_Stub"), E("Yggdrasil Stump", "ShootStump"),
            E("Ashlands Stump 1", "AshlandsTreeStump1"), E("Ashlands Stump 2", "AshlandsTreeStump2"),
            E("Ashlands Stump 3", "AshlandsTreeStump3"),
            E("Old Fir Log", "FirTree_oldLog"), E("Old Pine Log", "PineTree_logOLD"),
            E("Old Snowy Fir Log", "FirTree_oldLog_deepnorth"), E("Hollow Log", "StumpLog")),

        new(BuildTool.Cultivator, "Plants",
            E("Raspberry Bush", "RaspberryBush", "A berry-bearing shrub that fits a cultivated garden."),
            E("Blueberry Bush", "BlueberryBush", "A bush that suits hedges and berry patches."),
            E("Cloudberry Bush", "CloudberryBush"), E("Lingonberry Bush", "LingonberryBush"),
            E("Bush", "Bush01"), E("Bush 2", "Bush02_en"), E("Heath Bush", "Bush01_heath"), E("Snowy Bush", "Bush01_deepnorth"),
            E("Shrub", "shrub_2"), E("Heath Shrub", "shrub_2_heath"),
            E("Dandelion", "Pickable_Dandelion", "A small floral accent for gardens and paths."),
            E("Thistle", "Pickable_Thistle"), E("Fiddlehead", "Pickable_Fiddlehead"),
            E("Wild Flax", "Pickable_Flax_Wild"), E("Wild Barley", "Pickable_Barley_Wild"),
            E("Mushroom", "Pickable_Mushroom"), E("Yellow Mushroom", "Pickable_Mushroom_yellow"),
            E("Blue Mushroom", "Pickable_Mushroom_blue"), E("Magecap", "Pickable_Mushroom_Magecap"),
            E("Jotun Puffs", "Pickable_Mushroom_JotunPuffs"), E("Glowing Mushroom", "GlowingMushroom"),
            E("Ashlands Fern", "FernAshlands"), E("Ashlands Fiddlehead Fern", "FernFiddleHeadAshlands"),
            E("Ashlands Bush 1", "AshlandsBush1"), E("Ashlands Bush 2", "AshlandsBush2"),
            E("Green Vines", "VineGreen"), E("Ash Vines", "VineAsh"), E("Vines", "vines"),
            E("Forever Green Vine Sapling", "VineGreen_sapling"), E("Forever Ash Vine Sapling", "VineAsh_sapling"),
            // Built from Valheim's clutter by ClutterPrefabs.
            E("Cattails", ClutterPrefabs.Prefix + "vass", "Reeds for pond and swamp edges."),
            E("Lily Pads", ClutterPrefabs.Prefix + "waterlilies", "Floats on the water surface.", onWater: true),
            E("Loose Stone", "Pickable_Stone"), E("Loose Rock", "Pickable_StoneRock"),
            E("Sulfur Rock", "Pickable_SulfurRock"), E("Flint", "Pickable_Flint"), E("Fallen Branch", "Pickable_Branch")),

        // Fully grown crops, ready to pick, and the seed stage that gives seeds.
        new(BuildTool.Cultivator, "Crops",
            // Seedlings that never grow: Landscaper pieces have no Plant component.
            E("Forever Carrot Seedling", "sapling_carrot"), E("Forever Turnip Seedling", "sapling_turnip"),
            E("Forever Onion Seedling", "sapling_onion"), E("Forever Barley Seedling", "sapling_barley"),
            E("Forever Flax Seedling", "sapling_flax"), E("Forever Kale Seedling", "sapling_Kale"),
            E("Forever Oat Seedling", "sapling_oat"), E("Forever Poteitr Seedling", "sapling_poteitr"),
            E("Forever Seed Carrot Seedling", "sapling_seedcarrot"), E("Forever Seed Turnip Seedling", "sapling_seedturnip"),
            E("Forever Seed Onion Seedling", "sapling_seedonion"), E("Forever Seed Kale Seedling", "sapling_seedkale"),
            E("Forever Jotun Puffs Seedling", "sapling_jotunpuffs"), E("Forever Magecap Seedling", "sapling_magecap"),
            E("Carrot", "Pickable_Carrot"), E("Turnip", "Pickable_Turnip"), E("Onion", "Pickable_Onion"),
            E("Barley", "Pickable_Barley"), E("Flax", "Pickable_Flax"), E("Kale", "Pickable_Kale"),
            E("Seed Carrot", "Pickable_SeedCarrot"), E("Seed Turnip", "Pickable_SeedTurnip"),
            E("Seed Onion", "Pickable_SeedOnion"), E("Seed Kale", "Pickable_SeedKale")),

        new(BuildTool.Cultivator, "Roots & Branches",
            E("Root 1", "root07"), E("Root 2", "root08"), E("Root 3", "root11"), E("Root 4", "root12"),
            E("Huge Root", "HugeRoot1"), E("Big Branch", "BigBranch"),
            E("Ashlands Branch 1", "AshlandsBranch1"), E("Ashlands Branch 2", "AshlandsBranch2"),
            E("Ashlands Branch 3", "AshlandsBranch3"),
            E("Root Wall", "HoleRock_rootWall1"), E("Root Floor", "HoleRock_rootFloor1"), E("Root Bush", "HoleRock_root1"),
            E("Root Bush 2", "HoleRock_rootBush1"), E("Yggdrasil Root", "YggdrasilRoot")),

        new(BuildTool.Hoe, "Rocks",
            E("Meadows Rock", "Rock_7_meadows", "A natural rock used for landscaping accents."),
            E("Boulder", "Rock_destructible", "A large stone centerpiece for rocky landscaping."),
            E("Rock 3", "Rock_3"), E("Rock 4", "Rock_4"), E("Rock 4 Plains", "Rock_4_plains"), E("Rock 7", "Rock_7"),
            E("Mountain Boulder", "rock1_mountain"), E("Mountain Boulder 2", "rock2_mountain"),
            E("Mountain Boulder 3", "rock3_mountain"), E("Mountain Boulder 4", "rock3_mountain_1"),
            E("Heath Boulder", "rock2_heath"), E("Heath Boulder 2", "rock4_heath"), E("Coastal Boulder", "rock4_coast"),
            E("Forest Boulder", "rock4_forest"), E("Big Rock", "BigRock"), E("Rock Formation", "rockformation1"),
            E("Tall Rock", "highstone"), E("Tall Rock 2", "highstone_2"),
            E("Wide Stone", "widestone"), E("Wide Stone 2", "widestone_2"),
            E("Snowy Rock 3", "Rock_3_deepnorth"), E("Snowy Rock 4", "Rock_4_deepnorth"), E("Snowy Rock 7", "Rock_7_deepnorth"),
            E("Dolmen 1", "RockDolmen_1"), E("Dolmen 2", "RockDolmen_2"), E("Dolmen 3", "RockDolmen_3"),
            E("Rock Finger", "RockFinger"), E("Broken Rock Finger", "RockFingerBroken"), E("Rock Thumb", "RockThumb"),
            E("Mistlands Rock 1", "rock1_mistlands"), E("Mistlands Rock 2", "rock_mistlands1"),
            E("Mistlands Rock 3", "rock_mistlands2"),
            E("Ashlands Rock 1", "Ashlands_rock1"), E("Ashlands Rock 2", "Ashlands_rock2"), E("Lava Rock", "lavarock_ashlands1"),
            E("Shimmering Sand Rock", "ShimmeringSand_rock"),
            E("Icy Rock", "rock3_ice"), E("Ice Rock", "ice_rock1"), E("Ice Pond Rock", "IcePond_rock")),

        new(BuildTool.Hoe, "Cliffs",
            E("Mistlands Cliff 1", "cliff_mistlands1"), E("Mistlands Cliff 2", "cliff_mistlands2"),
            E("Creeping Mistlands Cliff", "cliff_mistlands1_creep"),
            E("Ashlands Cliff 1", "cliff_ashlands1"), E("Ashlands Cliff 2", "cliff_ashlands2"),
            E("Ashlands Cliff 3", "cliff_ashlands4"), E("Ashlands Cliff 4", "cliff_ashlands5"),
            E("Ashlands Cliff 5", "cliff_ashlands6"), E("Ashlands Cliff 6", "cliff_ashlands8"),
            E("Ashlands Cliff Arch", "cliff_ashlands3_Arch_1"), E("Ashlands Cliff Half Arch", "cliff_ashlands7_HalfArch")),

        new(BuildTool.Hoe, "Ice",
            E("Ice Shard 1", "IceShard_01"), E("Ice Shard 2", "IceShard_02"), E("Ice Shard 3", "IceShard_03"),
            E("Ice Shard 4", "IceShard_04"), E("Ice Shard 5", "IceShard_05"), E("Ice Shard 6", "IceShard_06"),
            E("Ice Stalagmite", "caverock_ice_stalagmite"), E("Ice Pillar Wall", "caverock_ice_pillar_wall"),
            E("Ice Wall", "IceWall"), E("Ice Floor", "Ice_floor"), E("Snow Wall 1", "WallSnow1"),
            E("Snow Wall 2", "WallSnow2"), E("Snow Wall 3", "WallSnow3"), E("Snow Wall 4", "WallSnow4"),
            E("Ice Block", "ice1"), E("Ice Shore", "IceShore"), E("Ice Shore 2", "IceShore_1"),
            E("Ice Shore Shard", "IceShoreShard"), E("Icicle", "caverock_ice_stalagtite"), E("Broken Ice Stalagmite", "caverock_ice_stalagmite_broken"),
            E("Black Ice Shard 1", "BlackIceShard_01"), E("Black Ice Shard 2", "BlackIceShard_02"), E("Ice Shelf 1", "IceShelf_01"),
            E("Ice Shelf 2", "IceShelf_02"), E("Ice Shelf 3", "IceShelf_03"), E("Ice Shelf 4", "IceShelf_04"),
            E("Ice Shelf 5", "IceShelf_05"), E("Ice Shelf 6", "IceShelf_06"), E("Ice Shelf 7", "IceShelf_07"),
            E("Ice Shelf 8", "IceShelf_08"), E("Ice Shelf 9", "IceShelf_09"), E("Ice Shelf 10", "IceShelf_10")),

        // Listed with the Hoe's own terrain tools (vanilla Misc), right after paved road.
        new(BuildTool.Hoe, "Misc",
            // Valheim's simulated liquid, set to water: it pours in and settles into the lowest ground
            // around where it's placed, so dig a hollow first.
            E("Pond Water", "WaterLiquid", "Water that flows into the hollow you place it in. Dig the hollow first.",
                listAfter: "paved_road_v2")),

        new(BuildTool.Hoe, "Ore & Mining",
            E("Copper Boulder", "rock4_copper"), E("Silver Boulder", "rock3_silver"), E("Silver Vein", "silvervein"),
            E("Gold Vein", "goldvein"),
            E("Stone Mine Rock", "MineRock_Stone"), E("Copper Mine Rock", "MineRock_Copper"),
            E("Iron Mine Rock", "MineRock_Iron"), E("Tin Mine Rock", "MineRock_Tin"),
            E("Obsidian Mine Rock", "MineRock_Obsidian"), E("Meteorite", "MineRock_Meteorite")),

        new(BuildTool.Hoe, "Natural Props",
            E("Tree Stump", "stubbe", "A stump that feels right in a woodland or garden border."),
            E("Snowy Tree Stump", "stubbe_deepnorth"),
            E("Muddy Scrap Pile", "mudpile"), E("Large Muddy Scrap Pile", "mudpile2"), E("Old Muddy Scrap Pile", "mudpile_old"),
            E("Guck Sack", "GuckSack"), E("Small Guck Sack", "GuckSack_small"), E("Tar Lump", "tarlump1"),
            E("Volture Nest", "volture_strawpile"), E("Trash Pile", "elaking_trashpile"), E("Rubble Pile", "morgenhole_pile"),
            E("Stump Hole", "StumpHole"), E("Stump Hut", "StumpHut")),

        new(BuildTool.Hoe, "Bones & Remains",
            E("Large Bone", "LargeBone"), E("Large Bone Half 1", "LargeBone_half01"), E("Large Bone Half 2", "LargeBone_half02"),
            E("Lox Ribs", "lox_ribs"), E("Skull 1", "Skull1"), E("Skull 2", "Skull2"), E("Ashlands Skull", "veg_skull_Ashlands"),
            E("Giant Skull", "giant_skull"), E("Giant Ribs", "giant_ribs"), E("Giant Arm", "giant_arm"),
            E("Giant Brain", "giant_brain"), E("Giant Sword 1", "giant_sword1"), E("Giant Sword 2", "giant_sword2"),
            E("Giant Helmet 1", "giant_helmet1"), E("Giant Helmet 2", "giant_helmet2"),
            E("Ancient Skull", "ancient_skull"), E("Asksvin Carcass", "asksvin_carrion"), E("Asksvin Carcass 2", "asksvin_carrion2"),
            E("Frozen Skeleton 1", "FrozenSkeleton_Pose1"), E("Frozen Skeleton 2", "FrozenSkeleton_Pose2"), E("Frost Troll Corpse", "TrollFrost_Dead"),
            E("Frozen Greydwarf", "FrozenGD")),

        new(BuildTool.Hammer, "Statues",
            E("Deer Statue", "StatueDeer", "A decorative statue that fits shrines and courtyards."),
            E("Corgi Statue", "StatueCorgi"), E("Evil Statue", "StatueEvil"), E("Hare Statue", "StatueHare"),
            E("Seed Statue", "StatueSeed"), E("Freya Statue", "StatueFreya"), E("Thor Statue", "StatueThor"),
            E("Broken Freya Statue (Left)", "StatueFreya_broken_left"), E("Broken Freya Statue (Right)", "StatueFreya_broken_right"),
            E("Broken Thor Statue (Bottom)", "StatueThor_broken_bottom"), E("Broken Thor Statue (Top)", "StatueThor_broken_top"),
            E("Memorial Stone", "MemorialStone_Large"), E("Memorial Stone (Medium)", "MemorialStone_Medium"),
            E("Memorial Stone (Small)", "MemorialStone_Small"), E("Mountain Gravestone", "MountainGraveStone01"),
            E("Black Marble Post", "blackmarble_post01")),

        new(BuildTool.Hammer, "Furniture",
            E("Chest", "Chest"), E("Blackwood Bench", "piece_blackwood_bench"),
            // The vanilla Armour Stand comes in two bodies; whichever isn't already in the Hammer menu is
            // added (see DuplicatesVanillaPiece). Its pose changes with the small block at its base.
            E("Armour Stand (Male)", "ArmorStand_Male", "A posable armour stand. Use the small block at its base to change its pose."),
            E("Armour Stand (Female)", "ArmorStand_Female", "A posable armour stand. Use the small block at its base to change its pose.")),

        new(BuildTool.Hammer, "Building Structures",
            E("Iron Floor", "iron_floor_1x1")),

        new(BuildTool.Hammer, "Roofs",
            E("Wood Gable", "wood_wall_roof"), E("Turf Roof", "turf_roof"), E("Turf Roof Ridge", "turf_roof_top"),
            E("Turf Roof Wall", "turf_roof_wall")),

        new(BuildTool.Hammer, "Decor",
            E("Cracked Pot 1", "piece_pot1_cracked"), E("Cracked Pot 2", "piece_pot2_cracked"), E("Cracked Pot 3", "piece_pot3_cracked"),
            E("Red Pot 1", "piece_pot1_red"), E("Red Pot 2", "piece_pot2_red"), E("Red Pot 3", "piece_pot3_red"),
            E("Bog Witch Candle", "Candle_resin_bogwitch")),

        new(BuildTool.Hammer, "Festive",
            E("Yule Tree", "piece_xmastree"), E("Yule Wreath", "piece_xmascrown"), E("Yule Garland", "piece_xmasgarland"),
            E("Fairy Light Garland", "piece_FairylightGarland"), E("Celebration Garland", "piece_CelebrationGarland"), E("Mistletoe", "piece_mistletoe"),
            E("Maypole", "piece_maypole"), E("Jack-o-Turnip", "piece_jackoturnip"), E("Gift 1", "piece_gift1"),
            E("Gift 2", "piece_gift2"), E("Gift 3", "piece_gift3")),

        new(BuildTool.Hammer, "Stacks & Piles",
            E("Obsidian Pile", "obsidian_pile"), E("Jotun Stone Pile", "Morkhalla_Stonepile"), E("Ancient Metal Bar Stack", "bar_ancientmetal_stack")),

        new(BuildTool.Hammer, "Ruins",
            E("Ruined Stone Wall", "stone_wall_ruin"), E("Ruined Stone Wall 2", "stone_wall_ruin_2"),
            E("Ruined Stone Wall 1x1", "stone_wall_1x1_ruin"), E("Ruined Stone Wall 2x1", "stone_wall_2x1_ruin"),
            E("Old Stone Wall", "stonewall_2"), E("Old Stone Wall 2", "stonewall_3"),
            E("Dvergr Arch", "dvergrtown_arch")),

        new(BuildTool.Hammer, "Ashlands Ruins",
            E("Ashlands Ruin Wall", "Ashlands_Ruins_Wall_4x6"), E("Ashlands Ruin Wall (Windows)", "Ashlands_Ruins_Wall_Windows_Broken_4x6"), E("Ashlands Wall Block", "Ashlands_WallBlock"),
            E("Ashlands Large Floor", "Ashlands_floor_large"), E("Ashlands Fortress Pillar", "Ashlands_Fortress_Wall_Pillar"), E("Ashlands Arch Roof", "Ashlands_ArchRoof"),
            E("Ashlands Twisted Arch", "Ashlands_Ruins_twist_ArchBig"), E("Ashlands Pillar", "Ashlands_Pillar4"), E("Ashlands Broad Stairs", "Ashlands_StairsBroad"),
            E("Ashlands Wall 2x2", "Ashlands_Wall_2x2"), E("Ashlands Wall Top", "Ashlands_Wall_2x2_top"), E("Ashlands Wall Corner (Left)", "Ashlands_Wall_2x2_cornerL"),
            E("Ashlands Wall Corner Top (Left)", "Ashlands_Wall_2x2_cornerL_top"), E("Ashlands Wall Corner (Right)", "Ashlands_Wall_2x2_cornerR"), E("Ashlands Wall Corner Top (Right)", "Ashlands_Wall_2x2_cornerR_top"),
            E("Ashlands Wall Edge", "Ashlands_Wall_2x2_edge"), E("Ashlands Wall Edge Top", "Ashlands_Wall_2x2_edge_top"), E("Ashlands Wall Edge 2", "Ashlands_Wall_2x2_edge2"),
            E("Ashlands Wall Edge 2 Top", "Ashlands_Wall_2x2_edge2_top"), E("Ashlands Floor", "Ashlands_Floor"), E("Ashlands Fortress Floor", "Ashlands_Fortress_Floor"),
            E("Ashlands Ramp", "Ashlands_Ramp"), E("Ashlands Stair", "Ashland_Stair"), E("Ashlands Steep Stair", "Ashland_Steepstair"),
            E("Ashlands Ruin Floor 1.5x1.5", "Ashlands_Ruins_Floor_1point5x1point5"), E("Ashlands Broken Floor 1.5x1.5", "Ashlands_Ruins_Floor_1point5x1point5_broken"), E("Ashlands Ruin Floor 3x3", "Ashlands_Ruins_Floor_3x3"),
            E("Ashlands Broken Floor 3x3 1", "Ashlands_Ruins_Floor_3x3_broken1"), E("Ashlands Broken Floor 3x3 2", "Ashlands_Ruins_Floor_3x3_broken2"), E("Ashlands Broken Floor 3x3 3", "Ashlands_Ruins_Floor_3x3_broken3"),
            E("Ashlands Ruin Floor 6x6", "Ashlands_Ruins_Floor_6x6"), E("Ashlands Broken Floor 6x6 1", "Ashlands_Ruins_Floor_6x6_broken1"), E("Ashlands Broken Floor 6x6 2", "Ashlands_Ruins_Floor_6x6_broken2"),
            E("Ashlands Ruin Ramp", "Ashlands_Ruins_Ramp"), E("Ashlands Ruin Top Stone", "Ashlands_Ruins_TopStone"), E("Ashlands Twisted Pillar Base", "Ashlands_Ruins_twist_PillarBase"),
            E("Ashlands Small Twisted Pillar Base", "Ashlands_Ruins_twist_PillarBaseSmall"), E("Ashlands Broken Ruin Wall 1", "Ashlands_Ruins_Wall_Broken3_4x6"), E("Ashlands Broken Ruin Wall 2", "Ashlands_Ruins_Wall_Broken4_4x6"),
            E("Ashlands Broken Ruin Wall 3", "Ashlands_Ruins_Wall_Broken5_4x6"), E("Ashlands Ruin Wall Top", "Ashlands_Ruins_Wall_Top_wHole"), E("Ashlands Window Wall 1", "Ashlands_Ruins_Wall_Window_4x6_broken2"),
            E("Ashlands Window Wall 2", "Ashlands_Ruins_Wall_Window_4x6_broken3"), E("Ashlands Window Wall 3", "Ashlands_Ruins_Wall_Window_4x6_broken4"), E("Ashlands Window Wall 4", "Ashlands_Ruins_Wall_Window_4x6_broken5"),
            E("Ashlands Window Wall 5", "Ashlands_Ruins_Wall_Window_4x6_broken6"), E("Ashlands Broken Arch 1", "Ashlands_Arch2_Broken1"), E("Ashlands Broken Arch 2", "Ashlands_Arch2_Broken2"),
            E("Ashlands Damaged Arch Roof", "Ashlands_ArchRoofDamaged"), E("Ashlands Damaged Arch Roof Half 1", "Ashlands_ArchRoofDamaged_half1"), E("Ashlands Damaged Arch Roof Half 2", "Ashlands_ArchRoofDamaged_half2"),
            E("Ashlands Long Damaged Arch Roof", "Ashlands_ArchRoofLong_Damaged"), E("Ashlands Pillar Tip", "Ashlands_Pillar4_tip"), E("Ashlands Pillar Tip 2", "Ashlands_Pillar4_tip2"),
            E("Ashlands Pillar Tip 3", "Ashlands_Pillar4_tip3"), E("Ashlands Broken Pillar Tip 1", "Ashlands_Pillar4_tip_broken1"), E("Ashlands Broken Pillar Tip 2", "Ashlands_Pillar4_tip_broken2"),
            E("Ashlands Broken Pillar Tip 3", "Ashlands_Pillar4_tip2_broken1"), E("Ashlands Broken Pillar Tip 4", "Ashlands_Pillar4_tip2_broken2"), E("Ashlands Broken Pillar Tip 5", "Ashlands_Pillar4_tip3_broken1"),
            E("Ashlands Broken Pillar Tip 6", "Ashlands_Pillar4_tip3_broken2"), E("Ashlands Broken Pillar Tip 7", "Ashlands_Pillar4_tip3_broken3"), E("Ashlands Double Pillar Base", "Ashlands_PillarBase3_double"),
            E("Ashlands Great Pillar", "Ashlands_Boss_Pillar"), E("Ashlands Broken Great Pillar 1", "Ashlands_Boss_Pillar_Twist_broken1"), E("Ashlands Broken Great Pillar 2", "Ashlands_Boss_Pillar_Twist_broken2"),
            E("Ashlands Broken Great Pillar 3", "Ashlands_Boss_Pillar_Twist_broken3"), E("Ashlands Fortress Pillar Base", "Ashlands_Fortress_Wall_Pillar_base"), E("Ashlands Fortress Pillar Top", "Ashlands_Fortress_Wall_PillarTop"),
            E("Ashlands Fortress Pillar Top Stone", "Ashlands_Fortress_Wall_PillarTopStone"), E("Ashlands Fortress Spikes", "Ashlands_Fortress_Wall_Spikes")),

        new(BuildTool.Hammer, "Jotun Halls",
            E("Jotun Floor 2x2", "Morkhalla_Floor_2x2"), E("Rubble 1", "Morkhalla_Rubble1"), E("Rubble 2", "Morkhalla_Rubble2"),
            E("Rubble 3", "Morkhalla_Rubble3"), E("Rubble 4", "Morkhalla_Rubble4"), E("Jotun Banner 1", "Morkhalla_Banner1"), White("Jotun Banner 1", "Morkhalla_Banner1"),
            E("Jotun Banner 2", "Morkhalla_Banner2"), White("Jotun Banner 2", "Morkhalla_Banner2"), E("Jotun Bench", "Morkhalla_Bench", functionFrom: "piece_bench01"), E("Jotun Stool", "Morkhalla_Stool", functionFrom: "piece_chair"),
            E("Jotun Table", "Morkhalla_Table"), E("Jotun Bedroll 1", "Morkhalla_Bedroll1", functionFrom: "bed"), E("Jotun Bedroll 2", "Morkhalla_Bedroll2", functionFrom: "bed"),
            E("Jotun Weapon Stand", "Morkhalla_WeaponStand"), E("Jotun Rug", "Morkhalla_Rug_middle"), White("Jotun Rug", "Morkhalla_Rug_middle"), E("Training Dummy 1", "Morkhalla_Trainingdummy1"),
            E("Training Dummy 2", "Morkhalla_Trainingdummy2"), E("Jotun Statue Arm (Left)", "Morkhalla_StatuePieceArmL"), E("Jotun Statue Arm (Right)", "Morkhalla_StatuePieceArmR"),
            E("Jotun Statue Face", "Morkhalla_StatuePieceFace"), E("Jotun Statue Feet", "Morkhalla_StatuePieceFeet"), E("Jotun Statue Horn", "Morkhalla_StatuePieceHorn"),
            E("Jotun Statue Horn 2", "Morkhalla_StatuePieceHorn2"), E("Jotun Statue Legs", "Morkhalla_StatuePieceLegs"), E("Jotun Statue Sword", "Morkhalla_StatuePieceSword"),
            E("Jotun Statue Torso", "Morkhalla_StatuePieceTorso"), E("Jotun Block", "Morkhalla_Block"), E("Jotun Floor 4x4", "Morkhalla_Floor_4x4"),
            E("Jotun Broken Floor 1", "Morkhalla_Floor_4x4_broken01"), E("Jotun Broken Floor 2", "Morkhalla_Floor_4x4_broken02"), E("Jotun Giant Stairs", "Morkhalla_Stairs_giant_short"),
            E("Jotun Broken Stairs 1", "Morkhalla_Stairs_giant_short_broken1"), E("Jotun Broken Stairs 2", "Morkhalla_Stairs_giant_short_broken2"), E("Jotun Stair Railing", "Morkhalla_Stairs_giant_railing"),
            E("Jotun Railing", "Morkhalla_giant_railing"), E("Jotun Railing Corner", "Morkhalla_giant_railing_corner"), E("Jotun Railing Half", "Morkhalla_giant_railing_half"),
            E("Jotun Railing Post", "Morkhalla_giant_railing_single"), E("Jotun Decorated Railing", "Morkhalla_giant_railing_deco"), E("Jotun Railing Torch", "Morkhalla_giant_railing_torch"),
            E("Jotun Gate", "Morkhalla_jotun_gate"), E("Morkborg Gate", "Morkborg_gate"), E("Jotun Bridge", "Morkhalla_bridge_davinci"),
            E("Jotun Metal Bar", "Morkhalla_MetalBar"), E("Jotun Wood Boards", "Morkhalla_WoodBoards"), E("Jotun Rug Corner", "Morkhalla_Rug_corner"), White("Jotun Rug Corner", "Morkhalla_Rug_corner"),
            E("Jotun Rug End 1", "Morkhalla_Rug_end1"), White("Jotun Rug End 1", "Morkhalla_Rug_end1"), E("Jotun Rug End 2", "Morkhalla_Rug_end2"), White("Jotun Rug End 2", "Morkhalla_Rug_end2"), E("Jotun Stair Rug", "Morkhalla_Rug_stair"), White("Jotun Stair Rug", "Morkhalla_Rug_stair"),
            E("Jotun Sword Statue", "Morkhalla_StatueSword"), E("Jotun Hanging Sword", "Morkhalla_StatueSword_hanging"), E("Jotun Rubble Pile", "Morkhalla_rubble_trashpile"),
            E("Big Jotun Statue Arm (Left)", "Morkhalla_StatuePieceArmL_big"), E("Big Jotun Statue Arm (Right)", "Morkhalla_StatuePieceArmR_big"), E("Big Jotun Statue Face", "Morkhalla_StatuePieceFace_big"),
            E("Big Jotun Statue Feet", "Morkhalla_StatuePieceFeet_big"), E("Big Jotun Statue Horn", "Morkhalla_StatuePieceHorn_big"), E("Big Jotun Statue Horn 2", "Morkhalla_StatuePieceHorn2_big"),
            E("Big Jotun Statue Legs", "Morkhalla_StatuePieceLegs_big"), E("Big Jotun Statue Sword", "Morkhalla_StatuePieceSword_big"), E("Big Jotun Statue Torso", "Morkhalla_StatuePieceTorso_big"),
            E("Jotun Statue", "Morkhalla_StatuePieceLegs", "A whole horned giant statue.", parts: StatueParts()),
            E("Big Jotun Statue", "Morkhalla_StatuePieceLegs_big", "A whole horned giant statue, giant sized.", parts: StatueParts("_big")),
            E("Jotun Wooden Chest", "TreasureChest_morkhalla", "A big wooden chest from the Jotun halls."),
            E("Deep North Chest", "TreasureChest_deepnorth_village"),
            E("Ancient Jotun Chest", "Morkhalla_ChestAncient", "A massive ancient chest from the Jotun halls."),
            E("Grausten Chest", "piece_chest_grausten", "A stone chest from the Deep North."),
            E("Memorial Chest", "TreasureChest_memorial_buried", "The chest from the Deep North memorial grounds.")),

        new(BuildTool.Hammer, "Dungeon Decor",
            E("Stone Chest", "stonechest"), E("Infested Mine Door", "dvergrtown_creep_door", "The infested mine door, for decoration."),
            E("Horizontal Web", "horizontal_web"),
            E("Vertical Web", "vertical_web"), E("Web Tunnel", "tunnel_web"), E("Jotun Web Corner", "morkhalla_web_corner"),
            E("Jotun Web", "morkhalla_web_horisontal"), E("Jotun Web Tunnel", "morkhalla_web_tunnel"), E("Infested Hanging Egg 1", "CreepProp_egg_hanging01"),
            E("Infested Hanging Egg 2", "CreepProp_egg_hanging02"), E("Infested Hanging Growth", "CreepProp_hanging01"), E("Infested Wall Growth", "CreepProp_wall01"),
            E("Infested Entrance 1", "CreepProp_entrance1"), E("Infested Entrance 2", "CreepProp_entrance2"), E("Dvergr Town Beam", "dvergrtown_wood_beam"),
            E("Dvergr Town Pole", "dvergrtown_wood_pole"), E("Dvergr Town Stake", "dvergrtown_wood_stake"), E("Dvergr Town Stake Wall", "dvergrtown_wood_stakewall"),
            E("Dvergr Corner Stair", "dvergrtown_stair_corner_wood_left"), E("Dvergr Ashlands Crate", "dvergrprops_crate_ashlands", functionFrom: "piece_chest_wood"), E("Broken Dvergr Demister", "dverger_demister_broken"),
            E("Ruined Dvergr Demister", "dverger_demister_ruins"), E("Hanging Cloth Door", "cloth_hanging_door"), White("Hanging Cloth Door", "cloth_hanging_door"), E("Hanging Cloth Double Door", "cloth_hanging_door_double"), White("Hanging Cloth Double Door", "cloth_hanging_door_double"),
            E("Hanging Fenris Hide Door", "fenrirhide_hanging_door"), E("Wooden Path", "wooden_path"),
            E("Trader Wagon", "trader_wagon_destructable"), E("Item Stand (Prop)", "prop_itemstand"), E("Darkwood Chair (Prop)", "prop_piece_chair03", functionFrom: "piece_chair03")),

        new(BuildTool.Hammer, "Dvergr",
            E("Dvergr Barrel", "dvergrprops_barrel", functionFrom: "piece_chest_wood"), E("Dvergr Bed", "dvergrprops_bed", functionFrom: "piece_bed02"), E("Dvergr Chair", "dvergrprops_chair", functionFrom: "piece_chair02"),
            E("Dvergr Stool", "dvergrprops_stool", functionFrom: "piece_chair"), E("Dvergr Table", "dvergrprops_table"), E("Dvergr Shelf", "dvergrprops_shelf"),
            E("Dvergr Crate", "dvergrprops_crate", functionFrom: "piece_chest_wood"), E("Dvergr Long Crate", "dvergrprops_crate_long", functionFrom: "piece_chest_wood"),
            E("Dvergr Lantern", "dvergrprops_lantern"), E("Dvergr Standing Lantern", "dvergrprops_lantern_standing"),
            E("Dvergr Banner", "dvergrprops_banner"), White("Dvergr Banner", "dvergrprops_banner"),
            E("Dvergr Curtain", "dvergrprops_curtain"), White("Dvergr Curtain", "dvergrprops_curtain"),
            E("Dvergr Hook and Chain", "dvergrprops_hooknchain"), E("Dvergr Pickaxe", "dvergrprops_pickaxe"),
            E("Dvergr Beam", "dvergrprops_wood_beam"), E("Dvergr Pole", "dvergrprops_wood_pole"),
            E("Dvergr Stake", "dvergrprops_wood_stake"), E("Dvergr Stake Wall", "dvergrprops_wood_stakewall"),
            E("Dvergr Wall", "dvergrprops_wood_wall"), E("Dvergr Support", "dvergrtown_wood_support"),
            E("Dvergr Town Wall 1", "dvergrtown_wood_wall01"), E("Dvergr Town Wall 2", "dvergrtown_wood_wall02"),
            E("Dvergr Town Wall 3", "dvergrtown_wood_wall03"), E("Dvergr Crane", "dvergrtown_wood_crane")),

        new(BuildTool.Hammer, "Fuling Village",
            E("Fuling Banner", "goblin_banner"), White("Fuling Banner", "goblin_banner"), E("Fuling Fence", "goblin_fence"), E("Fuling Pole", "goblin_pole"),
            E("Fuling Small Pole", "goblin_pole_small"), E("Fuling Roof", "goblin_roof_45d"),
            E("Fuling Roof Corner", "goblin_roof_45d_corner"), E("Fuling Roof Cap", "goblin_roof_cap"),
            E("Fuling Stairs", "goblin_stairs"), E("Fuling Ladder", "goblin_stepladder"),
            E("Fuling Wall 1m", "goblin_woodwall_1m"), E("Fuling Wall 2m", "goblin_woodwall_2m"),
            E("Fuling Rib Wall", "goblin_woodwall_2m_ribs"), E("Fuling Straw Pile", "goblin_strawpile"),
            E("Fuling Trash Pile", "goblin_trashpile")),

        new(BuildTool.Hammer, "Props",
            E("Barrel", "barrell", functionFrom: "piece_chest_wood"), E("Bucket", "bucket"), E("Cargo Crate", "CargoCrate"), E("Braided Box", "CastleKit_braided_box01", functionFrom: "piece_chest_wood"),
            E("Clay Pot", "CastleKit_pot03"), E("Wood Stack", "prop_wood_stack"), E("Tankard", "prop_Tankard"),
            E("Castle Brazier", "CastleKit_brazier"), E("Castle Torch", "CastleKit_groundtorch"),
            E("Castle Torch (Blue)", "CastleKit_groundtorch_blue"), E("Castle Torch (Green)", "CastleKit_groundtorch_green"),
            E("Mountain Brazier", "MountainKit_brazier"), E("Mountain Brazier (Blue)", "MountainKit_brazier_blue"),
            E("Mountain Brazier (Purple)", "MountainKit_brazier_purple"), E("Standing Lantern", "deepnorth_lantern_standing"),
            E("Mountain Chair", "mountainkit_chair", functionFrom: "piece_chair02"), E("Mountain Table", "mountainkit_table"),
            E("Hanging Cloth", "cloth_hanging_long"), White("Hanging Cloth", "cloth_hanging_long"), E("Hanging Fenris Hide", "fenrirhide_hanging"),
            E("Bog Witch Deer Rug", "rug_bogwitch_deer"), E("Bog Witch Fur Rug", "rug_bogwitch_fur"),
            E("Bog Witch Wolf Rug", "rug_bogwitch_wolf"),
            E("Charred Banner 1", "CharredBanner1"), White("Charred Banner 1", "CharredBanner1"), E("Charred Banner 2", "CharredBanner2"), White("Charred Banner 2", "CharredBanner2"), E("Charred Banner 3", "CharredBanner3"), White("Charred Banner 3", "CharredBanner3"),
            E("Ashlands Pot (Green)", "ashland_pot1_green"), E("Ashlands Pot (Red)", "ashland_pot1_red"),
            E("Ashlands Pot 2 (Green)", "ashland_pot2_green"), E("Ashlands Pot 2 (Red)", "ashland_pot2_red"),
            E("Ashlands Pot 3 (Green)", "ashland_pot3_green"), E("Ashlands Pot 3 (Red)", "ashland_pot3_red")),

        new(BuildTool.Hammer, "Workshop Props",
            E("Hearth (Prop)", "prop_hearth"), E("Cauldron (Prop)", "prop_piece_cauldron"),
            E("Mead Cauldron (Prop)", "prop_piece_MeadCauldron"), E("Spice Rack (Prop)", "prop_cauldron_ext1_spice"),
            E("Butcher Table (Prop)", "prop_cauldron_ext3_butchertable"),
            E("Mortar and Pestle (Prop)", "prop_cauldron_ext5_mortarandpestle"),
            E("Rolling Pins (Prop)", "prop_cauldron_ext6_rollingpins"), E("Prep Table (Prop)", "prop_preptable"),
            E("Forge Cooler (Prop)", "prop_forge_ext2"), E("Forge Toolrack (Prop)", "prop_forge_ext5"),
            E("Chopping Block (Prop)", "prop_piece_workbench_ext1"), E("Tanning Rack (Prop)", "prop_piece_workbench_ext2"),
            E("Adze (Prop)", "prop_piece_workbench_ext3"), E("Tool Shelf (Prop)", "prop_piece_workbench_ext4"),
            E("Runed Bench (Prop)", "prop_piece_bench_runed", functionFrom: "piece_bench_runed"), E("Floor Brazier (Prop)", "prop_piece_brazierfloor01"),
            E("Wardrobe (Prop)", "prop_chest_warderobe", functionFrom: "piece_chest_warderobe"), E("Bed (Prop)", "prop_bed02", functionFrom: "piece_bed02"), E("Ashwood Bed (Prop)", "prop_ashwood_bed", functionFrom: "ashwood_bed"),
            E("Meadows Feast (Eaten)", "prop_FeastMeadows"),
            E("Ashlands Feast (Eaten)", "prop_FeastAshlands"),
            E("Deep North Feast (Eaten)", "PropFeastDeepNorth"),
            // The feasts themselves, full and for show: they can't be eaten (without the mod they can).
            E("Whole Roasted Meadow Boar", "FeastMeadows", "A full feast, for show.", variant: "Decor"),
            E("Black Forest Buffet Platter", "FeastBlackforest", "A full feast, for show.", variant: "Decor"),
            E("Swamp Dweller's Delight", "FeastSwamps", "A full feast, for show.", variant: "Decor"),
            E("Hearty Mountain Logger's Stew", "FeastMountains", "A full feast, for show.", variant: "Decor"),
            E("Sailor's Bounty", "FeastOceans", "A full feast, for show.", variant: "Decor"),
            E("Plains Pie Picnic", "FeastPlains", "A full feast, for show.", variant: "Decor"),
            E("Mushrooms Galore à la Mistlands", "FeastMistlands", "A full feast, for show.", variant: "Decor"),
            E("Ashlands Gourmet Bowl", "FeastAshlands", "A full feast, for show.", variant: "Decor"),
            E("Northern Morning Fare", "FeastDeepNorth", "A full feast, for show.", variant: "Decor"),
            E("Draugr Elite Trophy Stand", "prop_itemstand_TrophyDraugrElite"),
            E("Fuling Berserker Trophy Stand", "prop_itemstand_TrophyGoblinBrute"),
            E("Fuling Shaman Trophy Stand", "prop_itemstand_TrophyGoblinShaman"),
            E("Greydwarf Trophy Stand", "prop_itemstand_TrophyGreydwarf"),
            E("Greydwarf Brute Trophy Stand", "prop_itemstand_TrophyGreydwarfBrute"),
            E("Seeker Soldier Trophy Stand", "prop_itemstand_TrophySeekerBrute")),

        new(BuildTool.Hammer, "Shipwrecks",
            E("Karve Wreck Boards", "shipwreck_karve_bottomboards"), E("Karve Wreck Bow", "shipwreck_karve_bow"),
            E("Karve Wreck Dragonhead", "shipwreck_karve_dragonhead"), E("Karve Wreck Stern", "shipwreck_karve_stern"),
            E("Karve Wreck Sternpost", "shipwreck_karve_sternpost"), E("Longship Wreck Front", "shipwreck_vikingship_front"),
            E("Longship Wreck Frontpiece", "shipwreck_vikingship_frontpiece"), E("Longship Wreck Mast", "shipwreck_vikingship_mast1"),
            E("Longship Wreck Rear", "shipwreck_vikingship_rear"),
            E("Frozen Longship 1", "frozenship"), E("Frozen Longship 2", "frozenship02"), E("Frozen Longship 3", "frozenship03"),
            E("Ice-Bound Ship Part 1", "Ice_ship_1"), E("Ice-Bound Ship Part 2", "Ice_ship_2"), E("Ice-Bound Ship Part 3", "Ice_ship_3"),
            E("Ice-Bound Ship Part 4", "Ice_ship_4"), E("Ice-Bound Ship Part 5", "Ice_ship_5"), E("Ice-Bound Ship Part 6", "Ice_ship_6"),
            E("Ice-Bound Ship Part 7", "Ice_ship_7")),

        // Found by going through every networked object in the game (0.23.0): what's placeable without
        // bringing gameplay along. Left out: boss stones (guardian powers), offering altars, turrets,
        // traps and the ballista, shield generators, the Dvergr guardstone (a ward), Leviathans (dive
        // when hit), seeker eggs (hatch), falling rubble, lava bombs, boss arena objects and NPCs.
        // Vanilla build pieces among these are skipped automatically. Working demisters, the old
        // portal and creature spawners were added later, with costs to match (see the end of the list).
        new(BuildTool.Hammer, "Chests",
            E("Meadows Chest", "TreasureChest_meadows"), E("Meadows Chest 2", "TreasureChest_meadows_01"), E("Meadows Chest 3", "TreasureChest_meadows_02"),
            E("Black Forest Chest", "TreasureChest_blackforest"), E("Forest Crypt Chest", "TreasureChest_forestcrypt"), E("Burial Chamber Chest", "TreasureChest_fCrypt"),
            E("Troll Cave Chest", "TreasureChest_trollcave"), E("Swamp Chest", "TreasureChest_swamp"), E("Sunken Crypt Chest", "TreasureChest_sunkencrypt"),
            E("Mountain Chest", "TreasureChest_mountains"), E("Mountain Cave Chest", "TreasureChest_mountaincave"), E("Heath Chest", "TreasureChest_heath"),
            E("Plains Stone Chest", "TreasureChest_plains_stone"), E("Dvergr Town Chest", "TreasureChest_dvergrtown"), E("Dvergr Tower Chest", "TreasureChest_dvergrtower"),
            E("Dvergr Stone Chest", "TreasureChest_dvergr_loose_stone"), E("Ashlands Stone Chest", "TreasureChest_ashland_stone"), E("Charred Fortress Chest", "TreasureChest_charredfortress"),
            E("Karve Wreck Chest", "shipwreck_karve_chest"), E("Longship Wreck Chest", "shipwreck_vikingship_chest"), E("Crypt Skeleton Chest", "crypt_skeleton_chest"),
            E("Stone Loot Chest", "loot_chest_stone"), E("Wooden Loot Chest", "loot_chest_wood"), E("Deep North Granary Loot", "loot_deepNorth_Granary"),
            E("Deep North Timber Hall Loot", "loot_deepNorth_TimberHall")),

        new(BuildTool.Hammer, "Gates & Doors",
            E("Forest Crypt Door", "dungeon_forestcrypt_door"), E("Sunken Crypt Iron Gate", "dungeon_sunkencrypt_irongate"), E("Rusty Sunken Crypt Gate", "dungeon_sunkencrypt_irongate_rusty"),
            E("Sunken Crypt Gate", "sunken_crypt_gate"), E("Dvergr Secret Door", "dvergrtown_secretdoor"), E("Jotun Gate Door", "Morkhalla_GateDoor"),
            E("Jotun Gate Door 2", "Morkhalla_GateDoor02"), E("Jotun Gate Door 3", "Morkhalla_GateDoor03"), E("Ashlands Fortress Gate", "Ashlands_Fortress_Gate"),
            E("Ashlands Fortress Gate Door", "Ashlands_Fortress_Gate_Door"), E("Mountain Wooden Gate", "MountainKit_wood_gate")),

        new(BuildTool.Hammer, "Ashlands Ruins",
            E("Ashlands Arch", "Ashlands_Arch1"), E("Ashlands Arch 2", "Ashlands_Arch2"), E("Ashlands Wall Block", "Ashlands_WallBlock_1x2x2"),
            E("Ashlands Wall Base", "Ashlands_WallBlock_base"), E("Ashlands Upside-Down Ramp", "Ashlands_Ruins_Ramp_Upsidedown"), E("Charred Grave", "GraveStone_CharredTwitcherNest"),
            E("Broken Charred Grave", "GraveStone_Broken_CharredTwitcherNest"), E("Charred Elite Grave", "GraveStone_Elite_CharredTwitcherNest"), E("Broken Charred Elite Grave", "GraveStone_Elite_Broken_CharredTwitcherNest"),
            E("Broken Gravestone", "GraveStone_Broken_World"), E("Fader Grave", "GraveStone_CharredFaderLocation")),

        new(BuildTool.Hammer, "Jotun Halls",
            E("Jotun Fire Pit", "Morkhalla_firepit"), E("Jotun Coal Pile", "Morkhalla_coal_pile_memorial"), E("Jotun Railing Torch (Unlit)", "Morkhalla_giant_railing_torch_unlit")),

        new(BuildTool.Hammer, "Fuling Village",
            E("Fuling Bed", "goblin_bed"), E("Fuling Totem Pole", "goblin_totempole"), E("Fuling King Totem Holder", "goblinking_totemholder")),

        new(BuildTool.Hammer, "Roofs",
            E("Old Wood Roof", "OLD_wood_roof"), E("Old Wood Roof Inner Corner", "OLD_wood_roof_icorner"), E("Old Wood Roof Outer Corner", "OLD_wood_roof_ocorner"),
            E("Old Wood Roof Top", "OLD_wood_roof_top"), E("Old Wood Roof Wall", "OLD_wood_wall_roof")),

        // White copies of vanilla build pieces, to tint any colour; they cost what the vanilla piece does.
        new(BuildTool.Hammer, "Roofs",
            White("Grausten Roof", "piece_grausten_roof_45"), White("Grausten Roof Corner", "piece_grausten_roof_45_corner"),
            White("Grausten Roof Corner 2", "piece_grausten_roof_45_corner2"), White("Grausten Arched Roof", "piece_grausten_roof_45_arch"),
            White("Grausten Arched Roof Corner", "piece_grausten_roof_45_arch_corner"),
            White("Grausten Arched Roof Corner 2", "piece_grausten_roof_45_arch_corner2")),

        new(BuildTool.Hammer, "Furniture",
            White("Blue Jute Curtain", "piece_cloth_hanging_door_blue"), White("Blue Jute Drapes", "piece_cloth_hanging_door_blue2"),
            White("Blue Jute Carpet", "jute_carpet_blue")),

        new(BuildTool.Hammer, "Props",
            E("Ground Torch (Unlit)", "CastleKit_groundtorch_unlit"), E("Iron Ground Torch (Unlit)", "CastleKit_metal_groundtorch_unlit"), E("Bonfire (Prop)", "prop_bonfire"),
            E("Bog Witch Fire Pit", "BogWitch_Fire_Pit"), E("Haldor's Fire Pit", "fire_pit_haldor"), E("Hildir's Fire Pit", "fire_pit_hildir"),
            E("Dragon Carving", "wood_dragon1"), E("Siege Wall", "siege_wall_1x1"), E("Hanging Hair Strands", "hanging_hairstrands")),

        // The traders' camps: parts of the locations themselves (see LocationProps), deleted without the mod.
        new(BuildTool.Hammer, "Trader Camps",
            E("Bog Witch Hut", "LandscaperLocation_BogWitch_Hut", "The Bog Witch's hut on its stilts, with its roof of reeds."),
            E("Bog Witch Cauldron", "LandscaperLocation_BogWitch_Cauldron", "The Bog Witch's cauldron, for decoration."),
            E("Bog Witch Table", "LandscaperLocation_BogWitch_Table"), E("Bog Witch Ladder", "LandscaperLocation_BogWitch_Ladder"),
            E("Bog Witch Stump Seat", "LandscaperLocation_BogWitch_Stump1"), E("Bog Witch Stump Seat 2", "LandscaperLocation_BogWitch_Stump2"),
            E("Bog Witch Talisman 1", "LandscaperLocation_BogWitch_Talisman1"), E("Bog Witch Talisman 2", "LandscaperLocation_BogWitch_Talisman2"),
            E("Bog Witch Talisman 3", "LandscaperLocation_BogWitch_Talisman3"), E("Bog Witch Hanging Thistles", "LandscaperLocation_BogWitch_Thistles"),
            E("Bog Witch Amulet", "LandscaperLocation_BogWitch_Amulet"), E("Bog Witch Hanging Leech", "LandscaperLocation_BogWitch_Leech"),
            E("Bog Witch Barrel", "LandscaperLocation_bogwitch_barrel"),
            E("Bog Witch Table (Set)", "LandscaperLocation_BogWitch_TableSet", "The Bog Witch's table with the herbs, mushrooms and bones on it."),
            E("Mushroom Barrels", "LandscaperLocation_BogWitch_MushroomBarrels", "Barrels and stumps overgrown with mushrooms, from the Bog Witch's camp."),
            E("Mushroom Stump", "LandscaperLocation_BogWitch_MushroomStump", "A stump overgrown with mushrooms, from the Bog Witch's camp."),
            E("Bone Piles", "LandscaperLocation_BogWitch_BonePiles", "A scatter of bones, from the Bog Witch's camp."),
            E("Greydwarf George", "LandscaperLocation_Menu_greydwarf_george", "The greydwarf who sits by the Bog Witch's hut. Harmless."),
            E("Mushroom", "LandscaperLocation_bzerkermushroom"), E("Garlic", "LandscaperLocation_garlic"), E("Piri Piri Peppers", "LandscaperLocation_piripiri"),
            E("Lovage", "LandscaperLocation_lovage"), E("Small Skull", "LandscaperLocation_fi_vil_combs_props_bone_skull"),
            E("Bone Pile 1", "LandscaperLocation_fi_vil_combs_props_bonepile_01a"), E("Bone Pile 2", "LandscaperLocation_fi_vil_combs_props_bonepile_01b"),
            E("Bone Pile 3", "LandscaperLocation_fi_vil_combs_props_bonepile_01e"), E("Bone Pile 4", "LandscaperLocation_fi_vil_combs_props_bonepile_02b"),
            E("Bone Pile 5", "LandscaperLocation_fi_vil_combs_props_bonepile_04b"), E("Bone Pile 6", "LandscaperLocation_fi_vil_combs_props_bonepile_04d"),
            E("Kvastur", "LandscaperLocation_Kvastur", "The Bog Witch's broom, sweeping. Only for show."),
            E("Bog Witch", "LandscaperLocation_BogWitch_Figure", "The Bog Witch, for show: she doesn't trade."),
            E("Haldor", "LandscaperLocation_Haldor_Figure", "Haldor the trader, for show: he doesn't trade."),
            E("Haldor's Tent", "LandscaperLocation_TraderTent"), E("Haldor's Chest", "LandscaperLocation_TraderChest_static", functionFrom: "piece_chest_wood"),
            E("Trader Rune Stone", "LandscaperLocation_TraderRune", "The rune stones that mark a trader's camp."),
            E("Haldor's Lamp", "LandscaperLocation_TraderLamp"), E("Bear Rug", "LandscaperLocation_rug_Bjorn"),
            E("Weapon Table", "LandscaperLocation_cpR_tablesmall01", "Haldor's small table with swords and helmets on it."),
            E("Small Table", "LandscaperLocation_cpR_tablesmall01_plain"),
            E("Small Barrel", "LandscaperLocation_fi_vil_container_barrel_small"), E("Barrel of Sweets", "LandscaperLocation_fi_vil_container_barrel_small_sweetpot"),
            E("Barrel of Fish", "LandscaperLocation_fi_vil_container_barrel_small_fish"), E("Barrel of Fruit", "LandscaperLocation_fi_vil_container_barrel_big_fruit"),
            E("Barrel of Spears", "LandscaperLocation_fi_vil_container_barrel_big_empty"), E("Small Crate", "LandscaperLocation_fi_vil_container_crate_small"),
            E("Stacked Crates", "LandscaperLocation_fi_vil_container_crate_big_x4_01"), E("Basket of Beans", "LandscaperLocation_fi_vil_container_basket01_coffee_lid"),
            E("Basket of Grain", "LandscaperLocation_fi_vil_container_basket01_grain_lid"), E("Closed Basket", "LandscaperLocation_fi_vil_container_basket02_closed"),
            E("Keg", "LandscaperLocation_fi_vil_container_keg"), E("Round Shield", "LandscaperLocation_fi_vil_shield05_a"), E("Painted Shield", "LandscaperLocation_fi_vil_shield10_a"),
            E("Banded Shield", "LandscaperLocation_bandedshield"),
            E("Carrot Planter", "LandscaperLocation_CarrotPlanter", "A trough planted with carrots, from Haldor's camp."),
            E("Turnip Planter", "LandscaperLocation_TurnipPlanter", "A trough planted with turnips, from Hildir's camp."),
            E("Trough", "LandscaperLocation_Trough", "A long wooden trough."),
            E("Hildir", "LandscaperLocation_Hildir_Figure", "Hildir the trader, for show: she doesn't trade."),
            E("Hildir's Lox", "LandscaperLocation_HildirsLox", "Hildir's pack lox, for show."),
            E("Hildir's Tent", "LandscaperLocation_hildir_tent"), E("Hildir's Small Tent", "LandscaperLocation_hildir_tent2"), E("Hildir's Wagon", "LandscaperLocation_hildir_wagon"),
            E("Hildir's Brass Chest (Decor)", "LandscaperLocation_hildir_chest1", functionFrom: "piece_chest_wood"),
            E("Hildir's Silver Chest (Decor)", "LandscaperLocation_hildir_chest2", functionFrom: "piece_chest_wood"),
            E("Hildir's Bronze Chest (Decor)", "LandscaperLocation_hildir_chest3", functionFrom: "piece_chest_wood"),
            E("Clothes Rack 1", "LandscaperLocation_hildir_clothesrack1"), E("Clothes Rack 1 (White)", "LandscaperLocation_hildir_clothesrack1_white"), E("Clothes Rack 2", "LandscaperLocation_hildir_clothesrack2"), E("Clothes Rack 2 (White)", "LandscaperLocation_hildir_clothesrack2_white"), E("Clothes Rack 3", "LandscaperLocation_hildir_clothesrack3"), E("Clothes Rack 3 (White)", "LandscaperLocation_hildir_clothesrack3_white"),
            E("Fabric Roll", "LandscaperLocation_hildir_fabricsroll1"), E("Fabric Roll (White)", "LandscaperLocation_hildir_fabricsroll1_white"), E("Fabric Roll 2", "LandscaperLocation_hildir_fabricsroll2"), E("Fabric Roll 2 (White)", "LandscaperLocation_hildir_fabricsroll2_white"),
            E("Hildir's Table", "LandscaperLocation_hildir_table"), E("Fabric Table", "LandscaperLocation_hildir_table1"), E("Fabric Table (White)", "LandscaperLocation_hildir_table1_white"), E("Fabric Table 2", "LandscaperLocation_hildir_table2"), E("Fabric Table 2 (White)", "LandscaperLocation_hildir_table2_white"),
            E("Hat Stand", "LandscaperLocation_hildir_hatstand"), E("Hat Stand 2", "LandscaperLocation_hildir_hatstand1"), E("Hat Stand 3", "LandscaperLocation_hildir_hatstand2"),
            E("Map Table", "LandscaperLocation_hildir_maptable"), E("Divan", "LandscaperLocation_hildir_divan", functionFrom: "piece_chair02"),
            E("Divan (White)", "LandscaperLocation_hildir_divan_white", functionFrom: "piece_chair02"),
            E("Divan 2", "LandscaperLocation_hildir_divan1", functionFrom: "piece_chair02"),
            E("Divan 2 (White)", "LandscaperLocation_hildir_divan1_white", functionFrom: "piece_chair02"), E("Hildir's Carpet", "LandscaperLocation_hildir_carpet"), E("Hildir's Carpet (White)", "LandscaperLocation_hildir_carpet_white"),
            E("Hildir's Lantern", "LandscaperLocation_hildir_lantern"), E("Hildir's Barrel", "LandscaperLocation_hildir_barrel"),
            E("Flower Garland", "LandscaperLocation_hildir_flowergirland", "Hildir's arch of flowers.")),

        new(BuildTool.Hammer, "Curios",
            E("Dvergr Lantern (Loose)", "Pickable_DvergrLantern"), E("Dvergr Stein", "Pickable_DvergrStein"), E("Dvergr Mine Treasure", "Pickable_DvergrMineTreasure"),
            E("Dvergr Trinket", "Pickable_DvergerThing"), E("Dragon Egg", "Pickable_DragonEgg"), E("Vulture Egg", "Pickable_VoltureEgg"),
            E("Broken Sword Piece 1", "Pickable_Swordpiece1"), E("Broken Sword Piece 2", "Pickable_Swordpiece2"), E("Broken Sword Piece 3", "Pickable_Swordpiece3"),
            E("Crypt Remains 1", "Pickable_ForestCryptRemains01"), E("Crypt Remains 2", "Pickable_ForestCryptRemains02"), E("Crypt Remains 3", "Pickable_ForestCryptRemains03"),
            E("Crypt Remains 4", "Pickable_ForestCryptRemains04"), E("Buried Mountain Remains", "Pickable_MountainRemains01_buried"), E("Meat Pile", "Pickable_MeatPile"),
            E("Charred Skull", "Pickable_Charredskull"), E("Pot Shards", "Pickable_Pot_Shard"), E("Hair Strands 1", "Pickable_Hairstrands01"),
            E("Hair Strands 2", "Pickable_Hairstrands02"), E("Black Core Stand", "Pickable_BlackCoreStand"), E("Molten Core Stand", "Pickable_MoltenCoreStand"),
            E("Surtling Core Stand", "Pickable_SurtlingCoreStand"), E("Mountain Cave Crystal", "Pickable_MountainCaveCrystal"), E("Snowball", "Pickable_Snowball"),
            E("Tar Puddle", "Pickable_Tar"), E("Big Tar Puddle", "Pickable_TarBig")),

        new(BuildTool.Hoe, "Ice",
            E("Ice Blocker", "IceBlocker")),

        // Ground cover: patches of the game's grass and ground plants (see ClutterPrefabs).
        new(BuildTool.Cultivator, "Ground Cover",
            E("Meadows Grass", ClutterPrefabs.Prefix + "meadows_grass_patch"), E("Short Meadows Grass", ClutterPrefabs.Prefix + "meadows_grass_short_patch"), E("Forest Ground Cover", ClutterPrefabs.Prefix + "forest_groundcover_patch"),
            E("Brown Forest Ground Cover", ClutterPrefabs.Prefix + "forest_groundcover_brown_patch"), E("Snowy Forest Ground Cover", ClutterPrefabs.Prefix + "forest_groundcover_snow_patch"), E("Heath Grass", ClutterPrefabs.Prefix + "heathgrass_patch"),
            E("Heath Flowers", ClutterPrefabs.Prefix + "heathflowers_patch"), E("Swamp Grass", ClutterPrefabs.Prefix + "swamp_grass_patch"), E("Swamp Ferns", ClutterPrefabs.Prefix + "swamp_ormbunke_patch"),
            E("Ferns", ClutterPrefabs.Prefix + "ormbunke_patch"), E("Shrubs", ClutterPrefabs.Prefix + "shrub_patch"), E("Mistlands Grass", ClutterPrefabs.Prefix + "mistlands_grass_short_patch"),
            E("Mistlands Rock Plants", ClutterPrefabs.Prefix + "mistlands_rockplant_patch"), E("Ashlands Grass", ClutterPrefabs.Prefix + "ashlands_grass_short_patch"), E("Long Ashlands Grass", ClutterPrefabs.Prefix + "ashlands_grass_long_patch"),
            E("Small Stones", ClutterPrefabs.Prefix + "small_rock1_patch")),

        // More found in the same pass: pickable resources and Jotun statue eyes, Mistlands altar crystals and a few props.
        new(BuildTool.Hammer, "Curios",
            E("Ashstone", "Pickable_Ashstone"), E("Bog Iron Ore", "Pickable_BogIronOre"), E("Tin Ore", "Pickable_Tin"),
            E("Meteorite", "Pickable_Meteorite"), E("Obsidian", "Pickable_Obsidian"), E("Cave Obsidian", "Pickable_MountainCaveObsidian"),
            E("Snowy Branch", "Pickable_Branch_Snow"), E("Royal Jelly", "Pickable_RoyalJelly"), E("Jotun Statue Eye 1", "Morkhalla_Eye1"),
            E("Jotun Statue Eye 2", "Morkhalla_Eye2"), E("Jotun Statue Eye 3", "Morkhalla_Eye3"), E("Jotun Statue Eye 4", "Morkhalla_Eye4"),
            E("Jotun Gem Eye 1", "Morkhalla_Eye5_gemstone"), E("Jotun Gem Eye 2", "Morkhalla_Eye6_gemstone"), E("Jotun Gem Eye 3", "Morkhalla_Eye7_gemstone")),

        new(BuildTool.Cultivator, "Crops",
            E("Wild Oats", "Pickable_Oat"), E("Wild Poteitr", "Pickable_Poteitr")),

        new(BuildTool.Hammer, "Dungeon Decor",
            E("Black Marble Altar Crystal", "blackmarble_altar_crystal"), E("Broken Altar Crystal", "blackmarble_altar_crystal_broken")),

        new(BuildTool.Hammer, "Ashlands Ruins",
            E("Flametal Rock Stand", "FlametalRockstand")),

        new(BuildTool.Hammer, "Gates & Doors",
            E("Jotun Drawbridge", "Morkhalla_Drawbridge"),
            E("Queen's Door", "dungeon_queen_door", "The Seeker Queen's giant door. Opens and closes like any door."),
            E("Queen's Door (No Smoke)", "dungeon_queen_door", "The Seeker Queen's giant door, without the green gas it lets out when open.",
                variant: NoSmokeVariant),
            E("Dvergr Sliding Door", "dvergrtown_slidingdoor", "The sliding metal door from the infested mines."),
            E("Infested Mine Gate", "dvergrtown_creep_door", "The infested mine door, lifting like a portcullis when used.", variant: "Gate", liftGate: true)),

        new(BuildTool.Hoe, "Rocks",
            E("Hard Rock", "Placeable_HardRock"), E("Stone Block", "Placeable_Stone"), E("Big Boulder 1", "placeable_bigrock_01"),
            E("Big Boulder 2", "placeable_bigrock_02")),

        // Black marble pieces the game ships as build pieces but leaves out of the Hammer's menu: the
        // ones Dvergr towns and the infested mines are built from. They're vanilla pieces, so they keep
        // their vanilla cost, station and snap points (the pillars, which have none, get Landscaper's).
        new(BuildTool.Hammer, "Building Structures",
            E("Black Marble Floor 8x8", "blackmarble_floor_large", "A huge black marble slab, 8 by 8 meters."),
            E("Spiked Black Marble Block", "blackmarble_2x2_enforced", "A black marble block reinforced with metal spikes."),
            E("Black Marble Block 2x2x1", "blackmarble_2x2x1"),
            E("Black Marble Pillar 1x4", "blackmarble_column_3", "A tall black marble pillar, 2 by 8 meters."),
            E("Black Marble Slope Block", "blackmarble_slope_1x2"), E("Inverted Black Marble Slope Block", "blackmarble_slope_inverted_1x2"),
            E("Curved Black Marble Stair", "blackmarble_stair_corner"), E("Curved Black Marble Stair (Left)", "blackmarble_stair_corner_left"),
            E("Black Marble Base 2", "blackmarble_base_2"), E("Black Marble Edge 2", "blackmarble_out_2"),
            E("Black Marble Tile Floor 1x1", "blackmarble_tile_floor_1x1"), E("Black Marble Tile Floor 2x2", "blackmarble_tile_floor_2x2"),
            E("Black Marble Tile Wall 1x1", "blackmarble_tile_wall_1x1"), E("Black Marble Tile Wall 2x2", "blackmarble_tile_wall_2x2"),
            E("Black Marble Tile Wall 2x4", "blackmarble_tile_wall_2x4"),
            E("Bronze Head", "blackmarble_head01"), E("Bronze Head 2", "blackmarble_head02"),
            E("Large Bronze Head", "blackmarble_head_big01"), E("Large Bronze Head 2", "blackmarble_head_big02"),
            E("Infested Black Marble Pillar 1x4", "blackmarble_creep_4x1x1"), E("Infested Black Marble Block 4x2x1", "blackmarble_creep_4x2x1"),
            E("Infested Black Marble Slope", "blackmarble_creep_slope_inverted_1x1x2"),
            E("Infested Black Marble Slope 2x2", "blackmarble_creep_slope_inverted_2x2x1"),
            E("Infested Black Marble Stair", "blackmarble_creep_stair")),

        // Working pieces, with a cost to match what they do (see BuildCosts.FixedCosts). The ancient
        // portal is the game's old stone portal: it works like the wooden one, ore and all kept out.
        new(BuildTool.Hammer, "Ruins",
            E("Ancient Stone Portal", "portal", "The old white stone portal with a blue glow. Works like the wooden portal.")),

        new(BuildTool.Hammer, "Workshop Props",
            E("Forge of Potential", "UpgradeStation", "The Deep North's Forge of Potential, working.")),

        new(BuildTool.Hammer, "Dvergr",
            E("Dvergr Demister", "dverger_demister", "A working Dvergr mist disperser."),
            E("Large Dvergr Demister", "dverger_demister_large", "The large Dvergr mist disperser, clearing a wide area.")),

        new(BuildTool.Hoe, "Natural Props",
            E("Giant Red Crystal", "flying_core", "A massive glowing red crystal from the Mistlands.")),

        // Working creature spawners: they spawn their creatures near players, like the ones in the
        // world, unless the Spawners.Enabled setting is off (see CreatureSpawners). Each costs a
        // trophy of what it spawns, and breaking one gives back its cost, not its loot.
        new(BuildTool.Hammer, "Spawners",
            E("Evil Bone Pile", "BonePileSpawner", "Spawns skeletons."),
            E("Swamp Evil Bone Pile", "BonePileSpawner_swamp", "Spawns skeletons of the swamp."),
            E("Body Pile", "Spawner_DraugrPile", "Spawns draugr."),
            E("Greydwarf Nest", "Spawner_GreydwarfNest", "Spawns greydwarfs."),
            E("Effigy of Malice", "Spawner_CharredCross", "Spawns the charred."),
            E("Monument of Torment", "Spawner_CharredStone", "Spawns twitchers and the charred."),
            E("Elite Monument of Torment", "Spawner_CharredStone_Elite", "Spawns twitchers and the charred, warriors among them."))
    };
}
