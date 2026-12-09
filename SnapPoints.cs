using HarmonyLib;
using UnityEngine;

namespace Landscaper;

/// <summary>
/// Gives pieces without snap points some, so they snap to each other and to vanilla building
/// pieces the way vanilla pieces do: crates stack and line up, shelves meet edge to edge, ruin walls
/// and slabs join like vanilla walls and floors. The game snaps by markers on a piece (direct children
/// tagged "snappoint"); these go on the corners of the box around the piece's solid shape, and the
/// middle of its top and bottom. A thin piece (a wall, a panel) gets them along its middle rather than
/// on both faces, and a thin flat one (a floor, a slab) only on top, like vanilla walls and floors.
/// <list type="bullet">
/// <item>Landscaper's Hammer pieces, and vanilla Hammer pieces that come without any (rugs, tables,
/// banners, ...), get snap points that work like vanilla ones.</item>
/// <item>Everything else (the Cultivator's and Hoe's pieces, statues, item displays, small vanilla
/// pieces) gets choose-only points: the game's snap point choice (Tab by default) can put one of them
/// at the cursor, and the chosen one then snaps to building pieces' snap points nearby, but they
/// don't snap by themselves and nothing snaps to them, so trees and rocks don't grab each other.</item>
/// </list>
/// Pieces that have snap points keep their own, and Jotun statue parts, which fit together their own
/// way (see StatueSnapping), get none. Objects copied onto the Hammer's Copied tab get them like
/// catalog pieces: they're often building pieces from locations (black marble blocks, ruin walls).
/// Pieces snap however they were turned or tilted, and a chosen snap point stays at the cursor however
/// the piece is sized or tilted (see ScaleController). The game's alternate place key (Shift) places
/// without snapping only when it isn't also Landscaper's sideways modifier (see OffsetController.Adjusting).
/// </summary>
internal static class SnapPoints
{
    private const string Tag = "snappoint";

    /// <summary>Hammer tabs whose pieces get choose-only snap points: statues stand alone, or fit together their own way.</summary>
    private static readonly HashSet<string> ChooseOnlyCategories = new(StringComparer.OrdinalIgnoreCase)
    {
        "Statues"
    };

    /// <summary>Vanilla pieces smaller than this (largest side, in metres) get choose-only points: candles, mugs, ...</summary>
    private const float SmallestVanillaPiece = 0.5f;

    /// <summary>A side this much smaller than the piece's largest, and no thicker than <see cref="ThickestThin"/>, counts as thin.</summary>
    private const float ThinRatio = 0.25f;

    private const float ThickestThin = 1f;

    /// <summary>Reads the Building.SnapPoints setting; applies when the pieces are registered (at startup).</summary>
    public static Func<bool> Enabled { get; set; } = () => true;

    /// <summary>Whether a snap point is choose-only: only used when picked with the game's snap point choice.</summary>
    public static bool IsChooseOnly(Transform point) => point.TryGetComponent<ChooseOnlySnapPoint>(out _);

    /// <summary>Adds snap points to a Landscaper piece, unless it has its own. Bounds are in the piece's own space.</summary>
    public static void Add(GameObject clone, Bounds bounds, DecorativePieceDefinition definition)
    {
        // Jotun statue parts fit together their own way (see StatueSnapping); snap points would compete.
        if (!Enabled() ||
            definition.PrefabName.StartsWith("Morkhalla_StatuePiece", StringComparison.OrdinalIgnoreCase) && definition.ExtraParts.Count == 0)
        {
            return;
        }

        var snapping = definition.Tool == BuildTool.Hammer && definition.DisplayItem is null && !ChooseOnlyCategories.Contains(definition.Category);
        Add(clone, bounds, chooseOnly: !snapping);
    }

    /// <summary>
    /// Adds snap points to a vanilla piece that has none: ones that snap for Hammer pieces, choose-only
    /// for small ones and the Hoe's and Cultivator's. Changes the game's prefab, which only matters to
    /// the player placing: snap points aren't saved or sent.
    /// </summary>
    public static void AddToVanilla(GameObject prefab, Bounds bounds, BuildTool tool)
    {
        if (!Enabled())
        {
            return;
        }

        var size = Vector3.Scale(bounds.size, prefab.transform.localScale);
        Add(prefab, bounds, chooseOnly: tool != BuildTool.Hammer || Mathf.Max(size.x, size.y, size.z) < SmallestVanillaPiece);
    }

    private static void Add(GameObject piece, Bounds bounds, bool chooseOnly)
    {
        var root = piece.transform;
        for (var i = 0; i < root.childCount; i++)
        {
            if (root.GetChild(i).CompareTag(Tag))
            {
                return;
            }
        }

        // The solid shape is what lines up: a wall's posts and trim stick out past the ends of the wall
        // itself. Unless the colliders are much smaller than the model (a token hit box), use them.
        if (ColliderBounds(root) is { } solid && Largest(solid) >= Largest(bounds) * 0.5f)
        {
            bounds = solid;
        }

        var min = bounds.min;
        var max = bounds.max;
        var center = bounds.center;
        var largest = Largest(bounds);
        bool Thin(float side) => side <= ThickestThin && side < largest * ThinRatio;

        // A thin side gets one row of points down its middle instead of one on each face.
        var xs = Thin(bounds.size.x) ? new[] { (center.x, "middle") } : new[] { (min.x, "left"), (max.x, "right") };
        var zs = Thin(bounds.size.z) ? new[] { (center.z, "middle") } : new[] { (min.z, "back"), (max.z, "front") };
        // Choose-only points keep the bottom too: standing a rock or a tree on the cursor is their main use.
        var ys = Thin(bounds.size.y) && !chooseOnly ? new[] { (max.y, "Top") } : new[] { (min.y, "Bottom"), (max.y, "Top") };
        foreach (var (y, height) in ys)
        {
            Point($"{height} middle", new Vector3(center.x, y, center.z));
            foreach (var (z, depth) in zs)
            {
                foreach (var (x, side) in xs)
                {
                    if (depth != "middle" || side != "middle")
                    {
                        Point($"{height} {depth} {side} corner", new Vector3(x, y, z));
                    }
                }
            }
        }

        // The name is what the game shows when choosing a snap point by hand.
        void Point(string name, Vector3 position)
        {
            var point = new GameObject(name) { tag = Tag };
            point.transform.SetParent(root, worldPositionStays: false);
            point.transform.localPosition = position;
            if (chooseOnly)
            {
                point.AddComponent<ChooseOnlySnapPoint>();
            }
        }
    }

    private static float Largest(Bounds bounds) => Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);

    /// <summary>The box around a piece's solid (non-trigger, active) colliders, in its own space, or null if it has none.</summary>
    private static Bounds? ColliderBounds(Transform root)
    {
        Bounds? combined = null;
        foreach (var collider in root.GetComponentsInChildren<Collider>(includeInactive: true))
        {
            if (collider.isTrigger || !collider.enabled || !ActiveWithin(collider.transform, root))
            {
                continue;
            }

            Bounds local;
            switch (collider)
            {
                case BoxCollider box:
                    local = new Bounds(box.center, box.size);
                    break;
                case MeshCollider { sharedMesh: { } mesh }:
                    local = mesh.bounds;
                    break;
                case SphereCollider sphere:
                    local = new Bounds(sphere.center, Vector3.one * (2 * sphere.radius));
                    break;
                case CapsuleCollider capsule:
                    var size = Vector3.one * (2 * capsule.radius);
                    size[capsule.direction] = Mathf.Max(capsule.height, 2 * capsule.radius);
                    local = new Bounds(capsule.center, size);
                    break;
                default:
                    continue;
            }

            var toRoot = root.worldToLocalMatrix * collider.transform.localToWorldMatrix;
            for (var corner = 0; corner < 8; corner++)
            {
                var point = toRoot.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, new Vector3(
                    (corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1)));
                if (combined is { } existing)
                {
                    existing.Encapsulate(point);
                    combined = existing;
                }
                else
                {
                    combined = new Bounds(point, Vector3.zero);
                }
            }
        }

        return combined;
    }

    private static bool ActiveWithin(Transform transform, Transform root)
    {
        for (var current = transform; current != null && current != root; current = current.parent)
        {
            if (!current.gameObject.activeSelf)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// The game gathers the snap points of the pieces near the one being placed to snap it to; leave
    /// out choose-only ones, so nothing snaps to a tree or a rock.
    /// </summary>
    [HarmonyPatch(typeof(Piece), nameof(Piece.GetSnapPoints), typeof(Vector3), typeof(float), typeof(List<Transform>), typeof(List<Piece>))]
    private static class LeaveOutChooseOnlyPatch
    {
        private static void Postfix(List<Transform> points) => points.RemoveAll(IsChooseOnly);
    }
}

/// <summary>Marks a snap point as choose-only (see SnapPoints).</summary>
internal sealed class ChooseOnlySnapPoint : MonoBehaviour
{
}
