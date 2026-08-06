using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    [DefaultExecutionOrder(-1000)]
    public sealed class AwarenessIndicator : MonoBehaviour
    {
        private const float NarrowAngle = 45f;
        private const float AlertAngle = 360f;
        private const float TransitionDuration = 2.4f;
        private static readonly Color AlertFillColor =
            new(1f, 0.8f, 0.08f, 0.32f);
        private static readonly Color AlertOutlineColor =
            new(1f, 0.9f, 0.25f, 0.9f);
        private static readonly Color DangerFillColor =
            new(1f, 0.06f, 0.08f, 0.42f);
        private static readonly Color DangerOutlineColor =
            new(1f, 0.16f, 0.12f, 1f);

        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();
        private readonly List<Vector3> _outlinePoints = new();

        private Mesh _mesh;
        private MeshRenderer _meshRenderer;
        private LineRenderer _outline;
        private Material _fillMaterial;
        private Material _outlineMaterial;
        private float _currentAngle = NarrowAngle;
        private float _targetAngle = NarrowAngle;
        private Vector2 _direction = Vector2.right;
        private float _radiusX = 1.05f;
        private float _radiusY = 0.5f;
        private bool _isVisible;

        public bool IsFullyAlert => _currentAngle >= 359.5f;
        public bool IsFullyNarrowed => _currentAngle <= 45.5f;
        public float AlertProgress => Mathf.InverseLerp(NarrowAngle, AlertAngle, _currentAngle);
        public AttentionPhase Phase => AttentionTransitionPolicy.ResolvePhase(
            _targetAngle <= NarrowAngle,
            IsFullyNarrowed,
            IsFullyAlert);
        public AttentionSnapshot Snapshot =>
            new(Phase, _currentAngle, _direction);

        public void Initialize(float radiusX, float radiusY)
        {
            _radiusX = Mathf.Max(0.01f, radiusX);
            _radiusY = Mathf.Max(0.01f, radiusY);

            var filter = gameObject.AddComponent<MeshFilter>();
            _meshRenderer = gameObject.AddComponent<MeshRenderer>();
            _mesh = new Mesh { name = "Prototype Awareness Mesh" };
            _mesh.MarkDynamic();
            filter.sharedMesh = _mesh;

            var shader = FindUnlitShader();
            _fillMaterial = new Material(shader)
            {
                name = "Prototype Awareness Fill",
                color = AlertFillColor
            };
            _meshRenderer.sharedMaterial = _fillMaterial;
            _meshRenderer.sortingOrder = 10;

            _outline = gameObject.AddComponent<LineRenderer>();
            _outline.useWorldSpace = false;
            _outline.loop = false;
            _outline.widthMultiplier = 0.045f;
            _outline.numCornerVertices = 2;
            _outline.numCapVertices = 2;
            _outlineMaterial = new Material(shader)
            {
                name = "Prototype Awareness Outline",
                color = AlertOutlineColor
            };
            _outline.sharedMaterial = _outlineMaterial;
            _outline.startColor = _outlineMaterial.color;
            _outline.endColor = _outlineMaterial.color;
            _outline.sortingOrder = 11;

            SetVisible(false);
            RebuildGeometry();
        }

        public void SetVisible(bool isVisible)
        {
            _isVisible = isVisible;
            if (_meshRenderer != null)
            {
                _meshRenderer.enabled = isVisible;
            }

            if (_outline != null)
            {
                _outline.enabled = isVisible;
            }
        }

        public void SetSortingOrder(
            int fillSortingOrder,
            int outlineSortingOrder)
        {
            if (_meshRenderer != null)
            {
                _meshRenderer.sortingOrder = fillSortingOrder;
            }

            if (_outline != null)
            {
                _outline.sortingOrder = outlineSortingOrder;
            }
        }

        public void SetState(bool attentionNarrowed, Vector2 direction, bool immediate)
        {
            _targetAngle = attentionNarrowed ? NarrowAngle : AlertAngle;
            if (direction.sqrMagnitude > 0.001f)
            {
                _direction = direction.normalized;
            }

            if (immediate)
            {
                _currentAngle = _targetAngle;
            }

            RebuildGeometry();
        }

        public void SetDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude <= 0.001f)
            {
                return;
            }

            var normalized = direction.normalized;
            if (Vector2.Dot(_direction, normalized) >= 0.9999f)
            {
                return;
            }

            _direction = normalized;
            RebuildGeometry();
        }

        public void SetDanger(bool danger)
        {
            if (_fillMaterial != null)
            {
                _fillMaterial.color = danger ? DangerFillColor : AlertFillColor;
            }

            if (_outlineMaterial != null)
            {
                _outlineMaterial.color = danger
                    ? DangerOutlineColor
                    : AlertOutlineColor;
            }

            if (_outline != null)
            {
                var outlineColor = danger
                    ? DangerOutlineColor
                    : AlertOutlineColor;
                _outline.startColor = outlineColor;
                _outline.endColor = outlineColor;
            }
        }

        private void Update()
        {
            // Attention keeps changing even while the hint is hidden. Scene 1
            // reveals the hint only after inspection, so it must reveal the
            // current state rather than restarting the transition on click.
            if (Mathf.Approximately(_currentAngle, _targetAngle))
            {
                return;
            }

            var degreesPerSecond = (AlertAngle - NarrowAngle) / TransitionDuration;
            _currentAngle = Mathf.MoveTowards(_currentAngle, _targetAngle, degreesPerSecond * Time.deltaTime);
            RebuildGeometry();
        }

        private void RebuildGeometry()
        {
            if (_mesh == null || _outline == null)
            {
                return;
            }

            var fullCircle = _currentAngle >= 359.5f;
            var segments = fullCircle ? 64 : Mathf.Max(8, Mathf.CeilToInt(_currentAngle / 5f));
            var directionAngle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            var startAngle = fullCircle ? 0f : directionAngle - (_currentAngle * 0.5f);

            _vertices.Clear();
            _triangles.Clear();
            _outlinePoints.Clear();

            _vertices.Add(Vector3.zero);
            for (var i = 0; i <= segments; i++)
            {
                var t = i / (float)segments;
                var angle = (startAngle + (_currentAngle * t)) * Mathf.Deg2Rad;
                var point = new Vector3(
                    Mathf.Cos(angle) * _radiusX,
                    Mathf.Sin(angle) * _radiusY,
                    0f);
                _vertices.Add(point);
            }

            for (var i = 0; i < segments; i++)
            {
                _triangles.Add(0);
                _triangles.Add(i + 1);
                _triangles.Add(i + 2);
            }

            _mesh.Clear();
            _mesh.SetVertices(_vertices);
            _mesh.SetTriangles(_triangles, 0);
            _mesh.RecalculateBounds();

            if (!fullCircle)
            {
                _outlinePoints.Add(Vector3.zero);
            }

            for (var i = 1; i < _vertices.Count; i++)
            {
                _outlinePoints.Add(_vertices[i]);
            }

            if (!fullCircle)
            {
                _outlinePoints.Add(Vector3.zero);
            }

            _outline.positionCount = _outlinePoints.Count;
            _outline.SetPositions(_outlinePoints.ToArray());
        }

        private static Shader FindUnlitShader()
        {
            return Shader.Find("Sprites/Default")
                   ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                   ?? Shader.Find("UI/Default");
        }

        private void OnDestroy()
        {
            if (_mesh != null)
            {
                Destroy(_mesh);
            }

            if (_fillMaterial != null)
            {
                Destroy(_fillMaterial);
            }

            if (_outlineMaterial != null)
            {
                Destroy(_outlineMaterial);
            }
        }
    }
}
