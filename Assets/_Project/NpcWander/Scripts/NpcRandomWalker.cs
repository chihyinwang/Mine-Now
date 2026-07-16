using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.NpcWander
{
    internal enum WanderDirection
    {
        North,
        South,
        East,
        West
    }

    internal readonly struct WanderClip
    {
        public WanderClip(Sprite[] frames, Sprite idle, bool flipX = false)
        {
            Frames = frames;
            Idle = idle;
            FlipX = flipX;
        }

        public Sprite[] Frames { get; }
        public Sprite Idle { get; }
        public bool FlipX { get; }
        public bool IsValid => Idle != null || (Frames != null && Frames.Length > 0);
    }

    internal readonly struct WanderAnimationSet
    {
        private readonly WanderClip _north;
        private readonly WanderClip _south;
        private readonly WanderClip _east;
        private readonly WanderClip _west;

        public WanderAnimationSet(
            WanderClip north,
            WanderClip south,
            WanderClip east,
            WanderClip west)
        {
            _north = north;
            _south = south;
            _east = east;
            _west = west;
        }

        public WanderClip Get(WanderDirection direction)
        {
            return direction switch
            {
                WanderDirection.North => _north,
                WanderDirection.South => _south,
                WanderDirection.West => _west,
                _ => _east
            };
        }
    }

    public sealed class NpcRandomWalker : MonoBehaviour
    {
        private const float FramesPerSecond = 12f;
        private const float CollisionSampleSpacing = 0.08f;

        private readonly List<WanderDirection> _validDirections = new(4);

        private SpriteRenderer _renderer;
        private WanderAnimationSet _animations;
        private Rect _walkBounds;
        private Rect[] _obstacles;
        private System.Random _random;
        private Vector3 _destination;
        private WanderDirection _facing;
        private float _speed;
        private float _animationElapsed;
        private float _waitRemaining;
        private bool _moving;

        internal void Initialize(
            SpriteRenderer renderer,
            WanderAnimationSet animations,
            Rect walkBounds,
            Rect[] obstacles,
            Vector3 startPosition,
            float speed,
            int seed)
        {
            _renderer = renderer;
            _animations = animations;
            _walkBounds = walkBounds;
            _obstacles = obstacles ?? Array.Empty<Rect>();
            _speed = Mathf.Max(0.05f, speed);
            _random = new System.Random(seed);
            transform.position = startPosition;

            CollectValidDirections();
            _facing = _validDirections.Count > 0
                ? _validDirections[seed % _validDirections.Count]
                : WanderDirection.South;
            _waitRemaining = NextFloat(0.15f, 1.2f);
            ShowIdle();
            UpdateSortingOrder();
        }

        private void Update()
        {
            if (_renderer == null || _validDirections.Count == 0)
            {
                return;
            }

            if (!_moving)
            {
                _waitRemaining -= Time.deltaTime;
                if (_waitRemaining <= 0f)
                {
                    ChooseNextMove();
                }
                return;
            }

            _animationElapsed += Time.deltaTime;
            ShowWalkFrame();
            transform.position = Vector3.MoveTowards(
                transform.position,
                _destination,
                _speed * Time.deltaTime);
            UpdateSortingOrder();

            if ((transform.position - _destination).sqrMagnitude > 0.0001f)
            {
                return;
            }

            transform.position = _destination;
            _moving = false;
            _waitRemaining = NextFloat(0.35f, 1.65f);
            ShowIdle();
        }

        private void ChooseNextMove()
        {
            var startDirection = _random.Next(_validDirections.Count);
            for (var directionOffset = 0; directionOffset < _validDirections.Count; directionOffset++)
            {
                var direction = _validDirections[
                    (startDirection + directionOffset) % _validDirections.Count];
                for (var distanceAttempt = 0; distanceAttempt < 4; distanceAttempt++)
                {
                    var distance = NextFloat(0.75f, 2.35f);
                    var candidate = transform.position + DirectionVector(direction) * distance;
                    candidate.z = 0f;
                    if (!_walkBounds.Contains(candidate) ||
                        !IsClearSegment(transform.position, candidate))
                    {
                        continue;
                    }

                    _facing = direction;
                    _destination = candidate;
                    _animationElapsed = 0f;
                    _moving = true;
                    ShowWalkFrame();
                    return;
                }
            }

            _waitRemaining = NextFloat(0.25f, 0.65f);
        }

        private bool IsClearSegment(Vector3 from, Vector3 to)
        {
            var distance = Vector3.Distance(from, to);
            var sampleCount = Mathf.Max(1, Mathf.CeilToInt(distance / CollisionSampleSpacing));
            for (var sample = 0; sample <= sampleCount; sample++)
            {
                var point = Vector3.Lerp(from, to, sample / (float)sampleCount);
                for (var obstacleIndex = 0; obstacleIndex < _obstacles.Length; obstacleIndex++)
                {
                    if (_obstacles[obstacleIndex].Contains(point))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private void CollectValidDirections()
        {
            _validDirections.Clear();
            foreach (WanderDirection direction in Enum.GetValues(typeof(WanderDirection)))
            {
                if (_animations.Get(direction).IsValid)
                {
                    _validDirections.Add(direction);
                }
            }
        }

        private void ShowWalkFrame()
        {
            var clip = _animations.Get(_facing);
            if (clip.Frames == null || clip.Frames.Length == 0)
            {
                ShowClip(clip.Idle, clip.FlipX);
                return;
            }

            var frameIndex = Mathf.FloorToInt(_animationElapsed * FramesPerSecond) %
                             clip.Frames.Length;
            ShowClip(clip.Frames[frameIndex], clip.FlipX);
        }

        private void ShowIdle()
        {
            var clip = _animations.Get(_facing);
            var idle = clip.Idle;
            if (idle == null && clip.Frames != null && clip.Frames.Length > 0)
            {
                idle = clip.Frames[0];
            }
            ShowClip(idle, clip.FlipX);
        }

        private void ShowClip(Sprite sprite, bool flipX)
        {
            if (sprite == null)
            {
                return;
            }

            _renderer.sprite = sprite;
            _renderer.flipX = flipX;
        }

        private void UpdateSortingOrder()
        {
            _renderer.sortingOrder = 500 - Mathf.RoundToInt(transform.position.y * 20f);
        }

        private float NextFloat(float minimum, float maximum)
        {
            return Mathf.Lerp(minimum, maximum, (float)_random.NextDouble());
        }

        private static Vector3 DirectionVector(WanderDirection direction)
        {
            return direction switch
            {
                WanderDirection.North => Vector3.up,
                WanderDirection.South => Vector3.down,
                WanderDirection.West => Vector3.left,
                _ => Vector3.right
            };
        }
    }
}
