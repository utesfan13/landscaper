using HarmonyLib;

namespace Landscaper;

/// <summary>
/// The Spawners tab's pieces are the game's own creature spawners (an evil bone pile, a Greydwarf
/// nest, ...) and spawn creatures near players like the ones in the world. The Spawners.Enabled
/// setting turns that off for placed ones, which then stay as decoration; spawners that came with
/// the world are untouched. Spawning runs on the spawner's owner, whose synced setting decides.
/// </summary>
internal static class CreatureSpawners
{
    /// <summary>Reads the Spawners.Enabled setting.</summary>
    public static Func<bool> Enabled { get; set; } = () => true;

    [HarmonyPatch(typeof(SpawnArea), "UpdateSpawn")]
    private static class UpdateSpawnPatch
    {
        private static bool Prefix(SpawnArea __instance) => Enabled() || __instance.GetComponentInParent<LandscaperPiece>() == null;
    }
}
