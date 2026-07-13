using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    public enum CardinalDirection
    {
        North,
        South,
        East,
        West
    }

    public readonly struct DirectionalSpriteSet
    {
        private readonly Sprite _north;
        private readonly Sprite _south;
        private readonly Sprite _east;
        private readonly Sprite _west;

        public DirectionalSpriteSet(Sprite north, Sprite south, Sprite east, Sprite west)
        {
            _north = north;
            _south = south;
            _east = east;
            _west = west;
        }

        public Sprite Get(CardinalDirection direction)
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
        private DirectionalSpriteSet _idleSprites;
        private DirectionalSpriteSet _walkSprites;
        private DirectionalSpriteSet _reachSprites;
        private SpriteRenderer _renderer;
        private Coroutine _moveRoutine;
        private Vector3 _startPosition;
        private CardinalDirection _facing = CardinalDirection.East;

        public bool IsMoving => _moveRoutine != null;

        public void Initialize(
            DirectionalSpriteSet idleSprites,
            DirectionalSpriteSet walkSprites,
            DirectionalSpriteSet reachSprites,
            Vector3 startPosition)
        {
            _idleSprites = idleSprites;
            _walkSprites = walkSprites;
            _reachSprites = reachSprites;
            _startPosition = startPosition;

            var character = new GameObject("Character");
            character.transform.SetParent(transform, false);
            _renderer = character.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = 31;

            ResetToStart();
        }

        public void BeginApproach(IReadOnlyList<Vector3> route, float duration, Action onComplete)
        {
            StopMovement();
            _moveRoutine = StartCoroutine(MoveAlongCardinalRoute(route, duration, onComplete));
        }

        public void AbortTo(IReadOnlyList<Vector3> exitRoute, float duration)
        {
            StopMovement();
            _moveRoutine = StartCoroutine(MoveAlongCardinalRoute(exitRoute, duration, null));
        }

        public void ShowReach(CardinalDirection direction)
        {
            _facing = direction;
            _renderer.sprite = _reachSprites.Get(direction);
        }

        public void ShowIdle(CardinalDirection direction)
        {
            _facing = direction;
            _renderer.sprite = _idleSprites.Get(direction);
        }

        public void ResetToStart()
        {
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

        private IEnumerator MoveAlongCardinalRoute(
            IReadOnlyList<Vector3> route,
            float duration,
            Action onComplete)
        {
            var points = ExpandToCardinalRoute(transform.position, route);
            if (points.Count <= 1)
            {
                _moveRoutine = null;
                onComplete?.Invoke();
                yield break;
            }

            var totalDistance = 0f;
            for (var i = 0; i < points.Count - 1; i++)
            {
                totalDistance += Vector3.Distance(points[i], points[i + 1]);
            }

            var speed = totalDistance / Mathf.Max(0.01f, duration);
            for (var segment = 0; segment < points.Count - 1; segment++)
            {
                var destination = points[segment + 1];
                var delta = destination - transform.position;
                _facing = DirectionFromDelta(delta);
                _renderer.sprite = _walkSprites.Get(_facing);
                var stepElapsed = 0f;

                while ((transform.position - destination).sqrMagnitude > 0.0001f)
                {
                    stepElapsed += Time.deltaTime;
                    var stepFrame = Mathf.FloorToInt(stepElapsed * 7f) % 2 == 0;
                    _renderer.sprite = stepFrame
                        ? _idleSprites.Get(_facing)
                        : _walkSprites.Get(_facing);
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        destination,
                        speed * Time.deltaTime);
                    yield return null;
                }

                transform.position = destination;
            }

            _renderer.sprite = _idleSprites.Get(_facing);
            _moveRoutine = null;
            onComplete?.Invoke();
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
