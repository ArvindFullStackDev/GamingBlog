using GamingBlog.Api.Models;

namespace GamingBlog.Api.Data;

/// <summary>
/// Static cheat-code seed data for the games shown as thumbnails in the UI.
/// The first entry (GTA San Andreas) is the featured, fully populated game.
/// </summary>
public static class CheatCatalog
{
    public static readonly IReadOnlyList<CheatGame> Games =
    [
        new CheatGame(
            1, "Grand Theft Auto: San Andreas", "GTA San Andreas", "Action / Open World",
            "🚗", "linear-gradient(135deg, #a5d8ff 0%, #c4b5fd 55%, #f9a8d4 100%)", "violet", "PC",
            20,
            [
                new CheatCode(1, "Player", "HESOYAM", "Restore health and armour, and receive $250,000"),
                new CheatCode(2, "Player", "BAGUVIX", "Infinite health"),
                new CheatCode(3, "Player", "CVWXKYL", "Infinite oxygen while underwater"),
                new CheatCode(4, "Player", "AEZAKMI", "Never wanted by the police"),
                new CheatCode(5, "Player", "LJSPQK", "Six-star wanted level"),
                new CheatCode(6, "Weapons", "LXGIWYL", "Weapon set 1 - Thug's Tools"),
                new CheatCode(7, "Weapons", "KJKSZPJ", "Weapon set 2 - Professional Tools"),
                new CheatCode(8, "Weapons", "UZUMYMW", "Weapon set 3 - Nutter Tools"),
                new CheatCode(9, "Weapons", "FPSDRHX", "Infinite ammunition"),
                new CheatCode(10, "Vehicles", "RIPAZHA", "Cars can fly"),
                new CheatCode(11, "Vehicles", "AIWPRTON", "Spawn a Rhino tank"),
                new CheatCode(12, "Vehicles", "JUMPJET", "Spawn a Hydra fighter jet"),
                new CheatCode(13, "Vehicles", "OHDUDE", "Spawn a Hunter helicopter"),
                new CheatCode(14, "Vehicles", "URKQSRK", "Spawn a stunt plane"),
                new CheatCode(15, "Vehicles", "AFSNMSMW", "Boats can fly"),
                new CheatCode(16, "Vehicles", "BUBBLECARS", "Cars float away when hit"),
                new CheatCode(17, "Vehicles", "DRIVEONWATER", "Cars can drive on water (Definitive Edition)"),
                new CheatCode(18, "Extras", "EXPANDDOME", "Everyone has a big head (Definitive Edition)"),
                new CheatCode(19, "Extras", "TAXINITRO", "Taxis gain nitro and hydraulics (Definitive Edition)"),
                new CheatCode(20, "Extras", "DOTHEPIMPCHEAT", "Prostitutes pay you (Definitive Edition)"),

                // Xbox button combinations
                new CheatCode(21, "Player", "RB, RT, LB, A, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full health, full armour and $250,000", "Xbox"),
                new CheatCode(22, "Player", "DOWN, A, RIGHT, LEFT, RIGHT, RB, RIGHT, DOWN, UP, Y", "Almost infinite health", "Xbox"),
                new CheatCode(23, "Weapons", "LB, RB, X, RB, LEFT, RT, RB, LEFT, X, DOWN, LB, LB", "Infinite ammunition", "Xbox"),
                new CheatCode(24, "Weapons", "RB, RT, LB, RT, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Weapon set 1 - Thug's Tools", "Xbox"),
                new CheatCode(25, "Vehicles", "LEFT, RIGHT, LB, LT, RB, RT, UP, DOWN, LEFT, RIGHT", "Spawn a jetpack", "Xbox"),
                new CheatCode(26, "Vehicles", "B, B, LB, B, B, B, LB, LT, RB, Y, B, Y", "Spawn a Rhino tank", "Xbox"),
                new CheatCode(27, "Vehicles", "Y, Y, X, B, A, LB, LB, DOWN, UP", "Spawn a Hydra fighter jet", "Xbox"),
                new CheatCode(28, "Player", "RB, RB, B, RT, UP, DOWN, UP, DOWN, UP, DOWN", "Clear wanted level", "Xbox"),

                // PlayStation button combinations
                new CheatCode(29, "Player", "R1, R2, L1, X, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full health, full armour and $250,000", "PlayStation"),
                new CheatCode(30, "Player", "DOWN, X, RIGHT, LEFT, RIGHT, R1, RIGHT, DOWN, UP, TRIANGLE", "Almost infinite health", "PlayStation"),
                new CheatCode(31, "Weapons", "L1, R1, SQUARE, R1, LEFT, R2, R1, LEFT, SQUARE, DOWN, L1, L1", "Infinite ammunition", "PlayStation"),
                new CheatCode(32, "Weapons", "R1, R2, L1, R2, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Weapon set 1 - Thug's Tools", "PlayStation"),
                new CheatCode(33, "Vehicles", "LEFT, RIGHT, L1, L2, R1, R2, UP, DOWN, LEFT, RIGHT", "Spawn a jetpack", "PlayStation"),
                new CheatCode(34, "Vehicles", "CIRCLE, CIRCLE, L1, CIRCLE, CIRCLE, CIRCLE, L1, L2, R1, TRIANGLE, CIRCLE, TRIANGLE", "Spawn a Rhino tank", "PlayStation"),
                new CheatCode(35, "Player", "R1, R1, CIRCLE, R2, UP, DOWN, UP, DOWN, UP, DOWN", "Clear wanted level", "PlayStation"),

                // Nintendo Switch button combinations
                new CheatCode(36, "Player", "R, ZR, L, B, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full health, full armour and $250,000", "Switch"),
                new CheatCode(37, "Weapons", "L, R, Y, R, LEFT, ZR, R, LEFT, Y, DOWN, L, L", "Infinite ammunition", "Switch"),
                new CheatCode(38, "Weapons", "R, ZR, L, ZR, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Weapon set 1 - Thug's Tools", "Switch"),
                new CheatCode(39, "Vehicles", "LEFT, RIGHT, L, ZL, R, ZR, UP, DOWN, LEFT, RIGHT", "Spawn a jetpack", "Switch"),
                new CheatCode(40, "Player", "UP, UP, X, X, UP, UP, LEFT, RIGHT, Y, ZR, ZR", "Super jump", "Switch"),
                new CheatCode(41, "Extras", "X, UP, RIGHT, DOWN, ZL, L, Y", "Fast gameplay", "Switch")
            ]),

        new CheatGame(
            2, "Grand Theft Auto V", "GTA V", "Action / Open World",
            "🌴", "linear-gradient(135deg, #ffd8a8 0%, #ffa8a8 55%, #f9a8d4 100%)", "peach", "PC / Console",
            6,
            [
                new CheatCode(1, "Player", "1-999-724-654-5537", "Maximum health and armour"),
                new CheatCode(2, "Player", "1-999-769-3787", "Receive a parachute"),
                new CheatCode(3, "Player", "1-999-762-5387", "Skyfall - drop from high above"),
                new CheatCode(4, "Vehicles", "1-999-4653-4611", "Repair the current vehicle"),
                new CheatCode(5, "Vehicles", "1-999-2276-78676", "Spawn a Buzzard attack helicopter"),
                new CheatCode(6, "Vehicles", "1-999-282-2537", "Spawn a PCJ-600 motorcycle"),

                new CheatCode(7, "Player", "B, LB, RB, Y, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Maximum health and armour", "Xbox"),
                new CheatCode(8, "Player", "RB, RB, B, RB, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Clear wanted level", "Xbox"),
                new CheatCode(9, "Player", "LEFT, LEFT, RB, RB, LEFT, RIGHT, LEFT, RB, LEFT, LEFT", "Skyfall - drop from high above", "Xbox"),
                new CheatCode(10, "Vehicles", "LB, LB, RB, LB, LB, RB, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Spawn a Buzzard attack helicopter", "Xbox"),

                new CheatCode(11, "Player", "CIRCLE, L1, R1, TRIANGLE, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Maximum health and armour", "PlayStation"),
                new CheatCode(12, "Player", "R1, R1, CIRCLE, R1, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Clear wanted level", "PlayStation"),
                new CheatCode(13, "Player", "LEFT, LEFT, R1, R1, LEFT, RIGHT, LEFT, R1, LEFT, LEFT", "Skyfall - drop from high above", "PlayStation"),
                new CheatCode(14, "Vehicles", "L1, L1, R1, L1, L1, R1, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Spawn a Buzzard attack helicopter", "PlayStation")
            ]),

        new CheatGame(
            3, "Grand Theft Auto: Vice City", "GTA Vice City", "Action / Open World",
            "🌅", "linear-gradient(135deg, #f9a8d4 0%, #c4b5fd 55%, #a5d8ff 100%)", "pink", "PC",
            6,
            [
                new CheatCode(1, "Money", "IFIWEREARICHMAN", "Receive $1,000,000"),
                new CheatCode(2, "Weapons", "THUGSTOOLS", "Weapon set 1 - Thug Tools"),
                new CheatCode(3, "Weapons", "PROFESSIONALTOOLS", "Weapon set 2 - Professional Tools"),
                new CheatCode(4, "Weapons", "NUKETOOLS", "Weapon set 3 - Nutter Tools"),
                new CheatCode(5, "Vehicles", "PANZER", "Spawn a tank"),
                new CheatCode(6, "Police", "ASNAEB", "Clear your wanted level"),

                new CheatCode(7, "Player", "RB, RT, LB, B, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full health", "Xbox"),
                new CheatCode(8, "Player", "RB, RT, LB, A, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full armour", "Xbox"),
                new CheatCode(9, "Weapons", "RB, RT, LB, RT, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Weapon set 1 - Thug Tools", "Xbox"),
                new CheatCode(10, "Police", "RB, RB, B, RT, UP, DOWN, UP, DOWN, UP, DOWN", "Clear wanted level", "Xbox"),

                new CheatCode(11, "Player", "R1, R2, L1, CIRCLE, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full health", "PlayStation"),
                new CheatCode(12, "Player", "R1, R2, L1, X, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Full armour", "PlayStation"),
                new CheatCode(13, "Weapons", "R1, R2, L1, R2, LEFT, DOWN, RIGHT, UP, LEFT, DOWN, RIGHT, UP", "Weapon set 1 - Thug Tools", "PlayStation"),
                new CheatCode(14, "Police", "R1, R1, CIRCLE, R2, UP, DOWN, UP, DOWN, UP, DOWN", "Clear wanted level", "PlayStation")
            ]),

        new CheatGame(
            4, "Minecraft", "Minecraft", "Sandbox",
            "🧱", "linear-gradient(135deg, #b2f2bb 0%, #8ce99a 55%, #c0eb75 100%)", "mint", "PC / Console",
            6,
            [
                new CheatCode(1, "Items", "/give @p diamond_sword 1", "Give yourself a diamond sword"),
                new CheatCode(2, "World", "/gamerule keepInventory true", "Keep your items when you die"),
                new CheatCode(3, "Effects", "/effect @p speed 3600 2", "Speed boost for one hour"),
                new CheatCode(4, "Movement", "/tp @p 0 100 0", "Teleport to coordinates 0, 100, 0"),
                new CheatCode(5, "World", "/time set day", "Set the time to daytime"),
                new CheatCode(6, "World", "/weather clear", "Clear the weather"),

                new CheatCode(7, "World", "/time set day", "Set the time to daytime", "Xbox"),
                new CheatCode(8, "Items", "/give @p diamond_sword 1", "Give yourself a diamond sword", "Xbox"),
                new CheatCode(9, "Effects", "/effect @p speed 3600 2", "Speed boost for one hour", "Xbox"),

                new CheatCode(10, "World", "/time set day", "Set the time to daytime", "PlayStation"),
                new CheatCode(11, "Items", "/give @p diamond_sword 1", "Give yourself a diamond sword", "PlayStation"),
                new CheatCode(12, "Effects", "/effect @p speed 3600 2", "Speed boost for one hour", "PlayStation"),

                new CheatCode(13, "World", "/time set day", "Set the time to daytime", "Switch"),
                new CheatCode(14, "Items", "/give @p diamond_sword 1", "Give yourself a diamond sword", "Switch")
            ]),

        new CheatGame(
            5, "The Sims 4", "The Sims 4", "Life Simulation",
            "🏡", "linear-gradient(135deg, #c0eb75 0%, #a5d8ff 55%, #b197fc 100%)", "mint", "PC / Console",
            6,
            [
                new CheatCode(1, "Money", "motherlode", "Add §50,000 to household funds"),
                new CheatCode(2, "Money", "kaching", "Add §1,000 to household funds"),
                new CheatCode(3, "Money", "rosebud", "Add §1,000 (classic cheat)"),
                new CheatCode(4, "Build", "testingcheats true", "Enable testing cheats"),
                new CheatCode(5, "Build", "moveobjects on", "Move objects anywhere, even overlapping"),
                new CheatCode(6, "Build", "bb.showhiddenobjects", "Unlock hidden buy-mode objects"),

                new CheatCode(7, "Money", "Pause menu → Options → Cheats → motherlode", "Add §50,000 to household funds", "Xbox"),
                new CheatCode(8, "Build", "Pause menu → Options → Cheats → testingcheats true", "Enable testing cheats", "Xbox"),

                new CheatCode(9, "Money", "Pause menu → Options → Cheats → motherlode", "Add §50,000 to household funds", "PlayStation"),
                new CheatCode(10, "Build", "Pause menu → Options → Cheats → testingcheats true", "Enable testing cheats", "PlayStation"),

                new CheatCode(11, "Money", "Pause menu → Options → Cheats → motherlode", "Add §50,000 to household funds", "Switch")
            ]),

        new CheatGame(
            6, "The Elder Scrolls V: Skyrim", "Skyrim", "RPG",
            "🐉", "linear-gradient(135deg, #91a7ff 0%, #b197fc 55%, #e599f7 100%)", "violet", "PC",
            6,
            [
                new CheatCode(1, "Player", "tgm", "Toggle god mode"),
                new CheatCode(2, "Player", "tm", "Toggle all magic"),
                new CheatCode(3, "Movement", "tcl", "Toggle collision - walk through walls"),
                new CheatCode(4, "Items", "player.additem 0000000F 1000", "Add 1,000 gold"),
                new CheatCode(5, "Player", "player.setlevel 100", "Set your level to 100"),
                new CheatCode(6, "World", "killall", "Defeat all nearby NPCs")
            ]),

        new CheatGame(
            7, "Counter-Strike 2", "Counter-Strike 2", "FPS",
            "🔫", "linear-gradient(135deg, #ffc078 0%, #ffa8a8 55%, #ffd43b 100%)", "coral", "PC",
            6,
            [
                new CheatCode(1, "Server", "sv_cheats 1", "Enable cheats on the local server"),
                new CheatCode(2, "Player", "god", "God mode - take no damage"),
                new CheatCode(3, "Movement", "noclip", "Fly through walls and geometry"),
                new CheatCode(4, "Weapons", "give weapon_ak47", "Give yourself an AK-47"),
                new CheatCode(5, "Weapons", "sv_infinite_ammo 1", "Infinite ammunition"),
                new CheatCode(6, "Server", "mp_buytime 9999", "Unlimited buy time")
            ]),

        new CheatGame(
            8, "Portal 2", "Portal 2", "Puzzle",
            "🌀", "linear-gradient(135deg, #a5d8ff 0%, #91a7ff 55%, #b2f2bb 100%)", "blue", "PC / Console",
            5,
            [
                new CheatCode(1, "Server", "sv_cheats 1", "Enable cheats on the local server"),
                new CheatCode(2, "Player", "god", "Invulnerability to damage"),
                new CheatCode(3, "Movement", "noclip", "Fly through test chambers"),
                new CheatCode(4, "Weapons", "impulse 101", "Give all weapons"),
                new CheatCode(5, "Player", "buddha", "Take reduced damage")
            ]),

        new CheatGame(
            9, "VALORANT", "Valorant", "Tactical FPS",
            "🎯", "linear-gradient(135deg, #ffa8a8 0%, #ffc078 55%, #f9a8d4 100%)", "coral", "PC",
            13,
            [
                new CheatCode(1, "Setup", "Play → Custom Game → Cheats: On", "Enable cheats when creating the custom lobby"),
                new CheatCode(2, "Player", "Ghost Mode", "Walk through walls and outside the map - bind it to a key"),
                new CheatCode(3, "Player", "Invulnerability", "You cannot die, even when you go out of bounds"),
                new CheatCode(4, "Player", "Auto-Respawn", "Respawn where you died instead of at your spawn"),
                new CheatCode(5, "Player", "Agent For Next Round", "Swap agent without leaving the custom game"),
                new CheatCode(6, "Weapons", "Infinite Ammo", "Never run out of bullets while practising spray control"),
                new CheatCode(7, "Weapons", "Infinite Magazines", "Never reload your weapon"),
                new CheatCode(8, "Abilities", "Infinite Abilities", "Refresh abilities instantly to spam lineups"),
                new CheatCode(9, "Economy", "Infinite Credits", "Buy every gun and ability you want"),
                new CheatCode(10, "Economy", "Ignore Shopping Restrictions", "Buy anything at any time during the round"),
                new CheatCode(11, "Match", "Pause Match Timer", "Freeze the round clock where it is"),
                new CheatCode(12, "Match", "End Game Phase", "Skip straight to the next phase of the match"),
                new CheatCode(13, "Match", "Restart Game", "Start again from the first-round buy phase")
            ]),

        new CheatGame(
            10, "Grand Theft Auto VI", "GTA 6", "Action / Open World",
            "🌺", "linear-gradient(135deg, #f9a8d4 0%, #ffa8a8 55%, #a5d8ff 100%)", "pink", "Console",
            34,
            [
                // Xbox D-pad combos (phone → hold LB → RB → combo)
                new CheatCode(1, "Extras", "UP (D-pad) → hold LB → RB → combo", "How to enter GTA 6 cheats on Xbox", "Xbox"),
                new CheatCode(2, "Money", "UP, RIGHT, DOWN, LEFT, UP, LEFT, DOWN, RIGHT", "Receive $250,000", "Xbox"),
                new CheatCode(3, "Player", "UP, LEFT, RIGHT, UP, UP, LEFT, RIGHT, UP, LEFT, RIGHT", "Drunk mode", "Xbox"),
                new CheatCode(4, "Wanted", "LEFT, DOWN, RIGHT, DOWN, UP, DOWN, UP", "Raise heat level across the map", "Xbox"),
                new CheatCode(5, "Wanted", "LEFT, DOWN, RIGHT, DOWN, UP, RIGHT, UP", "Raise wanted level", "Xbox"),
                new CheatCode(6, "Player", "DOWN, UP, UP, DOWN, UP, DOWN, UP, DOWN, UP, RIGHT", "Unlimited focus", "Xbox"),
                new CheatCode(7, "Health", "DOWN, UP, LEFT, UP, UP, UP, UP, UP, DOWN, DOWN", "Body armor added to your loadout", "Xbox"),
                new CheatCode(8, "Weapons", "DOWN, UP, RIGHT, DOWN, LEFT, LEFT, UP, UP, DOWN, LEFT", "Maximum ammo", "Xbox"),
                new CheatCode(9, "Weapons", "DOWN, UP, RIGHT, DOWN, LEFT, LEFT, UP, DOWN, DOWN, DOWN", "Infinite ammo", "Xbox"),
                new CheatCode(10, "Weapons", "DOWN, UP, RIGHT, DOWN, LEFT, LEFT, UP, DOWN, DOWN, UP", "No reload", "Xbox"),
                new CheatCode(11, "Weapons", "DOWN, UP, LEFT, LEFT, RIGHT, DOWN, DOWN, UP, DOWN", "Attack force - bullets launch targets", "Xbox"),
                new CheatCode(12, "Weapons", "DOWN, UP, LEFT, LEFT, RIGHT, DOWN, DOWN, UP, RIGHT", "Exploding sports balls", "Xbox"),
                new CheatCode(13, "Vehicles", "DOWN, UP, LEFT, LEFT, RIGHT, DOWN, LEFT, UP, DOWN", "Vehicle collisions launch targets", "Xbox"),
                new CheatCode(14, "Vehicles", "LEFT, UP, RIGHT, DOWN, LEFT, LEFT, UP, LEFT", "Spawn a Maibatsu Boomazoom", "Xbox"),
                new CheatCode(15, "Vehicles", "LEFT, UP, RIGHT, DOWN, LEFT, RIGHT, RIGHT, UP", "Spawn an MTL Pumper", "Xbox"),
                new CheatCode(16, "Vehicles", "LEFT, UP, RIGHT, DOWN, LEFT, RIGHT, RIGHT, DOWN", "Spawn an HVY Bulldozer", "Xbox"),
                new CheatCode(17, "World", "DOWN, RIGHT, UP, DOWN, RIGHT, UP, RIGHT", "Cycle the weather", "Xbox"),

                // PlayStation D-pad combos (phone → hold L1 → R1 → combo)
                new CheatCode(1, "Extras", "UP (D-pad) → hold L1 → R1 → combo", "How to enter GTA 6 cheats on PlayStation", "PlayStation"),
                new CheatCode(2, "Money", "UP, RIGHT, DOWN, LEFT, UP, LEFT, DOWN, RIGHT", "Receive $250,000", "PlayStation"),
                new CheatCode(3, "Player", "UP, LEFT, RIGHT, UP, UP, LEFT, RIGHT, UP, LEFT, RIGHT", "Drunk mode", "PlayStation"),
                new CheatCode(4, "Wanted", "LEFT, DOWN, RIGHT, DOWN, UP, DOWN, UP", "Raise heat level across the map", "PlayStation"),
                new CheatCode(5, "Wanted", "LEFT, DOWN, RIGHT, DOWN, UP, RIGHT, UP", "Raise wanted level", "PlayStation"),
                new CheatCode(6, "Player", "DOWN, UP, UP, DOWN, UP, DOWN, UP, DOWN, UP, RIGHT", "Unlimited focus", "PlayStation"),
                new CheatCode(7, "Health", "DOWN, UP, LEFT, UP, UP, UP, UP, UP, DOWN, DOWN", "Body armor added to your loadout", "PlayStation"),
                new CheatCode(8, "Weapons", "DOWN, UP, RIGHT, DOWN, LEFT, LEFT, UP, UP, DOWN, LEFT", "Maximum ammo", "PlayStation"),
                new CheatCode(9, "Weapons", "DOWN, UP, RIGHT, DOWN, LEFT, LEFT, UP, DOWN, DOWN, DOWN", "Infinite ammo", "PlayStation"),
                new CheatCode(10, "Weapons", "DOWN, UP, RIGHT, DOWN, LEFT, LEFT, UP, DOWN, DOWN, UP", "No reload", "PlayStation"),
                new CheatCode(11, "Weapons", "DOWN, UP, LEFT, LEFT, RIGHT, DOWN, DOWN, UP, DOWN", "Attack force - bullets launch targets", "PlayStation"),
                new CheatCode(12, "Weapons", "DOWN, UP, LEFT, LEFT, RIGHT, DOWN, DOWN, UP, RIGHT", "Exploding sports balls", "PlayStation"),
                new CheatCode(13, "Vehicles", "DOWN, UP, LEFT, LEFT, RIGHT, DOWN, LEFT, UP, DOWN", "Vehicle collisions launch targets", "PlayStation"),
                new CheatCode(14, "Vehicles", "LEFT, UP, RIGHT, DOWN, LEFT, LEFT, UP, LEFT", "Spawn a Maibatsu Boomazoom", "PlayStation"),
                new CheatCode(15, "Vehicles", "LEFT, UP, RIGHT, DOWN, LEFT, RIGHT, RIGHT, UP", "Spawn an MTL Pumper", "PlayStation"),
                new CheatCode(16, "Vehicles", "LEFT, UP, RIGHT, DOWN, LEFT, RIGHT, RIGHT, DOWN", "Spawn an HVY Bulldozer", "PlayStation"),
                new CheatCode(17, "World", "DOWN, RIGHT, UP, DOWN, RIGHT, UP, RIGHT", "Cycle the weather", "PlayStation")
            ])
    ];
}
