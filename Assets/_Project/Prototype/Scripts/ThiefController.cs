using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class ThiefController : MonoBehaviour
    {
        private Sprite _idleSprite;
        private Sprite _reachSprite;
        private SpriteRenderer _renderer;
        private Coroutine _moveRoutine;
        private Vector3 _startPosition;

        public bool IsMoving => _moveRoutine != null;

        public void Initialize(Sprite idleSprite, Sprite reachSprite, Vector3 startPosition)
        {
            _idleSprite = idleSprite;
            _reachSprite = reachSprite;
            _startPosition = startPosition;

            var character = new GameObject("Character");
            character.transform.SetParent(transform, false);
            _renderer = character.AddComponent<SpriteRenderer>();
            _renderer.sprite = idleSprite;
            _renderer.sortingOrder = 31;

            ResetToStart();
        }

        public void BeginApproach(IReadOnlyList<Vector3> route, float duration, Action onComplete)
        {
            StopMovement();
            _renderer.sprite = _idleSprite;
            _moveRoutine = StartCoroutine(MoveAlongRoute(route, duration, onComplete));
        }

        public void AbortTo(IReadOnlyList<Vector3> exitRoute, float duration)
        {
            StopMovement();
            _renderer.sprite = _idleSprite;
            _moveRoutine = StartCoroutine(MoveAlongRoute(exitRoute, duration, null));
        }

        public void ShowReach()
        {
            _renderer.sprite = _reachSprite;
        }

        public void ResetToStart()
        {
            StopMovement();
            transform.position = _startPosition;
            if (_renderer != null)
            {
                _renderer.sprite = _idleSprite;
                _renderer.flipX = false;
            }
        }

        public void StopMovement()
        {
            if (_moveRoutine != null)
            {
                StopCoroutine(_moveRoutine);
                _moveRoutine = null;
            }
        }

        private IEnumerator MoveAlongRoute(IReadOnlyList<Vector3> route, float duration, Action onComplete)
        {
            if (route == null || route.Count == 0)
            {
                _moveRoutine = null;
                onComplete?.Invoke();
                yield break;
            }

            var points = new List<Vector3> { transform.position };
            for (var i = 0; i < route.Count; i++)
            {
                points.Add(route[i]);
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
                while ((transform.position - destination).sqrMagnitude > 0.0001f)
                {
                    var delta = destination - transform.position;
                    if (Mathf.Abs(delta.x) > 0.01f)
                    {
                        _renderer.flipX = delta.x < 0f;
                    }

                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        destination,
                        speed * Time.deltaTime);
                    yield return null;
                }

                transform.position = destination;
            }

            _moveRoutine = null;
            onComplete?.Invoke();
        }
    }
}
