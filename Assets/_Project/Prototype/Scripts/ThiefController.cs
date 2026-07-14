using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public enum CardinalDirection
    {
        North,
        South,
        East,
        West
    }

    public readonly struct DirectionalSpriteAnimationSet
    {
        private readonly Sprite[] _north;
        private readonly Sprite[] _south;
        private readonly Sprite[] _east;
        private readonly Sprite[] _west;

        public DirectionalSpriteAnimationSet(
            Sprite[] north,
            Sprite[] south,
            Sprite[] east,
            Sprite[] west)
        {
            _north = north;
            _south = south;
            _east = east;
            _west = west;
        }

        public Sprite[] Get(CardinalDirection direction)
        {
            return direction switch
            {
                CardinalDirection.North => _north,
                CardinalDirection.South => _south,
                CardinalDirection.West => _west,
                _ => _east
            };
        }
    }

    public readonly struct ThiefWalkClip
    {
        public ThiefWalkClip(Sprite[] start, Sprite[] loop, Sprite[] stop)
        {
            Start = start;
            Loop = loop;
            Stop = stop;
        }

        public Sprite[] Start { get; }
        public Sprite[] Loop { get; }
        public Sprite[] Stop { get; }

        public Sprite IdleFrame
        {
            get
            {
                if (Stop != null && Stop.Length > 0)
                {
                    return Stop[^1];
                }

                if (Start != null && Start.Length > 0)
                {
                    return Start[0];
                }

                return Loop != null && Loop.Length > 0 ? Loop[0] : null;
            }
        }
    }

    public readonly struct DirectionalWalkAnimationSet
    {
        private readonly ThiefWalkClip _north;
        private readonly ThiefWalkClip _south;
        private readonly ThiefWalkClip _east;
        private readonly ThiefWalkClip _west;

        public DirectionalWalkAnimationSet(
            ThiefWalkClip north,
            ThiefWalkClip south,
            ThiefWalkClip east,
            ThiefWalkClip west)
        {
            _north = north;
            _south = south;
            _east = east;
            _west = west;
        }

        public ThiefWalkClip Get(CardinalDirection direction)
        {
            return direction switch
            {
                CardinalDirection.North => _north,
                CardinalDirection.South => _south,
                CardinalDirection.West => _west,
                _ => _east
            };
        }
    }

    public sealed class ThiefController : MonoBehaviour
    {
        public const float FramesPerSecond = 12f;
        public const int StealFrameCount = 41;
        public const float StealDurationSeconds = StealFrameCount / FramesPerSecond;

        private const float PreviewSegmentDuration = 2f;
        private const float PreviewPause = 0.18f;

        private DirectionalWalkAnimationSet _walkAnimations;
        private DirectionalSpriteAnimationSet _stealAnimations;
        private SpriteRenderer _renderer;
        private Coroutine _moveRoutine;
        private Vector3 _startPosition;
        private CardinalDirection _facing = CardinalDirection.East;
        private bool _directionPreviewEnabled;

        public bool IsMoving => _moveRoutine != null;
        public bool IsDirectionPreviewEnabled => _directionPreviewEnabled;

        public void Initialize(
            DirectionalWalkAnimationSet walkAnimations,
            DirectionalSpriteAnimationSet stealAnimations,
            Vector3 startPosition)
        {
            _walkAnimations = walkAnimations;
            _stealAnimations = stealAnimations;
            _startPosition = startPosition;

            var character = new GameObject("Character");
            character.transform.SetParent(transform, false);
            _renderer = character.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = 31;

            ResetToStart();
        }

        public void BeginApproach(IReadOnlyList<Vector3> route, float duration, Action onComplete)
        {
            DisableDirectionPreview();
            StopMovement();
            _moveRoutine = StartCoroutine(MoveAlongCardinalRoute(route, duration, onComplete));
        }

        public void AbortTo(IReadOnlyList<Vector3> exitRoute, float duration)
        {
            DisableDirectionPreview();
            StopMovement();
            _moveRoutine = StartCoroutine(MoveAlongCardinalRoute(exitRoute, duration, null));
        }

        public void ShowReach(CardinalDirection direction)
        {
            ShowStealProgress(direction, 0f);
        }

        public void ShowStealProgress(CardinalDirection direction, float normalizedProgress)
        {
            var frames = _stealAnimations.Get(direction);
            if (!HasFrames(frames))
            {
                ShowIdle(direction);
                return;
            }

            _facing = direction;
            _renderer.flipX = direction == CardinalDirection.East;
            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _renderer.sprite = frames[frameIndex];
        }

        public void ShowIdle(CardinalDirection direction)
        {
            SetWalkFacing(direction);
            _renderer.sprite = _walkAnimations.Get(direction).IdleFrame;
        }

        public void ResetToStart()
        {
            DisableDirectionPreview();
            StopMovement();
            transform.position = _startPosition;
            if (_renderer != null)
            {
                ShowIdle(CardinalDirection.East);
            }
        }

        public void StopMovement()
        {
            if (_moveRoutine == null)
            {
                return;
            }

            StopCoroutine(_moveRoutine);
            _moveRoutine = null;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f2Key.wasPressedThisFrame)
            {
                ToggleDirectionPreview();
            }
        }

        private void ToggleDirectionPreview()
        {
            if (_directionPreviewEnabled)
            {
                DisableDirectionPreview();
                StopMovement();
                transform.position = _startPosition;
                ShowIdle(CardinalDirection.East);
                return;
            }

            if (IsMoving)
            {
                Debug.Log("[Mine Now Prototype] Finish the current thief action before starting the F2 walk preview.");
                return;
            }

            transform.position = _startPosition;
            _directionPreviewEnabled = true;
            _moveRoutine = StartCoroutine(RunDirectionPreview());
            Debug.Log("[Mine Now Prototype] Thief four-direction walk preview started: East, North, West, South.");
        }

        private IEnumerator RunDirectionPreview()
        {
            var eastPoint = _startPosition + new Vector3(1.5f, 0f, 0f);
            var northPoint = eastPoint + new Vector3(0f, 0.9f, 0f);
            var westPoint = northPoint + new Vector3(-1.5f, 0f, 0f);
            var southPoint = _startPosition;
            var route = new[] { eastPoint, northPoint, westPoint, southPoint };

            while (_directionPreviewEnabled)
            {
                for (var i = 0; i < route.Length && _directionPreviewEnabled; i++)
                {
                    yield return TravelCardinalRoute(
                        new[] { route[i] },
                        PreviewSegmentDuration);
                    yield return new WaitForSeconds(PreviewPause);
                }
            }

            _moveRoutine = null;
        }

        private IEnumerator MoveAlongCardinalRoute(
            IReadOnlyList<Vector3> route,
            float duration,
            Action onComplete)
        {
            yield return TravelCardinalRoute(route, duration);
            _moveRoutine = null;
            onComplete?.Invoke();
        }

        private IEnumerator TravelCardinalRoute(
            IReadOnlyList<Vector3> route,
            float duration)
        {
            var points = ExpandToCardinalRoute(transform.position, route);
            if (points.Count <= 1)
            {
                yield break;
            }

            var totalDistance = 0f;
            for (var i = 0; i < points.Count - 1; i++)
            {
                totalDistance += Vector3.Distance(points[i], points[i + 1]);
            }

            var finalDirection = DirectionFromDelta(points[^1] - points[^2]);
            var finalClip = _walkAnimations.Get(finalDirection);
            var stopDuration = FrameDuration(finalClip.Stop);
            var movementDuration = Mathf.Max(0.1f, duration - stopDuration);
            var speed = totalDistance / movementDuration;

            for (var segment = 0; segment < points.Count - 1; segment++)
            {
                var destination = points[segment + 1];
                var direction = DirectionFromDelta(destination - transform.position);
                var clip = _walkAnimations.Get(direction);
                SetWalkFacing(direction);
                var phaseElapsed = 0f;

                while ((transform.position - destination).sqrMagnitude > 0.0001f)
                {
                    ShowMovingFrame(clip, phaseElapsed);
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        destination,
                        speed * Time.deltaTime);
                    phaseElapsed += Time.deltaTime;
                    yield return null;
                }

                transform.position = destination;
            }

            SetWalkFacing(finalDirection);
            yield return PlayOneShot(finalClip.Stop);
            ShowIdle(finalDirection);
        }

        private void ShowMovingFrame(ThiefWalkClip clip, float elapsed)
        {
            var startDuration = FrameDuration(clip.Start);
            if (elapsed < startDuration && HasFrames(clip.Start))
            {
                var startIndex = Mathf.Min(
                    Mathf.FloorToInt(elapsed * FramesPerSecond),
                    clip.Start.Length - 1);
                _renderer.sprite = clip.Start[startIndex];
                return;
            }

            if (HasFrames(clip.Loop))
            {
                var loopElapsed = Mathf.Max(0f, elapsed - startDuration);
                var loopIndex = Mathf.FloorToInt(loopElapsed * FramesPerSecond) % clip.Loop.Length;
                _renderer.sprite = clip.Loop[loopIndex];
                return;
            }

            _renderer.sprite = clip.IdleFrame;
        }

        private IEnumerator PlayOneShot(Sprite[] frames)
        {
            if (!HasFrames(frames))
            {
                yield break;
            }

            var elapsed = 0f;
            var duration = FrameDuration(frames);
            while (elapsed < duration)
            {
                var frameIndex = Mathf.Min(
                    Mathf.FloorToInt(elapsed * FramesPerSecond),
                    frames.Length - 1);
                _renderer.sprite = frames[frameIndex];
                elapsed += Time.deltaTime;
                yield return null;
            }

            _renderer.sprite = frames[^1];
        }

        private void SetWalkFacing(CardinalDirection direction)
        {
            _facing = direction;
            _renderer.flipX = direction == CardinalDirection.East;
        }

        private void DisableDirectionPreview()
        {
            _directionPreviewEnabled = false;
        }

        private static float FrameDuration(Sprite[] frames)
        {
            return HasFrames(frames) ? frames.Length / FramesPerSecond : 0f;
        }

        private static bool HasFrames(Sprite[] frames)
        {
            return frames != null && frames.Length > 0;
        }

        private static List<Vector3> ExpandToCardinalRoute(
            Vector3 start,
            IReadOnlyList<Vector3> route)
        {
            var points = new List<Vector3> { start };
            if (route == null)
            {
                return points;
            }

            var current = start;
            for (var i = 0; i < route.Count; i++)
            {
                var destination = route[i];
                var changesX = Mathf.Abs(destination.x - current.x) > 0.001f;
                var changesY = Mathf.Abs(destination.y - current.y) > 0.001f;
                if (changesX && changesY)
                {
                    current = new Vector3(destination.x, current.y, destination.z);
                    points.Add(current);
                }

                if ((destination - current).sqrMagnitude > 0.0001f)
                {
                    points.Add(destination);
                    current = destination;
                }
            }

            return points;
        }

        private static CardinalDirection DirectionFromDelta(Vector3 delta)
        {
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                return delta.x >= 0f ? CardinalDirection.East : CardinalDirection.West;
            }

            return delta.y >= 0f ? CardinalDirection.North : CardinalDirection.South;
        }
    }
}
