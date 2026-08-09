using System.Collections.Generic;

namespace MineNow.Prototype
{
    /// <summary>
    /// One discovery point for the four scene-owned Route Maps. Route content
    /// remains beside each scene's choreography so Scene 4 does not become a
    /// generic cross-scene scenario.
    /// </summary>
    public static class PrototypeRouteMapCatalog
    {
        public static IReadOnlyList<PrototypeSceneRouteMap> All()
        {
            return new[]
            {
                SupermarketScene1Controller.DescribeRouteMap(),
                HighStreetScene2Controller.DescribeRouteMap(),
                BusStopScene3Controller.DescribeRouteMap(),
                PhoneSnatchScene4Controller.DescribeRouteMap()
            };
        }

        public static bool Validate(out string failure)
        {
            var sceneIds = new HashSet<string>();
            foreach (var map in All())
            {
                if (map == null || !sceneIds.Add(map.SceneId))
                {
                    failure = "Route Map catalog has a missing or duplicate scene id.";
                    return false;
                }
                if (!map.Validate(out failure))
                {
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }
    }
}
