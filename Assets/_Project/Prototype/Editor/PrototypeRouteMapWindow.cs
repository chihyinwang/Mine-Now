using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    /// <summary>
    /// Read-only scene-space view of the exact named routes currently used by
    /// Scenes 1-4. Route edits remain code-reviewed so a dragged point cannot
    /// silently change a timeline recording; the window supplies precise names
    /// and a copyable Route Card for deliberate changes.
    /// </summary>
    public sealed class PrototypeRouteMapWindow : EditorWindow
    {
        private static readonly Color[] RouteColors =
        {
            new(0.18f, 0.82f, 1f, 1f),
            new(1f, 0.56f, 0.18f, 1f),
            new(0.44f, 1f, 0.42f, 1f),
            new(0.95f, 0.35f, 0.75f, 1f),
            new(0.95f, 0.9f, 0.25f, 1f)
        };

        private PrototypeSceneRouteMap[] _maps =
            Array.Empty<PrototypeSceneRouteMap>();
        private int _sceneIndex;
        private int _routeIndex;
        private Vector2 _scroll;
        private bool _showAllRoutes;

        [MenuItem("Tools/Mine Now/Open Route Map")]
        public static void Open()
        {
            var window = GetWindow<PrototypeRouteMapWindow>("Mine Now Route Map");
            window.minSize = new Vector2(520f, 500f);
            window.Show();
        }

        private void OnEnable()
        {
            RefreshMaps();
            SceneView.duringSceneGui += DrawSceneRoutes;
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= DrawSceneRoutes;
        }

        private void OnGUI()
        {
            if (_maps.Length == 0)
            {
                EditorGUILayout.HelpBox(
                    "No Route Maps are registered.",
                    MessageType.Warning);
                if (GUILayout.Button("Refresh"))
                {
                    RefreshMaps();
                }
                return;
            }

            var sceneNames = _maps.Select(map => map.DisplayName).ToArray();
            var nextScene = EditorGUILayout.Popup(
                "Scene",
                _sceneIndex,
                sceneNames);
            if (nextScene != _sceneIndex)
            {
                _sceneIndex = nextScene;
                _routeIndex = 0;
                SceneView.RepaintAll();
            }

            var map = _maps[_sceneIndex];
            EditorGUILayout.HelpBox(map.RoutePolicy, MessageType.Info);
            _showAllRoutes = EditorGUILayout.Toggle(
                "Show all routes",
                _showAllRoutes);

            var routeNames = map.Routes.Select(route => route.Name).ToArray();
            _routeIndex = Mathf.Clamp(_routeIndex, 0, routeNames.Length - 1);
            var nextRoute = EditorGUILayout.Popup(
                "Named route",
                _routeIndex,
                routeNames);
            if (nextRoute != _routeIndex)
            {
                _routeIndex = nextRoute;
                SceneView.RepaintAll();
            }

            var route = map.Routes[_routeIndex];
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Copy Route Card"))
                {
                    GUIUtility.systemCopyBuffer = map.RouteCard(route);
                    ShowNotification(new GUIContent("Route Card copied"));
                }
                if (GUILayout.Button("Frame in Scene View"))
                {
                    FrameRoute(route);
                }
                if (GUILayout.Button("Validate all maps"))
                {
                    PrototypeRouteMapGateMenu.Validate();
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Route Card", EditorStyles.boldLabel);
            EditorGUILayout.SelectableLabel(
                map.RouteCard(route),
                EditorStyles.textArea,
                GUILayout.Height(132f));

            EditorGUILayout.LabelField("Named points", EditorStyles.boldLabel);
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            for (var index = 0; index < route.Points.Count; index++)
            {
                var point = route.Points[index];
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(
                        $"{index + 1}. {point.Name}",
                        EditorStyles.boldLabel);
                    using (new EditorGUI.DisabledScope(true))
                    {
                        EditorGUILayout.Vector3Field(
                            "World position",
                            point.Position);
                    }
                    if (point.StopSeconds > 0f)
                    {
                        EditorGUILayout.FloatField("Stop seconds", point.StopSeconds);
                    }
                    if (point.IdleFacing.sqrMagnitude > 0.001f)
                    {
                        EditorGUILayout.Vector2Field("Idle facing", point.IdleFacing);
                    }
                    if (!string.IsNullOrWhiteSpace(point.Note))
                    {
                        EditorGUILayout.LabelField("Note", point.Note);
                    }
                }
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.HelpBox(
                "This view is intentionally read-only: changing a named point " +
                "goes through code review and parity gates, so existing timeline " +
                "recordings cannot be altered by an accidental Scene-view drag.",
                MessageType.None);
        }

        private void RefreshMaps()
        {
            _maps = PrototypeRouteMapCatalog.All().ToArray();
            _sceneIndex = Mathf.Clamp(_sceneIndex, 0, Mathf.Max(0, _maps.Length - 1));
            _routeIndex = 0;
            Repaint();
            SceneView.RepaintAll();
        }

        private void DrawSceneRoutes(SceneView sceneView)
        {
            if (_maps.Length == 0 || _maps[_sceneIndex].Routes.Count == 0)
            {
                return;
            }

            var map = _maps[_sceneIndex];
            DrawNoGoZones(map);
            if (_showAllRoutes)
            {
                for (var index = 0; index < map.Routes.Count; index++)
                {
                    DrawRoute(map.Routes[index], RouteColors[index % RouteColors.Length]);
                }
            }
            else
            {
                DrawRoute(map.Routes[_routeIndex], RouteColors[0]);
            }
        }

        private static void DrawRoute(PrototypeNamedRoute route, Color color)
        {
            if (route.Points.Count < 2)
            {
                return;
            }

            Handles.color = color;
            var positions = route.Positions();
            Handles.DrawAAPolyLine(5f, positions);
            for (var index = 0; index < route.Points.Count; index++)
            {
                var point = route.Points[index];
                var size = HandleUtility.GetHandleSize(point.Position) * 0.075f;
                Handles.SphereHandleCap(
                    0,
                    point.Position,
                    Quaternion.identity,
                    size,
                    EventType.Repaint);
                Handles.Label(
                    point.Position + Vector3.up * size,
                    $"{index + 1}  {point.Name}");
            }
        }

        private static void DrawNoGoZones(PrototypeSceneRouteMap map)
        {
            Handles.color = new Color(1f, 0.18f, 0.12f, 0.18f);
            foreach (var zone in map.NoGoZones)
            {
                var centre = new Vector3(zone.Bounds.center.x, zone.Bounds.center.y, 0f);
                var size = new Vector3(zone.Bounds.width, zone.Bounds.height, 0f);
                Handles.DrawSolidRectangleWithOutline(
                    new[]
                    {
                        centre + new Vector3(-size.x * 0.5f, -size.y * 0.5f),
                        centre + new Vector3(-size.x * 0.5f, size.y * 0.5f),
                        centre + new Vector3(size.x * 0.5f, size.y * 0.5f),
                        centre + new Vector3(size.x * 0.5f, -size.y * 0.5f)
                    },
                    new Color(1f, 0.18f, 0.12f, 0.12f),
                    new Color(1f, 0.18f, 0.12f, 0.8f));
                Handles.Label(centre, $"NO-GO  {zone.Name}");
            }
        }

        private static void FrameRoute(PrototypeNamedRoute route)
        {
            if (SceneView.lastActiveSceneView == null || route.Points.Count == 0)
            {
                return;
            }

            var bounds = new Bounds(route.Points[0].Position, Vector3.one);
            for (var index = 1; index < route.Points.Count; index++)
            {
                bounds.Encapsulate(route.Points[index].Position);
            }
            SceneView.lastActiveSceneView.Frame(bounds, false);
        }
    }
}
