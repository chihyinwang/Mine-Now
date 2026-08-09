using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Role-focused seam used by theft flow. It hides whether the operative is
    /// geometry, a rider rig, or a production sprite actor.
    /// </summary>
    internal interface IPrototypeTheftOperative
    {
        Vector3 Position { get; set; }
        bool Visible { get; set; }

        void Face(Vector2 direction, bool immediate = false);
        void MoveTowards(Vector3 destination, float maxDistanceDelta);
        void SetCarryingPhone(bool carrying);
        void SetAction(string action);
        void PulseMarker();
    }

    internal sealed class PrototypeGeometryTheftOperative : IPrototypeTheftOperative
    {
        private readonly TutorialGeometryPerson _person;

        public PrototypeGeometryTheftOperative(TutorialGeometryPerson person)
        {
            _person = person;
        }

        public Vector3 Position
        {
            get => _person.transform.position;
            set => _person.transform.position = value;
        }

        public bool Visible
        {
            get => _person.gameObject.activeSelf;
            set => _person.gameObject.SetActive(value);
        }

        public void Face(Vector2 direction, bool immediate = false)
        {
            _person.SetFacing(direction, immediate);
        }

        public void MoveTowards(Vector3 destination, float maxDistanceDelta)
        {
            var delta = destination - Position;
            if (delta.sqrMagnitude > 0.000001f)
            {
                Face(delta);
            }
            Position = PrototypeMovementModule.StepRouteSegment(
                Position,
                destination,
                maxDistanceDelta);
        }

        public void SetCarryingPhone(bool carrying)
        {
            _person.SetCarryingPhone(carrying);
        }

        public void SetAction(string action)
        {
            _person.SetActionLabel(action);
        }

        public void PulseMarker()
        {
            _person.PulseCrewMarker();
        }
    }

    internal sealed class PrototypeRiderTheftOperative : IPrototypeTheftOperative
    {
        private readonly GameObject _root;
        private readonly Transform _directionPointer;
        private readonly GameObject _phone;
        private readonly TextMesh _action;
        private readonly PrototypeCrewMarker _marker;
        private readonly Scene4RiderSpriteActor _spriteActor;

        public PrototypeRiderTheftOperative(
            GameObject root,
            Transform directionPointer,
            GameObject phone,
            TextMesh action,
            PrototypeCrewMarker marker,
            Scene4RiderSpriteActor spriteActor = null)
        {
            _root = root;
            _directionPointer = directionPointer;
            _phone = phone;
            _action = action;
            _marker = marker;
            _spriteActor = spriteActor;
        }

        public Vector3 Position
        {
            get => _root.transform.position;
            set => _root.transform.position = value;
        }

        public bool Visible
        {
            get => _root.activeSelf;
            set => _root.SetActive(value);
        }

        public void Face(Vector2 direction, bool immediate = false)
        {
            UpdateDirectionPointer(direction);
            _spriteActor?.SetMotion(direction, false);
        }

        public void MoveTowards(Vector3 destination, float maxDistanceDelta)
        {
            var delta = destination - Position;
            if (delta.sqrMagnitude > 0.000001f)
            {
                UpdateDirectionPointer(delta);
            }
            Position = PrototypeMovementModule.StepRouteSegment(
                Position,
                destination,
                maxDistanceDelta);
            _spriteActor?.SetMotion(delta, delta.sqrMagnitude > 0.000001f);
        }

        private void UpdateDirectionPointer(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) <= 0.0001f)
            {
                return;
            }

            var right = direction.x > 0f;
            _directionPointer.localPosition =
                new Vector3(right ? 0.2f : -0.2f, 0.78f, 0f);
            _directionPointer.localRotation =
                Quaternion.Euler(0f, 0f, right ? 0f : 180f);
        }

        public void SetCarryingPhone(bool carrying)
        {
            _phone.SetActive(carrying);
        }

        public void SetAction(string action)
        {
            _action.text = action ?? string.Empty;
        }

        public void PulseMarker()
        {
            _marker?.Pulse();
        }
    }
}
