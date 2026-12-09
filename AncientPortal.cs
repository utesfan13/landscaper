using HarmonyLib;

namespace Landscaper;

/// <summary>
/// The Ancient Stone Portal is the game's old stone portal ("portal"), saved under that name like any
/// Landscaper piece (see SavedPieces). The game links only portals it has on a list of its own, and
/// decides what goes on it from the saved prefab:
/// <list type="bullet">
/// <item>Which prefabs count is fixed when the game starts, so make sure the old portal is among them.</item>
/// <item>A new object is checked once, when it's created, and a placed piece is still under its
/// Landscaper name then: it's only saved as "portal" a moment later. Objects loaded with the world
/// are only checked if they were saved as portals. So <see cref="Register"/> repeats the check
/// whenever SavedPieces sets a piece's saved prefab, for new pieces and for ones placed before.</item>
/// </list>
/// A server gets the check again when a client sends it the portal, but it needs the mod too, for
/// the first point. The game re-links portals every few seconds, so a registered portal connects
/// to one with the same tag shortly after.
/// </summary>
internal static class AncientPortal
{
    private const string PrefabName = "portal";

    private static readonly Action<ZDOMan, ZDO, int> AddIfPortal =
        AccessTools.MethodDelegate<Action<ZDOMan, ZDO, int>>(AccessTools.Method(typeof(ZDOMan), "AddIfPortal"));

    /// <summary>Puts the object on the game's portal list if its saved prefab is a portal; no-op otherwise or if already listed.</summary>
    public static void Register(ZDO zdo)
    {
        if (ZDOMan.instance is { } zdoMan && Game.instance is { } game && game.PortalPrefabHash.Contains(zdo.GetPrefab()))
        {
            AddIfPortal(zdoMan, zdo, zdo.GetPrefab());
        }
    }

    [HarmonyPatch(typeof(Game), "Awake")]
    private static class GameAwakePatch
    {
        private static void Postfix(Game __instance)
        {
            var hash = PrefabName.GetStableHashCode();
            if (!__instance.PortalPrefabHash.Contains(hash))
            {
                __instance.PortalPrefabHash.Add(hash);
            }
        }
    }
}
