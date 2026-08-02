using System;
using UnityEngine;

namespace MineNow.Navigation
{
    public readonly struct NoGoZone
    {
        public string Name { get; }
        public Rect Bounds { get; }

        public NoGoZone(string name, Rect bounds)
        {
            Name = name ?? string.Empty;
            Bounds = bounds;
        }
    }

    public readonly struct NoGoHit
    {
        public NoGoZone Zone { get; }
        public Rect OccupiedBounds { get; }

        internal NoGoHit(NoGoZone zone, Rect occupiedBounds)
        {
            Zone = zone;
            OccupiedBounds = occupiedBounds;
        }
    }

    /// <summary>
    /// Owns axis-aligned no-go spatial rules shared by prototype maps.
    /// Actor footprint and clearance are supplied per query, so authored zone
    /// bounds remain independent of any one character type.
    /// </summary>
    public sealed class NoGoMap
    {
        public static NoGoMap Empty { get; } = new();

        private readonly NoGoZone[] _zones;

        public NoGoMap(params NoGoZone[] zones)
        {
            _zones = zones == null || zones.Length == 0
                ? Array.Empty<NoGoZone>()
                : (NoGoZone[])zones.Clone();
        }

        public bool TryFindZone(
            Vector2 position,
            Vector2 actorFootprint,
            float clearance,
            out NoGoHit hit)
        {
            for (var index = 0; index < _zones.Length; index++)
            {
                var zone = _zones[index];
                var occupiedBounds = Expand(
                    zone.Bounds,
                    actorFootprint,
                    clearance);
                if (!occupiedBounds.Contains(position))
                {
                    continue;
                }

                hit = new NoGoHit(zone, occupiedBounds);
                return true;
            }

            hit = default;
            return false;
        }

        public bool IsSegmentClear(
            Vector2 start,
            Vector2 end,
            Vector2 actorFootprint,
            float clearance)
        {
            for (var index = 0; index < _zones.Length; index++)
            {
                var occupiedBounds = Expand(
                    _zones[index].Bounds,
                    actorFootprint,
                    clearance);
                if (SegmentIntersects(start, end, occupiedBounds))
                {
                    return false;
                }
            }

            return true;
        }

        public Vector2 ClosestExit(
            Vector2 position,
            NoGoHit hit,
            float exitPadding = 0.02f)
        {
            var bounds = hit.OccupiedBounds;
            var padding = Mathf.Max(0f, exitPadding);
            var leftDistance = Mathf.Abs(position.x - bounds.xMin);
            var rightDistance = Mathf.Abs(bounds.xMax - position.x);
            var bottomDistance = Mathf.Abs(position.y - bounds.yMin);
            var topDistance = Mathf.Abs(bounds.yMax - position.y);
            var minimum = Mathf.Min(
                Mathf.Min(leftDistance, rightDistance),
                Mathf.Min(bottomDistance, topDistance));

            if (minimum == leftDistance)
            {
                return new Vector2(bounds.xMin - padding, position.y);
            }
            if (minimum == rightDistance)
            {
                return new Vector2(bounds.xMax + padding, position.y);
            }
            if (minimum == bottomDistance)
            {
                return new Vector2(position.x, bounds.yMin - padding);
            }
            return new Vector2(position.x, bounds.yMax + padding);
        }

        private static Rect Expand(
            Rect bounds,
            Vector2 actorFootprint,
            float clearance)
        {
            var horizontal = Mathf.Max(0f, actorFootprint.x) * 0.5f +
                             Mathf.Max(0f, clearance);
            var vertical = Mathf.Max(0f, actorFootprint.y) * 0.5f +
                           Mathf.Max(0f, clearance);
            return Rect.MinMaxRect(
                bounds.xMin - horizontal,
                bounds.yMin - vertical,
                bounds.xMax + horizontal,
                bounds.yMax + vertical);
        }

        private static bool SegmentIntersects(
            Vector2 start,
            Vector2 end,
            Rect bounds)
        {
            var delta = end - start;
            var entering = 0f;
            var leaving = 1f;
            return Clip(-delta.x, start.x - bounds.xMin, ref entering, ref leaving) &&
                   Clip(delta.x, bounds.xMax - start.x, ref entering, ref leaving) &&
                   Clip(-delta.y, start.y - bounds.yMin, ref entering, ref leaving) &&
                   Clip(delta.y, bounds.yMax - start.y, ref entering, ref leaving);
        }

        private static bool Clip(
            float direction,
            float distance,
            ref float entering,
            ref float leaving)
        {
            if (Mathf.Abs(direction) <= 0.000001f)
            {
                return distance >= 0f;
            }

            var ratio = distance / direction;
            if (direction < 0f)
            {
                if (ratio > leaving)
                {
                    return false;
                }
                entering = Mathf.Max(entering, ratio);
            }
            else
            {
                if (ratio < entering)
                {
                    return false;
                }
                leaving = Mathf.Min(leaving, ratio);
            }

            return true;
        }
    }
}
