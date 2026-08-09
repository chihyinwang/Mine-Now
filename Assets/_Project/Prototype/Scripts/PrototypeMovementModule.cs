using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// The axis currently owned by an axis-locked movement request. This is
    /// state supplied by a scene route policy; the shared movement Module only
    /// executes it.
    /// </summary>
    public enum PrototypeMovementAxis
    {
        Horizontal,
        Vertical
    }

    /// <summary>
    /// Shared movement primitives for all playable prototype scenes.
    /// Controllers still decide which waypoint comes next; this Module owns
    /// how a legal step is executed and how actor footprints are compared.
    /// </summary>
    public static class PrototypeMovementModule
    {
        private const float DefaultEpsilon = 0.001f;

        public static Vector3 StepRouteSegment(
            Vector3 current,
            Vector3 destination,
            float maxDistance) =>
            Vector3.MoveTowards(
                current,
                destination,
                Mathf.Max(0f, maxDistance));

        public static Vector3 StepHorizontalFirst(
            Vector3 current,
            Vector3 destination,
            float maxDistance,
            float epsilon = DefaultEpsilon)
        {
            var delta = destination - current;
            if (Mathf.Abs(delta.x) > epsilon)
            {
                current.x = Mathf.MoveTowards(
                    current.x,
                    destination.x,
                    Mathf.Max(0f, maxDistance));
                return current;
            }

            if (Mathf.Abs(delta.y) > epsilon)
            {
                current.y = Mathf.MoveTowards(
                    current.y,
                    destination.y,
                    Mathf.Max(0f, maxDistance));
            }
            return current;
        }

        public static Vector3 StepShortestAxisFirst(
            Vector3 current,
            Vector3 destination,
            float maxDistance,
            float epsilon = 0.0001f)
        {
            var xDistance = Mathf.Abs(destination.x - current.x);
            var yDistance = Mathf.Abs(destination.y - current.y);
            if (xDistance > epsilon &&
                (yDistance <= epsilon || xDistance <= yDistance))
            {
                current.x = Mathf.MoveTowards(
                    current.x,
                    destination.x,
                    Mathf.Max(0f, maxDistance));
            }
            else if (yDistance > epsilon)
            {
                current.y = Mathf.MoveTowards(
                    current.y,
                    destination.y,
                    Mathf.Max(0f, maxDistance));
            }
            else
            {
                current = destination;
            }

            current.z = destination.z;
            return current;
        }

        public static Vector3 StepLockedAxis(
            Vector3 current,
            Vector3 destination,
            float maxDistance,
            float turnTolerance,
            ref PrototypeMovementAxis axis,
            out Vector3 movementDirection)
        {
            var delta = destination - current;
            if (Mathf.Abs(delta.x) <= turnTolerance &&
                Mathf.Abs(delta.y) <= turnTolerance)
            {
                movementDirection = Vector3.zero;
                return destination;
            }

            if (axis == PrototypeMovementAxis.Horizontal &&
                Mathf.Abs(delta.x) <= turnTolerance)
            {
                axis = PrototypeMovementAxis.Vertical;
            }
            else if (axis == PrototypeMovementAxis.Vertical &&
                     Mathf.Abs(delta.y) <= turnTolerance)
            {
                axis = PrototypeMovementAxis.Horizontal;
            }

            movementDirection = axis == PrototypeMovementAxis.Horizontal
                ? new Vector3(delta.x, 0f, 0f)
                : new Vector3(0f, delta.y, 0f);
            if (movementDirection.sqrMagnitude <= 0.0001f)
            {
                axis = axis == PrototypeMovementAxis.Horizontal
                    ? PrototypeMovementAxis.Vertical
                    : PrototypeMovementAxis.Horizontal;
                movementDirection = axis == PrototypeMovementAxis.Horizontal
                    ? new Vector3(delta.x, 0f, 0f)
                    : new Vector3(0f, delta.y, 0f);
            }

            return StepRouteSegment(
                current,
                current + movementDirection,
                maxDistance);
        }

        public static bool FootAreasOverlap(
            Vector3 first,
            Vector3 second,
            Vector2 footprint) =>
            Mathf.Abs(first.x - second.x) < Mathf.Max(0f, footprint.x) &&
            Mathf.Abs(first.y - second.y) < Mathf.Max(0f, footprint.y);

        public static bool PersonalSpaceOverlaps(
            Vector3 first,
            Vector3 second,
            float minimumDistance) =>
            Vector2.Distance(first, second) < Mathf.Max(0f, minimumDistance);

        public static bool CanLeaveExistingFootOverlap(
            Vector3 current,
            Vector3 proposed,
            Vector3 other,
            Vector2 footprint,
            float improvementEpsilon = DefaultEpsilon)
        {
            if (!FootAreasOverlap(proposed, other, footprint))
            {
                return true;
            }
            if (!FootAreasOverlap(current, other, footprint))
            {
                return false;
            }

            var currentDistance = Vector2.Distance(current, other);
            var proposedDistance = Vector2.Distance(proposed, other);
            return proposedDistance > currentDistance + improvementEpsilon;
        }

        public static bool CanLeaveExistingPersonalSpaceOverlap(
            Vector3 current,
            Vector3 proposed,
            Vector3 other,
            float minimumDistance,
            float improvementEpsilon = DefaultEpsilon)
        {
            if (!PersonalSpaceOverlaps(proposed, other, minimumDistance))
            {
                return true;
            }
            if (!PersonalSpaceOverlaps(current, other, minimumDistance))
            {
                return false;
            }

            var currentDistance = Vector2.Distance(current, other);
            var proposedDistance = Vector2.Distance(proposed, other);
            return proposedDistance > currentDistance + improvementEpsilon;
        }

        public static bool ValidateLegacyParity(out string failure)
        {
            const float tolerance = 0.00001f;
            var current = new Vector3(-1.2f, 2.4f, 0f);
            var destination = new Vector3(3.6f, -0.7f, 0f);
            var routeStep = StepRouteSegment(current, destination, 0.19f);
            var legacyRouteStep = Vector3.MoveTowards(
                current,
                destination,
                0.19f);
            if (Vector3.Distance(routeStep, legacyRouteStep) > tolerance)
            {
                failure = "Route-segment stepping no longer matches MoveTowards.";
                return false;
            }

            var horizontalStep = StepHorizontalFirst(
                current,
                destination,
                0.19f);
            var expectedHorizontal = current;
            expectedHorizontal.x = Mathf.MoveTowards(
                current.x,
                destination.x,
                0.19f);
            if (Vector3.Distance(horizontalStep, expectedHorizontal) > tolerance)
            {
                failure = "Horizontal-first stepping changed Scene 4 semantics.";
                return false;
            }

            var shortestStep = StepShortestAxisFirst(
                current,
                destination,
                0.19f);
            var expectedShortest = current;
            expectedShortest.y = Mathf.MoveTowards(
                current.y,
                destination.y,
                0.19f);
            if (Vector3.Distance(shortestStep, expectedShortest) > tolerance)
            {
                failure = "Shortest-axis stepping changed Scene 3 semantics.";
                return false;
            }

            var axis = PrototypeMovementAxis.Horizontal;
            var lockedStep = StepLockedAxis(
                current,
                destination,
                0.19f,
                0.035f,
                ref axis,
                out var direction);
            if (axis != PrototypeMovementAxis.Horizontal ||
                Vector3.Distance(lockedStep, expectedHorizontal) > tolerance ||
                direction.x <= 0f || Mathf.Abs(direction.y) > tolerance)
            {
                failure = "Axis-locked stepping changed Scene 2 semantics.";
                return false;
            }

            var footprint = new Vector2(1.05f, 0.5f);
            var other = new Vector3(0.5f, 0f, 0f);
            if (CanLeaveExistingFootOverlap(
                    Vector3.zero,
                    Vector3.zero,
                    other,
                    footprint) ||
                !CanLeaveExistingFootOverlap(
                    Vector3.zero,
                    new Vector3(-0.1f, 0f, 0f),
                    other,
                    footprint) ||
                CanLeaveExistingFootOverlap(
                    new Vector3(-2f, 0f, 0f),
                    Vector3.zero,
                    other,
                    footprint))
            {
                failure =
                    "Shared footprint rules no longer block new stacking or " +
                    "allow an existing overlap to separate.";
                return false;
            }

            failure = string.Empty;
            return true;
        }
    }
}
