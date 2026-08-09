using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MineNow.Prototype
{
    public enum PrototypeRouteRole
    {
        Ambient,
        Target,
        Decoy,
        Queue,
        Thief,
        Rider,
        Special
    }

    public readonly struct PrototypeRoutePoint
    {
        public string Name { get; }
        public Vector3 Position { get; }
        public float StopSeconds { get; }
        public Vector2 IdleFacing { get; }
        public string Note { get; }

        public PrototypeRoutePoint(
            string name,
            Vector3 position,
            float stopSeconds = 0f,
            Vector2 idleFacing = default,
            string note = "")
        {
            Name = name ?? string.Empty;
            Position = position;
            StopSeconds = Mathf.Max(0f, stopSeconds);
            IdleFacing = idleFacing;
            Note = note ?? string.Empty;
        }
    }

    public sealed class PrototypeNamedRoute
    {
        private readonly PrototypeRoutePoint[] _points;

        public string Name { get; }
        public string ActorId { get; }
        public PrototypeRouteRole Role { get; }
        public float SpawnTime { get; }
        public float Speed { get; }
        public string PhoneState { get; }
        public string SpecialRules { get; }
        public IReadOnlyList<PrototypeRoutePoint> Points => _points;

        public PrototypeNamedRoute(
            string name,
            string actorId,
            PrototypeRouteRole role,
            float spawnTime,
            float speed,
            string phoneState,
            string specialRules,
            params PrototypeRoutePoint[] points)
        {
            Name = name ?? string.Empty;
            ActorId = actorId ?? string.Empty;
            Role = role;
            SpawnTime = spawnTime;
            Speed = Mathf.Max(0f, speed);
            PhoneState = phoneState ?? string.Empty;
            SpecialRules = specialRules ?? string.Empty;
            _points = points == null
                ? Array.Empty<PrototypeRoutePoint>()
                : (PrototypeRoutePoint[])points.Clone();
        }

        public Vector3[] Positions()
        {
            var positions = new Vector3[_points.Length];
            for (var index = 0; index < _points.Length; index++)
            {
                positions[index] = _points[index].Position;
            }
            return positions;
        }
    }

    public readonly struct PrototypeRouteZone
    {
        public string Name { get; }
        public Rect Bounds { get; }

        public PrototypeRouteZone(string name, Rect bounds)
        {
            Name = name ?? string.Empty;
            Bounds = bounds;
        }
    }

    /// <summary>
    /// Readable, scene-owned route data used by the Route Map window and by
    /// regression gates. It describes authored story routes without deciding
    /// runtime collision responses or theft outcomes.
    /// </summary>
    public sealed class PrototypeSceneRouteMap
    {
        private readonly PrototypeNamedRoute[] _routes;
        private readonly PrototypeRouteZone[] _noGoZones;

        public string SceneId { get; }
        public string DisplayName { get; }
        public string RoutePolicy { get; }
        public IReadOnlyList<PrototypeNamedRoute> Routes => _routes;
        public IReadOnlyList<PrototypeRouteZone> NoGoZones => _noGoZones;

        public PrototypeSceneRouteMap(
            string sceneId,
            string displayName,
            string routePolicy,
            PrototypeNamedRoute[] routes,
            PrototypeRouteZone[] noGoZones = null)
        {
            SceneId = sceneId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            RoutePolicy = routePolicy ?? string.Empty;
            _routes = routes == null
                ? Array.Empty<PrototypeNamedRoute>()
                : (PrototypeNamedRoute[])routes.Clone();
            _noGoZones = noGoZones == null
                ? Array.Empty<PrototypeRouteZone>()
                : (PrototypeRouteZone[])noGoZones.Clone();
        }

        public bool Validate(out string failure)
        {
            var routeNames = new HashSet<string>(StringComparer.Ordinal);
            for (var routeIndex = 0; routeIndex < _routes.Length; routeIndex++)
            {
                var route = _routes[routeIndex];
                if (route == null || string.IsNullOrWhiteSpace(route.Name) ||
                    !routeNames.Add(route.Name))
                {
                    failure = $"{DisplayName} has a missing or duplicate route name.";
                    return false;
                }
                if (route.Points.Count < 2)
                {
                    failure = $"{DisplayName}/{route.Name} needs at least two points.";
                    return false;
                }

                var pointNames = new HashSet<string>(StringComparer.Ordinal);
                for (var pointIndex = 0;
                     pointIndex < route.Points.Count;
                     pointIndex++)
                {
                    var point = route.Points[pointIndex];
                    if (string.IsNullOrWhiteSpace(point.Name) ||
                        !pointNames.Add(point.Name))
                    {
                        failure =
                            $"{DisplayName}/{route.Name} has a missing or duplicate point name.";
                        return false;
                    }
                    if (pointIndex == 0)
                    {
                        continue;
                    }

                    var previous = route.Points[pointIndex - 1].Position;
                    var diagonal = Mathf.Abs(previous.x - point.Position.x) > 0.03f &&
                                   Mathf.Abs(previous.y - point.Position.y) > 0.03f;
                    if (diagonal)
                    {
                        failure =
                            $"{DisplayName}/{route.Name} has a diagonal segment " +
                            $"{route.Points[pointIndex - 1].Name} -> {point.Name}.";
                        return false;
                    }
                }
            }

            failure = string.Empty;
            return true;
        }

        public PrototypeNamedRoute Route(string name)
        {
            for (var index = 0; index < _routes.Length; index++)
            {
                if (string.Equals(
                        _routes[index].Name,
                        name,
                        StringComparison.Ordinal))
                {
                    return _routes[index];
                }
            }

            throw new KeyNotFoundException(
                $"Route '{name}' is not registered in {DisplayName}.");
        }

        public string RouteCard(PrototypeNamedRoute route)
        {
            if (route == null)
            {
                return string.Empty;
            }

            var text = new StringBuilder();
            text.AppendLine($"Scene：{DisplayName}");
            text.AppendLine($"NPC sprite：{route.ActorId}");
            text.AppendLine($"角色：{route.Role}");
            text.AppendLine($"出現：{route.SpawnTime:0.##} 秒");
            text.Append("路線：");
            for (var index = 0; index < route.Points.Count; index++)
            {
                if (index > 0)
                {
                    text.Append(" → ");
                }
                text.Append(route.Points[index].Name);
            }
            text.AppendLine();
            text.AppendLine($"速度：{route.Speed:0.##}");
            text.AppendLine($"手機狀態：{route.PhoneState}");
            text.AppendLine($"特殊規則：{route.SpecialRules}");
            return text.ToString().TrimEnd();
        }
    }
}
