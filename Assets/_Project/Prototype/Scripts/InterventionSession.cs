using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    public enum InterventionSceneId
    {
        Scene1Supermarket,
        Scene2HighStreet,
        Scene3BusStop,
        Scene4PhoneSnatching
    }

    public enum InterventionOpportunityId
    {
        Scene1BrowsingFridges,
        Scene1ComparingProducts,
        Scene1PayingAtCheckout,
        Scene2LookingAtShopWindow,
        Scene2WatchingPerformer,
        Scene2TalkingAtCafe,
        Scene3AnsweringDirections,
        Scene3JoiningConversation,
        Scene3BoardingBus,
        Scene4WaitingByKerb,
        Scene4WalkingByKerb,
        Scene4WatchingTrafficIncident
    }

    public enum InterventionOpportunityStatus
    {
        Unresolved,
        Secured,
        Missed
    }

    public readonly struct InterventionOpportunityIdentity
    {
        public readonly InterventionOpportunityId Id;
        public readonly InterventionSceneId Scene;
        public readonly int Ordinal;

        public InterventionOpportunityIdentity(
            InterventionOpportunityId id,
            InterventionSceneId scene,
            int ordinal)
        {
            Id = id;
            Scene = scene;
            Ordinal = ordinal;
        }
    }

    public static class InterventionOpportunityCatalog
    {
        private static readonly InterventionOpportunityIdentity[] Identities =
        {
            new(
                InterventionOpportunityId.Scene1BrowsingFridges,
                InterventionSceneId.Scene1Supermarket,
                1),
            new(
                InterventionOpportunityId.Scene1ComparingProducts,
                InterventionSceneId.Scene1Supermarket,
                2),
            new(
                InterventionOpportunityId.Scene1PayingAtCheckout,
                InterventionSceneId.Scene1Supermarket,
                3),
            new(
                InterventionOpportunityId.Scene2LookingAtShopWindow,
                InterventionSceneId.Scene2HighStreet,
                1),
            new(
                InterventionOpportunityId.Scene2WatchingPerformer,
                InterventionSceneId.Scene2HighStreet,
                2),
            new(
                InterventionOpportunityId.Scene2TalkingAtCafe,
                InterventionSceneId.Scene2HighStreet,
                3),
            new(
                InterventionOpportunityId.Scene3AnsweringDirections,
                InterventionSceneId.Scene3BusStop,
                1),
            new(
                InterventionOpportunityId.Scene3JoiningConversation,
                InterventionSceneId.Scene3BusStop,
                2),
            new(
                InterventionOpportunityId.Scene3BoardingBus,
                InterventionSceneId.Scene3BusStop,
                3),
            new(
                InterventionOpportunityId.Scene4WaitingByKerb,
                InterventionSceneId.Scene4PhoneSnatching,
                1),
            new(
                InterventionOpportunityId.Scene4WalkingByKerb,
                InterventionSceneId.Scene4PhoneSnatching,
                2),
            new(
                InterventionOpportunityId.Scene4WatchingTrafficIncident,
                InterventionSceneId.Scene4PhoneSnatching,
                3)
        };

        public static IReadOnlyList<InterventionOpportunityIdentity> All =>
            Identities;

        public static IEnumerable<InterventionOpportunityIdentity> ForScene(
            InterventionSceneId scene)
        {
            foreach (var identity in Identities)
            {
                if (identity.Scene == scene)
                {
                    yield return identity;
                }
            }
        }

        public static bool TryGet(
            InterventionOpportunityId id,
            out InterventionOpportunityIdentity identity)
        {
            foreach (var candidate in Identities)
            {
                if (candidate.Id == id)
                {
                    identity = candidate;
                    return true;
                }
            }

            identity = default;
            return false;
        }

        public static bool Validate(out string failure)
        {
            if (Identities.Length != 12)
            {
                failure = $"Expected 12 opportunity identities, found {Identities.Length}.";
                return false;
            }

            var ids = new HashSet<InterventionOpportunityId>();
            foreach (var identity in Identities)
            {
                if (!ids.Add(identity.Id))
                {
                    failure = $"Duplicate opportunity id: {identity.Id}.";
                    return false;
                }
            }

            foreach (InterventionSceneId scene in Enum.GetValues(
                         typeof(InterventionSceneId)))
            {
                var ordinals = new HashSet<int>();
                var sceneCount = 0;
                foreach (var identity in Identities)
                {
                    if (identity.Scene != scene)
                    {
                        continue;
                    }

                    sceneCount++;
                    ordinals.Add(identity.Ordinal);
                }

                if (sceneCount != 3 ||
                    !ordinals.SetEquals(new[] { 1, 2, 3 }))
                {
                    failure = $"{scene} must contain ordinals 1, 2, and 3 exactly once.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }
    }

    public sealed class InterventionSessionState
    {
        private readonly Dictionary<
            InterventionOpportunityId,
            InterventionOpportunityStatus> _statuses = new();

        public InterventionSessionState()
        {
            ResetRun();
        }

        public void ResetRun()
        {
            _statuses.Clear();
            foreach (var identity in InterventionOpportunityCatalog.All)
            {
                _statuses.Add(
                    identity.Id,
                    InterventionOpportunityStatus.Unresolved);
            }
        }

        public void BeginSceneAttempt(InterventionSceneId scene)
        {
            foreach (var identity in InterventionOpportunityCatalog.ForScene(scene))
            {
                _statuses[identity.Id] =
                    InterventionOpportunityStatus.Unresolved;
            }
        }

        public bool RecordSecured(InterventionOpportunityId id)
        {
            if (!_statuses.TryGetValue(id, out var status) ||
                status == InterventionOpportunityStatus.Secured)
            {
                return false;
            }

            _statuses[id] = InterventionOpportunityStatus.Secured;
            return true;
        }

        public void CloseScene(InterventionSceneId scene)
        {
            foreach (var identity in InterventionOpportunityCatalog.ForScene(scene))
            {
                if (_statuses[identity.Id] ==
                    InterventionOpportunityStatus.Unresolved)
                {
                    _statuses[identity.Id] =
                        InterventionOpportunityStatus.Missed;
                }
            }
        }

        public InterventionOpportunityStatus StatusOf(
            InterventionOpportunityId id)
        {
            return _statuses.TryGetValue(id, out var status)
                ? status
                : InterventionOpportunityStatus.Unresolved;
        }

        public int SecuredCount(InterventionSceneId scene)
        {
            var count = 0;
            foreach (var identity in InterventionOpportunityCatalog.ForScene(scene))
            {
                if (StatusOf(identity.Id) ==
                    InterventionOpportunityStatus.Secured)
                {
                    count++;
                }
            }

            return count;
        }

        public int OverallSecuredCount()
        {
            var count = 0;
            foreach (var identity in InterventionOpportunityCatalog.All)
            {
                if (StatusOf(identity.Id) ==
                    InterventionOpportunityStatus.Secured)
                {
                    count++;
                }
            }

            return count;
        }

        public static bool ValidateBehaviour(out string failure)
        {
            var session = new InterventionSessionState();
            var scene1 = InterventionSceneId.Scene1Supermarket;
            var scene1First =
                InterventionOpportunityId.Scene1BrowsingFridges;
            var scene1Second =
                InterventionOpportunityId.Scene1ComparingProducts;
            var scene2First =
                InterventionOpportunityId.Scene2LookingAtShopWindow;

            if (!session.RecordSecured(scene1First) ||
                session.RecordSecured(scene1First) ||
                session.SecuredCount(scene1) != 1)
            {
                failure = "Secured opportunities must be idempotent.";
                return false;
            }

            session.CloseScene(scene1);
            if (session.StatusOf(scene1Second) !=
                InterventionOpportunityStatus.Missed)
            {
                failure = "Scene closure must convert unresolved opportunities to Missed.";
                return false;
            }

            session.RecordSecured(scene2First);
            session.BeginSceneAttempt(scene1);
            if (session.SecuredCount(scene1) != 0 ||
                session.StatusOf(scene1First) !=
                InterventionOpportunityStatus.Unresolved ||
                session.StatusOf(scene2First) !=
                InterventionOpportunityStatus.Secured)
            {
                failure =
                    "Retry must reset only the current scene and preserve prior-scene results.";
                return false;
            }

            failure = string.Empty;
            return true;
        }
    }

    public static class InterventionSession
    {
        private static InterventionSessionState _current =
            new InterventionSessionState();

        public static InterventionSessionState Current => _current;

        public static void ResetRun()
        {
            _current = new InterventionSessionState();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlaySession()
        {
            ResetRun();
        }
    }
}
