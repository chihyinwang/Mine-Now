using System;
using UnityEngine;

namespace MineNow.Prototype
{
    internal enum PhoneSnatchScene4FlowPhase
    {
        Segment,
        Transition,
        Complete
    }

    internal enum PhoneSnatchScene4FinalResolution
    {
        None,
        Success,
        Caught,
        NoPhone,
        Missed
    }

    internal readonly struct PhoneSnatchScene4FlowUpdate
    {
        public readonly bool PassiveMissed;
        public readonly bool SegmentStarted;
        public readonly bool Completed;

        public PhoneSnatchScene4FlowUpdate(
            bool passiveMissed,
            bool segmentStarted,
            bool completed)
        {
            PassiveMissed = passiveMissed;
            SegmentStarted = segmentStarted;
            Completed = completed;
        }
    }

    /// <summary>
    /// Scene 4-only, semi-event-driven flow. It owns three local segment clocks,
    /// their continuous-street transitions, the one-final-resolution invariant,
    /// and the two-minute safety ceiling. Candidate choreography remains in the
    /// scenario; player and operative movement remain in the controller.
    /// </summary>
    internal sealed class PhoneSnatchScene4FlowOrchestrator
    {
        public const float MaximumDuration = 120f;
        public const float TransitionDuration = 4f;

        public PhoneSnatchScene4FlowPhase Phase { get; private set; }
        public PhoneSnatchScene4FinalResolution FinalResolution { get; private set; }
        public int SegmentIndex { get; private set; }
        public float SegmentElapsed { get; private set; }
        public float SceneElapsed { get; private set; }
        public float TransitionElapsed { get; private set; }
        public bool CorrectAbortRecorded { get; private set; }
        private bool _transitionWorldWasReady;

        public PhoneSnatchScene4SegmentDefinition CurrentSegment =>
            PhoneSnatchScene4Scenario.Segment(SegmentIndex);

        public bool CanAcceptAction =>
            Phase == PhoneSnatchScene4FlowPhase.Segment &&
            FinalResolution == PhoneSnatchScene4FinalResolution.None;

        public bool CanBeginAction =>
            Phase == PhoneSnatchScene4FlowPhase.Segment ||
            Phase == PhoneSnatchScene4FlowPhase.Transition;

        public void Reset()
        {
            Phase = PhoneSnatchScene4FlowPhase.Segment;
            FinalResolution = PhoneSnatchScene4FinalResolution.None;
            SegmentIndex = 0;
            SegmentElapsed = 0f;
            SceneElapsed = 0f;
            TransitionElapsed = 0f;
            CorrectAbortRecorded = false;
            _transitionWorldWasReady = false;
        }

        public PhoneSnatchScene4FlowUpdate Tick(
            float deltaTime,
            bool worldReady,
            bool attemptInFlight)
        {
            if (Phase == PhoneSnatchScene4FlowPhase.Complete)
            {
                return default;
            }

            var delta = Mathf.Max(0f, deltaTime);
            SceneElapsed = Mathf.Min(MaximumDuration, SceneElapsed + delta);
            if (SceneElapsed >= MaximumDuration)
            {
                Phase = PhoneSnatchScene4FlowPhase.Complete;
                return new PhoneSnatchScene4FlowUpdate(false, false, true);
            }

            if (Phase == PhoneSnatchScene4FlowPhase.Transition)
            {
                _transitionWorldWasReady |= worldReady;
                TransitionElapsed = Mathf.Min(
                    TransitionDuration,
                    TransitionElapsed + delta);
                if (TransitionElapsed < TransitionDuration ||
                    !_transitionWorldWasReady)
                {
                    return default;
                }

                SegmentIndex++;
                SegmentElapsed = 0f;
                TransitionElapsed = 0f;
                FinalResolution = PhoneSnatchScene4FinalResolution.None;
                CorrectAbortRecorded = false;
                _transitionWorldWasReady = false;
                Phase = PhoneSnatchScene4FlowPhase.Segment;
                return new PhoneSnatchScene4FlowUpdate(false, true, false);
            }

            SegmentElapsed += delta;
            var passiveMissed = false;
            if (FinalResolution == PhoneSnatchScene4FinalResolution.None &&
                !attemptInFlight &&
                SegmentElapsed >= CurrentSegment.TotalDuration)
            {
                FinalResolution = PhoneSnatchScene4FinalResolution.Missed;
                passiveMissed = true;
            }

            if (FinalResolution == PhoneSnatchScene4FinalResolution.None ||
                SegmentElapsed < CurrentSegment.TotalDuration)
            {
                return new PhoneSnatchScene4FlowUpdate(
                    passiveMissed,
                    false,
                    false);
            }

            if (SegmentIndex >= PhoneSnatchScene4Scenario.SegmentCount - 1)
            {
                if (!worldReady)
                {
                    return new PhoneSnatchScene4FlowUpdate(
                        passiveMissed,
                        false,
                        false);
                }

                Phase = PhoneSnatchScene4FlowPhase.Complete;
                return new PhoneSnatchScene4FlowUpdate(
                    passiveMissed,
                    false,
                    true);
            }

            Phase = PhoneSnatchScene4FlowPhase.Transition;
            TransitionElapsed = 0f;
            _transitionWorldWasReady = worldReady;
            return new PhoneSnatchScene4FlowUpdate(
                passiveMissed,
                false,
                false);
        }

        public bool TryRecordResolution(PhoneSnatchScene4FinalResolution resolution)
        {
            if (!TryCompleteActionResolution(
                    resolution,
                    out var recordedFinalResolution))
            {
                return false;
            }

            return recordedFinalResolution;
        }

        public bool TryCompleteActionResolution(
            PhoneSnatchScene4FinalResolution resolution,
            out bool recordedFinalResolution)
        {
            recordedFinalResolution = false;
            if (Phase != PhoneSnatchScene4FlowPhase.Segment ||
                resolution == PhoneSnatchScene4FinalResolution.None)
            {
                return false;
            }

            if (FinalResolution != PhoneSnatchScene4FinalResolution.None)
            {
                // A returned operative may complete another theft without
                // overwriting this authored segment's one final result.
                return true;
            }

            FinalResolution = resolution;
            recordedFinalResolution = true;
            return true;
        }

        public bool TryRecordCorrectAbort()
        {
            if (!CanAcceptAction ||
                CorrectAbortRecorded ||
                !CurrentSegment.IsCorrectAbortMoment(SegmentElapsed))
            {
                return false;
            }

            CorrectAbortRecorded = true;
            return true;
        }

        /// <summary>
        /// Repositions the existing P scrubber on the authored 105-second path.
        /// This is inspection state, not a second gameplay/scenario driver.
        /// </summary>
        public void SeekAuthoredTime(float seconds)
        {
            Reset();
            SceneElapsed = Mathf.Clamp(seconds, 0f, MaximumDuration);

            var cursor = SceneElapsed;
            for (var index = 0; index < PhoneSnatchScene4Scenario.SegmentCount; index++)
            {
                var segment = PhoneSnatchScene4Scenario.Segment(index);
                if (cursor < segment.TotalDuration)
                {
                    SegmentIndex = index;
                    SegmentElapsed = cursor;
                    Phase = PhoneSnatchScene4FlowPhase.Segment;
                    FinalResolution =
                        PhoneSnatchScene4FinalResolution.None;
                    return;
                }

                cursor -= segment.TotalDuration;
                if (index >= PhoneSnatchScene4Scenario.SegmentCount - 1)
                {
                    break;
                }

                if (cursor < TransitionDuration)
                {
                    SegmentIndex = index;
                    SegmentElapsed = segment.TotalDuration;
                    TransitionElapsed = cursor;
                    FinalResolution = PhoneSnatchScene4FinalResolution.Missed;
                    Phase = PhoneSnatchScene4FlowPhase.Transition;
                    return;
                }

                cursor -= TransitionDuration;
            }

            SegmentIndex = PhoneSnatchScene4Scenario.SegmentCount - 1;
            SegmentElapsed = CurrentSegment.TotalDuration;
            FinalResolution = PhoneSnatchScene4FinalResolution.Missed;
            Phase = PhoneSnatchScene4FlowPhase.Complete;
        }
    }
}
