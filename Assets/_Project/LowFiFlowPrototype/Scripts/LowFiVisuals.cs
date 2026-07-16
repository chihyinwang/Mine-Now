using System.Collections.Generic;
using UnityEngine;

namespace MineNow.LowFiFlowPrototype
{
    // THROWAWAY PROTOTYPE: deliberately primitive geometry for testing flow.
    internal static class LowFiVisuals
    {
        private static Font _font;

        public static GameObject Quad(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector2 size,
            Color color,
            int sortingOrder)
        {
            var gameObject = MeshObject(name, parent, CreateQuadMesh(name), color, sortingOrder);
            gameObject.transform.localPosition = localPosition;
            gameObject.transform.localScale = new Vector3(size.x, size.y, 1f);
            return gameObject;
        }

        public static GameObject Disc(
            string name,
            Transform parent,
            Vector3 localPosition,
            float radius,
            Color color,
            int sortingOrder)
        {
            var gameObject = MeshObject(name, parent, CreateDiscMesh(name, 28), color, sortingOrder);
            gameObject.transform.localPosition = localPosition;
            gameObject.transform.localScale = new Vector3(radius, radius, 1f);
            return gameObject;
        }

        public static LineRenderer Line(
            string name,
            Transform parent,
            IReadOnlyList<Vector3> points,
            Color color,
            float width,
            int sortingOrder,
            bool loop = false)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            var line = gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = loop;
            line.positionCount = points.Count;
            for (var index = 0; index < points.Count; index++)
            {
                line.SetPosition(index, points[index]);
            }

            line.widthMultiplier = width;
            line.numCornerVertices = 2;
            line.numCapVertices = 2;
            line.material = Material(color);
            line.startColor = color;
            line.endColor = color;
            line.sortingOrder = sortingOrder;
            return line;
        }

        public static TextMesh Label(
            string name,
            Transform parent,
            Vector3 localPosition,
            string text,
            Color color,
            float characterSize = 0.075f,
            TextAnchor anchor = TextAnchor.MiddleCenter,
            int sortingOrder = 80)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = localPosition;
            var label = gameObject.AddComponent<TextMesh>();
            label.font = Font();
            label.fontSize = 42;
            label.characterSize = characterSize;
            label.anchor = anchor;
            label.alignment = anchor == TextAnchor.MiddleLeft || anchor == TextAnchor.UpperLeft
                ? TextAlignment.Left
                : TextAlignment.Center;
            label.text = text;
            label.color = color;
            label.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
            return label;
        }

        public static void Area(
            string name,
            Transform parent,
            Rect bounds,
            string label,
            Color color)
        {
            var holder = new GameObject(name);
            holder.transform.SetParent(parent, false);
            var points = new[]
            {
                new Vector3(bounds.xMin, bounds.yMin, 0f),
                new Vector3(bounds.xMax, bounds.yMin, 0f),
                new Vector3(bounds.xMax, bounds.yMax, 0f),
                new Vector3(bounds.xMin, bounds.yMax, 0f)
            };
            Line("Outline", holder.transform, points, color, 0.035f, -20, true);
            Label(
                "Label",
                holder.transform,
                new Vector3(bounds.xMin + 0.12f, bounds.yMax - 0.18f, 0f),
                label,
                color,
                0.065f,
                TextAnchor.UpperLeft,
                15);
        }

        public static void Route(
            string name,
            Transform parent,
            Vector3 from,
            Vector3 to,
            string label)
        {
            var color = new Color(1f, 0.66f, 0.18f, 0.72f);
            Line(name, parent, new[] { from, to }, color, 0.045f, -5);
            Label(
                name + " Label",
                parent,
                Vector3.Lerp(from, to, 0.5f) + Vector3.up * 0.16f,
                label,
                color,
                0.055f,
                TextAnchor.MiddleCenter,
                5);
        }

        public static void SetColor(GameObject shape, Color color)
        {
            if (shape == null)
            {
                return;
            }

            var renderer = shape.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }
        }

        private static GameObject MeshObject(
            string name,
            Transform parent,
            Mesh mesh,
            Color color,
            int sortingOrder)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.SetParent(parent, false);
            var filter = gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Material(color);
            renderer.sortingOrder = sortingOrder;
            return gameObject;
        }

        private static Mesh CreateQuadMesh(string name)
        {
            var mesh = new Mesh { name = name + " Mesh" };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f, 0f),
                new Vector3(0.5f, -0.5f, 0f),
                new Vector3(0.5f, 0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f)
            };
            mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateDiscMesh(string name, int segments)
        {
            var mesh = new Mesh { name = name + " Mesh" };
            var vertices = new Vector3[segments + 1];
            var triangles = new int[segments * 3];
            vertices[0] = Vector3.zero;
            for (var index = 0; index < segments; index++)
            {
                var angle = Mathf.PI * 2f * index / segments;
                vertices[index + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                triangles[index * 3] = 0;
                triangles[index * 3 + 1] = index + 1;
                triangles[index * 3 + 2] = index == segments - 1 ? 1 : index + 2;
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Material Material(Color color)
        {
            var shader = Shader.Find("Sprites/Default")
                         ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                         ?? Shader.Find("UI/Default");
            return new Material(shader) { color = color };
        }

        private static Font Font()
        {
            if (_font != null)
            {
                return _font;
            }

            // English-only placeholder labels intentionally use Unity's bundled font.
            // OS font family lookup is inconsistent across Unity/macOS versions.
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            return _font;
        }
    }

    internal sealed class LowFiAttentionVisual : MonoBehaviour
    {
        private Mesh _mesh;
        private MeshFilter _filter;
        private MeshRenderer _renderer;
        private float _angle = 45f;
        private Vector2 _direction = Vector2.up;

        public void Initialize(Color color)
        {
            _filter = gameObject.AddComponent<MeshFilter>();
            _renderer = gameObject.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = new Material(
                Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default"))
            {
                color = color
            };
            _renderer.sortingOrder = -10;
            _mesh = new Mesh { name = "Low-Fi Attention Wedge" };
            _filter.sharedMesh = _mesh;
            Rebuild();
        }

        public void SetState(Vector2 direction, bool monitoringReduced)
        {
            if (direction.sqrMagnitude > 0.001f)
            {
                _direction = direction.normalized;
            }
            _angle = monitoringReduced ? 48f : 360f;
            Rebuild();
        }

        private void Rebuild()
        {
            if (_mesh == null)
            {
                return;
            }

            var full = _angle >= 359f;
            var segments = full ? 40 : 12;
            var vertices = new Vector3[segments + 2];
            var triangles = new int[segments * 3];
            vertices[0] = Vector3.zero;
            var directionAngle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            var start = full ? 0f : directionAngle - _angle * 0.5f;
            for (var index = 0; index <= segments; index++)
            {
                var t = index / (float)segments;
                var radians = (start + _angle * t) * Mathf.Deg2Rad;
                vertices[index + 1] = new Vector3(
                    Mathf.Cos(radians) * 0.95f,
                    Mathf.Sin(radians) * 0.58f,
                    0f);
            }

            for (var index = 0; index < segments; index++)
            {
                triangles[index * 3] = 0;
                triangles[index * 3 + 1] = index + 2;
                triangles[index * 3 + 2] = index + 1;
            }

            _mesh.Clear();
            _mesh.vertices = vertices;
            _mesh.triangles = triangles;
            _mesh.RecalculateBounds();
        }
    }

    internal sealed class LowFiPerson : MonoBehaviour
    {
        private Transform _facePointer;
        private LowFiAttentionVisual _attention;
        private GameObject _accessiblePhone;
        private GameObject _securedPhone;
        private GameObject _carriedPhone;
        private LineRenderer _selection;
        private TextMesh _stateLabel;
        private Vector2 _targetFacing = Vector2.up;
        private Vector2 _currentFacing = Vector2.up;
        private bool _monitoringReduced;
        private bool _phoneAccessible;

        public bool PhoneAccessible => _phoneAccessible;
        public bool MonitoringReduced => _monitoringReduced;

        public void Initialize(string shortLabel, Color color, bool showAttention)
        {
            LowFiVisuals.Quad(
                "Body",
                transform,
                new Vector3(0f, 0.42f, 0f),
                new Vector2(0.58f, 0.82f),
                color,
                10);
            LowFiVisuals.Disc(
                "Head",
                transform,
                new Vector3(0f, 1.05f, 0f),
                0.27f,
                Color.Lerp(color, Color.white, 0.35f),
                12);
            _facePointer = LowFiVisuals.Quad(
                "Face Direction",
                transform,
                new Vector3(0f, 1.05f, 0f),
                new Vector2(0.44f, 0.095f),
                new Color(0.05f, 0.07f, 0.08f, 1f),
                14).transform;
            _facePointer.localPosition += Vector3.right * 0.12f;

            LowFiVisuals.Label(
                "Role Label",
                transform,
                new Vector3(0f, 1.55f, 0f),
                shortLabel,
                Color.white,
                0.068f);
            _stateLabel = LowFiVisuals.Label(
                "State Label",
                transform,
                new Vector3(0f, -0.32f, 0f),
                string.Empty,
                new Color(0.82f, 0.88f, 0.9f, 1f),
                0.045f);

            var attentionObject = new GameObject("Attention Direction");
            attentionObject.transform.SetParent(transform, false);
            attentionObject.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            _attention = attentionObject.AddComponent<LowFiAttentionVisual>();
            _attention.Initialize(new Color(1f, 0.82f, 0.12f, showAttention ? 0.23f : 0f));

            var selectionPoints = new List<Vector3>();
            const int selectionSegments = 32;
            for (var index = 0; index < selectionSegments; index++)
            {
                var angle = Mathf.PI * 2f * index / selectionSegments;
                selectionPoints.Add(new Vector3(
                    Mathf.Cos(angle) * 0.52f,
                    Mathf.Sin(angle) * 0.25f + 0.04f,
                    0f));
            }
            _selection = LowFiVisuals.Line(
                "Selection Ring",
                transform,
                selectionPoints,
                new Color(0.2f, 0.92f, 1f, 1f),
                0.055f,
                25,
                true);
            _selection.enabled = false;

            _accessiblePhone = LowFiVisuals.Quad(
                "Accessible Phone",
                transform,
                new Vector3(0.39f, 0.42f, 0f),
                new Vector2(0.17f, 0.34f),
                new Color(1f, 0.15f, 0.62f, 1f),
                18);
            _securedPhone = LowFiVisuals.Quad(
                "Secured Phone",
                transform,
                new Vector3(0.12f, 0.38f, 0f),
                new Vector2(0.12f, 0.2f),
                new Color(0.45f, 0.22f, 0.39f, 1f),
                11);
            _carriedPhone = LowFiVisuals.Quad(
                "Stolen Phone",
                transform,
                new Vector3(-0.36f, 0.5f, 0f),
                new Vector2(0.17f, 0.34f),
                new Color(1f, 0.15f, 0.62f, 1f),
                18);
            _carriedPhone.SetActive(false);
            SetRiskState(false, false, Vector2.up);
        }

        public void SetRiskState(bool phoneAccessible, bool monitoringReduced, Vector2 facing)
        {
            _phoneAccessible = phoneAccessible;
            _monitoringReduced = monitoringReduced;
            _targetFacing = facing.sqrMagnitude > 0.001f ? facing.normalized : Vector2.up;
            _accessiblePhone.SetActive(phoneAccessible);
            _securedPhone.SetActive(!phoneAccessible);
            _attention.SetState(_targetFacing, monitoringReduced);
            UpdateStateLabel();
        }

        public void SetSelected(bool selected)
        {
            _selection.enabled = selected;
        }

        public void SetPhoneStolen(bool stolen)
        {
            _accessiblePhone.SetActive(!stolen && _phoneAccessible);
            _securedPhone.SetActive(!stolen && !_phoneAccessible);
        }

        public void SetCarryingPhone(bool carrying)
        {
            _carriedPhone.SetActive(carrying);
        }

        public void SetStateLabelVisible(bool visible)
        {
            _stateLabel.gameObject.SetActive(visible);
        }

        private void Update()
        {
            _currentFacing = Vector2.Lerp(_currentFacing, _targetFacing, Time.deltaTime * 8f);
            if (_currentFacing.sqrMagnitude <= 0.001f)
            {
                return;
            }

            var angle = Mathf.Atan2(_currentFacing.y, _currentFacing.x) * Mathf.Rad2Deg;
            _facePointer.localRotation = Quaternion.Euler(0f, 0f, angle);
            _facePointer.localPosition = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * 0.12f,
                1.05f + Mathf.Sin(angle * Mathf.Deg2Rad) * 0.12f,
                0f);
        }

        private void UpdateStateLabel()
        {
            if (_stateLabel == null)
            {
                return;
            }
            _stateLabel.text = _phoneAccessible
                ? (_monitoringReduced ? "PHONE ACCESSIBLE  |  LOOKING AWAY" : "PHONE ACCESSIBLE  |  ALERT")
                : (_monitoringReduced ? "PHONE SECURE  |  LOOKING AWAY" : "PHONE SECURE  |  ALERT");
        }
    }
}
