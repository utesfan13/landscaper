# Changelog

## 0.25.0
- Spawners (new Hammer tab): working creature spawners that spawn their creatures near players like
  the ones in the world: the evil bone piles (skeletons), the body pile (draugr), the Greydwarf nest,
  and the Ashlands' Effigy of Malice and Monuments of Torment (the charred and twitchers). Each costs
  a trophy of what it spawns; breaking one gives back its cost, not its loot. The new
  Spawners.Enabled setting (synced from the server) keeps placed ones as decoration instead.
- Black marble pieces the game has but the Hammer doesn't list, in Building Structures: the 8x8
  floor, the spiked block, the 1x4 pillar, slope blocks, curved stairs, tile floors and walls, bronze
  heads and the infested pieces from the mines. They cost what the vanilla pieces do.
- The Ancient Stone Portal (Ruins): the game's old white stone portal with its blue glow, working
  like the wooden portal.
- The Forge of Potential (Workshop Props), working; the Dvergr demister and large demister (Dvergr),
  working and costing wisps; and a giant glowing red crystal from the Mistlands (Hoe, Natural Props).
- Objects copied onto the Hammer's Copied tab get corner snap points like catalog pieces, so copied
  building pieces line up with each other and with vanilla pieces.
- Vanilla Hammer pieces that come without snap points (rugs, tables, banners and the like) get them
  too; small ones stay free to place.
- Wall-like pieces get their snap points along their middle and floor-like ones on top, as vanilla
  walls and floors have them, instead of on both faces. Snap points follow a piece's solid shape
  rather than its trim, so walls with posts sticking out (the Dvergr walls) line up end to end.
- Tilted pieces snap properly: the tilt used to be added after snapping, which pulled the snapped
  corner away from the point it snapped to. Pieces also keep snapping while Shift is held, so they
  snap however they were turned, tilted sideways or spun. Shift is Landscaper's sideways modifier as
  well as the game's place-without-snapping key; bind Offset.SideModifier to another key to place
  without snapping with Shift again.
- Tilting turns a piece around the point you're aiming at rather than its own base, so the part under
  the cursor stays there and tilted pieces (tall walls especially) snap as easily as upright ones.
- A snap point chosen with the game's snap point choice (Tab) sits right at the cursor on resized and
  tilted pieces too; the game placed it as if the piece were normal size and upright.
- Everything else without snap points (Hoe and Cultivator pieces, statues, item displays, small
  vanilla items) gets corner points to choose with Tab, to put a corner or the base of a rock or tree
  exactly where you aim, or snap it to a building piece. They don't snap by themselves, and nothing
  snaps to them, so trees and rocks don't grab each other.
- Spawners in the catalog can be copied with the copy shortcut; other creature spawners still can't.
- Fixed a startup error with Expand World ("An item with the same key has already been added"),
  which also kept Seasons from starting: the other names placed pieces load under are no longer
  added to the game's prefab list (issue #26).

## 0.24.0
- Trader Camps (new Hammer tab): the camps of the three traders, piece by piece. They're part of
  the camps themselves rather than objects of their own, so like ground cover they're deleted from
  a world loaded without the mod.
  - The Bog Witch's hut, cauldron, table, ladder, stump seats, talismans, hanging thistles, amulet,
    leech and barrel; her table set with its herbs, mushrooms and bones, mushroom-covered barrels and
    stump, bone piles, garlic, piri piri, lovage and a small skull; Greydwarf George, who sits by
    her hut; and Kvastur, her broom, sweeping, for Yggdrasil wood.
  - Haldor's tent, chest, lamp, rune stones, bear rug and wares: barrels of fish, fruit, sweets and
    spears, crates, baskets, a keg, shields, a table of swords and helmets, and his carrot planter.
  - Hildir's tents, wagon, chests, clothes racks, fabric rolls and tables, hat stands, map table,
    carpet, lantern, barrel, flower garland, turnip planter and lox, and her divans: use one to sit
    on it, again to lie down on it, and again to get up.
  - An empty trough, and the three traders themselves, animated, for show (they don't trade).
- White copies of fabric pieces, to tint any colour, each listed as "(White)" next to the original:
  the Jotun banners and rugs, the Fuling banner, the hanging cloths and cloth doors, the charred
  banners, the Dvergr banner and curtain, Hildir's carpet, fabric rolls, clothes racks, fabric
  tables and divans, and the vanilla blue jute curtain, drapes and round carpet (in Furniture).
- White grausten roofs, in the Roofs tab: all six grausten roof pieces in a pale stone, to tint any
  colour, for what the vanilla pieces cost.
- Full feasts, in the Workshop Props tab: all nine, from the Whole Roasted Meadow Boar and the Swamp
  Dweller's Delight to the Northern Morning Fare, shown full and for show only (they can't be
  eaten; without the mod they're the feast). They cost the feast's ingredients, like the vanilla
  feast. The feast props there, which look eaten, are now named "(Eaten)".
- Gear displays (new Hammer tab): weapons, tools, armour and shields an item stand can show, set
  down on their own. Each costs the main material of its recipe, the metal if it has one (a bronze
  sword costs bronze), as much as crafting it takes; gear that's bought costs its price in coins.
- Item displays go on walls too: aimed at a surface 45° or steeper, a display is placed on the
  game's upright item stand, facing out (the rotate keys turn it), the way a trophy or a sword
  hangs; on anything flatter it's set down as before. Without the mod it's an ordinary upright item
  stand.
- Kvastur (Still), in Trophy Displays: the broom standing still, for Yggdrasil wood instead of its
  trophy.
- Queen's Door (No Smoke), in Gates & Doors: the Queen's door without the green gas it lets out
  while open.
- Every piece can be built in normal play: the red pots cost green pot shards and the ancient metal
  bar stack flametal, and displays of items the game never gives out cost the item they copy (the
  female draugr trophy, void ectoplasm and anglerfish, named apart from the originals) or what
  they're made of (the midsummer crown, and the Ashlands gourmet bowl's display, now named Vineberry
  Bunch for what it shows). `landscaper_check` reports any piece that costs an item that can't be
  obtained.
- Pieces placed on Landscaper pieces that only have a detailed collision shape (the Bog Witch's
  table and stumps, the Jotun statues, training dummies) sit on their real surface instead of
  floating above it.

## 0.23.0
- More than 100 more pieces from around the world:
  - Chests (under Storage): every biome's loot chest, the shipwreck chests, the crypt skeleton chest and
    more, as working storage with no loot.
  - Gates and doors (under Doors): the forest crypt door, sunken crypt gates, the Dvergr secret door, the
    Jotun gate doors, the Ashlands fortress gate and the mountain wooden gate. Keys aren't needed.
    Gates that have no door of their own open when used: the Jotun gate doors and the infested mine
    gate lift like a portcullis, the rusty sunken crypt gate swings on its hinge, and the Ashlands
    fortress gate door opens as a double door from the middle, always with its spikes facing out. A
    raised gate can be lowered from where it stands closed. The Queen's door and the Dvergr sliding
    door are here too; the infested mine door in Dungeon Decor is decoration and stays shut.
  - Ashlands arches, wall blocks and charred graves; the Jotun fire pit, coal pile and unlit railing
    torch; the Fuling bed, totem pole and king's totem holder; old wooden roofs; unlit ground
    torches, a bonfire, the Bog Witch's, Haldor's and Hildir's fire pits, and more props.
  - Curios (new tab): small things normally found lying around, such as Dvergr lanterns and steins,
    the dragon and vulture eggs, sword pieces, crypt remains, the core stands, pickable ores and
    stones, royal jelly, and the Jotun statue eyes.
  - The Mistlands altar crystals, the flametal rock stand, the Jotun drawbridge,
    wild oats and poteitr, and a few boulders.
- Ground cover (new Cultivator tab): patches of the game's grass and ground plants, from Meadows
  grass and heath flowers to Mistlands and Ashlands plants, ferns, shrubs and small stones. Resize and
  tint them like any piece. Like cattails and lily pads, they're deleted without the mod.
- Pieces that aren't vanilla build pieces render their own icon: many objects from locations carried
  another piece's icon.
- Whole Jotun statues, normal and big, in the Jotun Halls tab: all the statue parts put together.
- The Jotun statue parts fit together: while placing one, aim at a placed part of a statue the same
  size (or a whole statue) and it goes exactly where it belongs, at that statue's rotation and size.
  Hold Shift to place it freely instead.
- New pieces: Deep North and Jotun chests (the ancient Jotun chest, grausten chest, memorial chest,
  Jotun wooden chest and Deep North chest; working storage, no loot; the ancient Jotun chest costs
  stone, gold and frostwood), the Queen's door, the infested mine door and the Dvergr sliding door.
  Dungeon doors open and close like any door, with no key (doors whose animation only opens, like
  the Dvergr secret door, play it backwards to close); without the mod they're the dungeon doors
  again.
- The other body of the vanilla Armour Stand (male or female, whichever isn't in the Hammer menu)
  in the Furniture tab. Armour stands change pose with the small block at their base.
- Cost review:
  - The ancient Jotun chest costs stone, gold and frostwood as intended, not the black metal chest's
    cost: a piece's own cost now comes before the cost data some world objects carry from other
    pieces. The Ashlands arches and wall blocks cost grausten like the rest of the Ashlands ruins.
  - Every chest costs 10 of what it's made of (frostwood for the Deep North and Jotun chests,
    grausten for the charred fortress chest).
  - Piles cost what they're a pile of: 50 grausten for the Jotun stone pile, 10 coal for the coal
    pile, tar for the tar lump.
  - A whole Jotun statue costs what its parts would together; the Freya and Thor statues more than
    a broken half.
  - Metal pieces cost 1 to 4 iron by size, so a giant's sword costs more than a lantern; unlit
    torches cost no resin.
  - Ground cover patches cost 1; the snowy branch 1 frostwood and the dragon egg 1 dragon egg, what
    picking them gives; the Dvergr trinket 1 bronze.
  - The Fenris hide hangings cost wolf pelts, the Dvergr banner and curtain blue jute, the Queen's
    door and the Dvergr secret door black marble, the Yggdrasil stump Yggdrasil wood, and the
    infested mine gate the same as the infested mine door.
- `landscaper_costlist` console command: writes every Landscaper piece's cost, crafting station and
  what the cost is based on to `BepInEx/landscaper_costs.tsv`, for reviewing costs.
- Landscaper pieces use the build menu's own tags. Landscaper's Decor, Furniture, Roofs, Chests,
  Gates & Doors, Stacks & Piles, Building Structures, Festive and Misc tabs are now the vanilla Decor,
  Furniture, Roof, Storage, Doors, Stacks, Building, Seasonal and Misc tags, so there's one of each.
  Every piece is also tagged by what it is, so a themed piece is listed under its theme and with
  others of its kind: the Jotun and Dvergr chests under Storage too, gates and doors under Doors,
  fires, torches and lanterns under Lighting, beds, chairs and tables under Furniture, banners and
  rugs under Decor. Item displays are decoration, no longer storage like the item stand.

## 0.21.0
- Item displays: food, drinks, trophies, materials and most other items an item stand can hold can be
  set down on their own, on the Hammer's new Food Displays, Trophy Displays and Item Displays tabs.
  Gear (weapons, tools, armor, shields) isn't included. Each is saved as a vanilla item stand holding
  the item, with the stand hidden, so without the mod it's an ordinary item stand with the item on
  it. A display costs its item and gives it back when removed with the hammer; the item can't be
  taken off with the use key.
- Snap points: Landscaper's Hammer pieces (furniture, props, ruins, village pieces and more; not
  statues or item displays) snap to each other and to building pieces like vanilla pieces do, by the
  corners of their shape and the middle of their top and bottom. Hold Shift to place without
  snapping. Can be turned off with Placement.SnapPoints.
- Fixed Alt (or Shift) sometimes staying "held" for Landscaper's controls after coming back to the
  game with Alt+Tab, until it was pressed again.

## 0.20.0
- The size keys also resize the Hoe's and Cultivator's ground tools (level, raise, path, paved road,
  cultivate, replant), from a quarter to five times their size; resizing the height changes how far
  Raise ground lifts. A resized brush can't reach into a ward you can't use.
- The dragon bed (and the Bed prop) sleeps two: a second player can claim the other side, then each
  sleeps on their own side and it's both players' spawn point. If a ward covers the bed, only players
  it permits can claim the other side. The owner or the second player frees that side with
  Shift + E. Both players need Landscaper; without it the bed is the owner's alone.
- Fir trees, small and big firs, fir stumps and old fir logs cost wood instead of core wood, as fir
  trees drop wood (pines still cost core wood).
- Fixed the Fuling roofs listing lox pelt twice in their cost. A cost never lists an item twice now.
- Fixed Landscaper chests (crates, barrels, the wardrobe and other storage props) losing their
  contents when removed: they now drop what's in them, like a vanilla chest.
- Landscaper storage props can't be broken while they hold anything, by players without the mod or
  after uninstalling either (most aren't chests without the mod, so breaking one would lose its
  contents). They can still be removed with the hammer, which drops the contents.
- Every Landscaper piece is saved for good, whatever object it's made from (the game deletes objects
  that aren't, when their owner leaves). Pieces placed earlier are fixed when their owner loads them.
- Resizing a campfire, hearth or other piece with an area no longer changes the area: warmth, the
  base area and the like stay their vanilla size. The burn area still follows the flames.
- Seeds and saplings planted off cultivated ground or outside their biomes (which relaxed placement
  allows) now grow. Before, the game marked them unhealthy, so they never grew and some crops were
  removed. They still need sunlight and room to grow.
- Indestructible pieces also stay unbroken for players without the mod: they're saved with a health
  far beyond any damage, which the game reads with or without Landscaper. This covers build pieces
  (so unsupported floating builds no longer collapse), trees, logs, props and rocks. The same goes for
  Landscaper trees, logs, rocks and props while General.DecorativeOnly is on; turning it off gives
  them their normal health back. Pieces placed earlier are updated the next time their owner loads
  them with this version.
- Forever saplings and seedlings also stay saplings for players without the mod, and after
  uninstalling (before, they loaded as the normal, growing version). Ones placed earlier are updated
  the next time their owner loads them.

## 0.19.0
- Dedicated servers no longer need the mod: players with Landscaper can join a server without it
  (every player still needs it, at the same minor version). See "Dedicated servers" in the README.
- Placed pieces are saved under their game object's name the moment they're created, rather than a
  moment later, so a server without the mod never sees a name it doesn't know.

## 0.18.0
- Copying a piece also copies how far it was nudged up or down (for pieces placed from now on).
- Forever saplings and seedlings on the Cultivator: every vanilla tree sapling, crop and mushroom
  seedling and vine sapling, as a version that never grows. Without the mod they load as the normal,
  growing version; reinstalled before they've grown, they're forever versions again.
- Vanilla saplings and seed crops can be resized and tinted, and keep their size and tint when they
  grow into trees and crops.
- "No tint" is part of the tint preset cycle: stepping back from a preset returns to the untinted look.
- Removed the Sunken Crypt Tower Wall, which was invisible when placed. Ones already placed can still
  be removed.
- Fixed a "new piece" message repeating on every item pickup when another mod has a piece with the
  same name as a Landscaper piece (such as a "Dvergr Banner").

## 0.17.3
- Pond water no longer turns white like snow in the mountains and in snowy weather.
- Webs are placed with the bottom of the web itself exactly at the crosshair (measured from the web's
  strands, since the horizontal webs are sheets turned 45 degrees inside a much taller box), and their
  icon is the web texture, since the strands don't show in a rendered icon.

## 0.17.2
- The web pieces are placed around the crosshair instead of starting at the far edge of their model
  (often off screen), and their icons are zoomed in so the strands show. Webs placed earlier appear
  moved by the same amount; re-place any that end up in the wrong spot.
- Removed the Dragon Egg Cup: the game keeps its model hidden (it only holds the egg in eagle nests),
  so a placed one was invisible. Ones already placed can still be removed.

## 0.17.1
- Icons of pieces whose model sits away from its origin, such as the big Jotun statue horns, are
  framed to fill the icon instead of coming out tiny.

## 0.17.0
- Pieces cost the wood, stone and bone of their biome: core wood for the Black Forest, ancient bark
  for the Swamp, obsidian for the Mountains, fine wood for the Plains, Yggdrasil wood and black marble
  for the Mistlands, ashwood, grausten and charred bone for the Ashlands, frostwood for the Deep North.
- Pieces need a crafting station like vanilla ones, the one that fits their material: stonecutter
  (stone, obsidian, black marble, grausten, ore rocks; 2 m or larger, the workbench below that), forge (bronze, iron; black forge for Mistlands
  and later metal) or workbench (everything else). Cultivator pieces (trees, plants, crops) need none.
- Ore rocks cost their ore and scrap piles scrap iron, and never mine for more than they cost; Jotun
  stonework, statues and the Morkborg gate cost grausten; cloth hangings, the Fuling banner and Jotun
  rugs red jute (and 2 more on Jotun and charred banners); Fuling walls, stairs and ladder 2 linen thread on top; the Fuling straw pile 2 flax and 2 barley; the webs 2 resin and 2 linen thread; the infested growths resin plus 1 black marble; the Jotun training dummies plain wood; no resin for the Mead Cauldron (Prop); Fuling roofs lox pelts; Fuling roofs lox pelts by size on top; the Jotun bridge fine wood; the Jotun rubble pile
  frostwood; Bog Witch rugs their fur; trophy stands their trophy.
- Lily pads rest on the water: the preview snaps to the surface (ponds included), and placed ones
  rise and fall with the waves and follow a pond's level. Nudging up or down sets their height above
  the surface.
- `landscaper_costs [on|off]` console command (host or admin): build costs off or on for every piece,
  vanilla ones included.
- Pieces unlock like vanilla ones: they show up once you've found all their materials, with one
  message saying how many unlocked. Pieces earlier versions unlocked straight away are locked again
  until then.

## 0.16.0
- Uninstalling no longer deletes placed Landscaper pieces: each is saved as the game object it's made
  from, with a tag, so without the mod it loads as that ordinary object and with it (reinstalled) as
  the Landscaper piece again, size and tint included. Pieces placed earlier are converted when they
  next load. Cattails and lily pads, built from ground clutter, still need the mod.
- Vanilla build pieces can be resized, tinted, tilted and nudged too (all but ships and carts), and
  copying one takes its size, tint and tilt. They stay ordinary vanilla pieces: same menu, cost and
  unlocks, and without the mod they're just normal size and colour again, not deleted.
- Landscaper no longer lists its own copies of vanilla build pieces (extra furniture, lights, roofs,
  stacks); the adjustable vanilla pieces replace them, and ones already placed are saved as the vanilla
  piece. Scaled variants, functional props, the turf roofs and festive pieces stay.
- `Placement.IgnoreRules` covers every piece, not just Landscaper's.
- New Crops tab on the Cultivator: fully grown carrots, turnips, onions, barley, flax and kale, and
  the seed stage of carrots, turnips, onions and kale.
- Pickables that are used up when picked (crops, loose stones, branches) cost exactly what picking
  them gives; ones that grow back still cost 5.
- Placed trees, rocks and plants stay where you put them. About 20 seconds after loading, the game
  snapped them to the terrain: sunken pieces popped up, and raised ones or ones placed on floors
  dropped down.
- The turf (grass) roof pieces had the thatch roof's icons, so they looked like thatch in the menu;
  they now show their own.

## 0.15.1
- Fixed the Old Pine Log, which failed to load properly once placed and couldn't be chopped. Logs
  already placed work again.
- Quieter log: only problems and a one-line summary are logged at startup.

## 0.15.0
- The mod's ID is now `utesfan13.landscaper`, so its config file is `BepInEx/config/utesfan13.landscaper.cfg`.
  To keep your settings from an earlier version, copy `landscaper.valheim.cfg` to that name. Every player
  needs 0.15.x to play together.

## 0.14.3
- `landscaper_remove` only removes your own pieces (admins and the host can remove anyone's), and never
  inside a ward you don't have access to.
- Removed the one-time migration from the mod's old config file name.

## 0.14.2
- Pieces moved to another tool keep their placed copies, and catalog entries can list former names.
- New `landscaper_check` console command to check the catalog after a Valheim update.
- Build settings for other install folders and mod manager profiles.

## 0.14.1
- Turning the mod off (`General.Enabled`) no longer deletes placed pieces from a hosted world.
- Pieces that can't be registered are kept as invisible stand-ins instead of being deleted.
- A custom entry's rotation sets the piece's starting tilt.
- Pouring pond water into an existing pond adds the right amount.
- Monster spawners and boss altars can't be copied.

## 0.14.0
- Breaking a placed piece gives back its build cost instead of better resources (ore, fine wood,
  loot); rocks and trees bought with stone or wood still drop stone or wood.
- Lower per-frame work while building, and lighter tint checks on placed pieces.

## 0.13.0
- `Placement.IgnoreRules`: place Landscaper pieces where Valheim normally refuses, except over players,
  inside other players' wards, or with nothing aimed at. Hoe and Cultivator pieces can be placed on
  floors and objects.
- Scroll modes: `/` switches Alt/Shift + scroll between tilting (the default) and moving.
- Copying an object takes its exact rotation.

## 0.12.0
- Functional furniture: prop chests, chairs, benches and beds work like the vanilla pieces they look like.
- Cost fixes for wooden pieces in stone tabs, pots, cauldrons and guck sacks.

## 0.11.0
- 123 more decor pieces: roofs, lights, rugs, festive pieces, stacks and piles, and more furniture.

## 0.10.0
- Pond water for the Hoe, tree sway that scales with a tree's size, and cheaper loose stones and branches.

## Earlier versions
- Hundreds of trees, rocks, plants, ruins and props on the Cultivator, Hoe and Hammer.
- In-game scaling, tinting, nudging, removal, copying of world objects, build costs and indestructible
  placement, with a multiplayer version check and settings synced from the server.
